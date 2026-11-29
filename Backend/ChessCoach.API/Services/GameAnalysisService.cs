using ChessCoach.API.Models;
using ChessCoach.API.Contracts;
using Chess;

namespace ChessCoach.API.Services;

public class GameAnalysisService : IGameAnalysisService
{
    private readonly IParseService _parseService;
    private readonly IStockfishService _stockfishService;

    public GameAnalysisService(IStockfishService stockfishService, IParseService parseService) 
    {
        _stockfishService = stockfishService;
        _parseService = parseService;
    }

        //get swing in evaluation score for each move
        private MoveModel[] CalculateEvaluationChange(PositionModel[] positions)
        {
            var moves = new MoveModel[positions.Length];

            for(int i = 1; i < positions.Length; i++)
            {
                var move = new MoveModel();

                move.Player = positions[i].Player;
                move.Move = positions[i].Move;
                move.Piece = positions[i].Piece;
                move.EvaluationBefore = positions[i-1].Result.Score;
                move.EvaluationAfter = positions[i].Result.Score;
                move.FenBefore = positions[i-1].Fen;
                move.FenAfter = positions[i].Fen;
                move.MoveNumber = positions[i].MoveNumber;

                move.EvaluationChange = move.Player == "White" ? move.EvaluationAfter-move.EvaluationBefore : move.EvaluationBefore-move.EvaluationAfter;
                move.Classification = ClassifyMove(move.EvaluationChange);

                move.ActualVsBestEvaluation = move.Player == "White" ? move.EvaluationAfter-positions[i].BestMoveScore : positions[i].BestMoveScore-move.EvaluationAfter;
                move.BestMove = _parseService.UCIToSan(positions[i-1].Result.BestMove, positions[i-1].Fen);
               

                //add to collection
                moves[i] = move;
            }
            

            return moves;
        }

        private string ClassifyMove(double change)
        {
            if(change <= -50 && change > -100) {
                return "inaccuracy";
            } else if(change <= -100 && change > -300){
                return "mistake";
            } else if (change <= -300){
                return "blunder";
            } else {
                return "good";
            }
        }

        private List<MoveModel> GetBlunderList(MoveModel[] moves)
        {
            var blunders = new List<MoveModel>();
            for(int i = 1; i < moves.Length; i++) //first move always saved as 0 due to referencing
            {
                if(moves[i].ActualVsBestEvaluation < -300 || moves[i].Classification == "blunder"){
                    blunders.Add(moves[i]);
                }
            }
            return blunders;
        }

        private MaterialModel CalculateMaterial(string fen)
        {
            var pieceValues = new Dictionary<char, int>
            {
                ['p'] = 100, //pawns = 100 centipawns
                ['n'] = 300, //knight
                ['b'] = 300, //bishop
                ['r'] = 500, //rook
                ['q'] = 900, //queen
                ['k'] = 0    //king
            };

            var white = 0;
            var black = 0;
            
            //counts of each piece
            var whitePieces = new Dictionary<char, int>
            {
                ['p'] = 0, //pawns 
                ['n'] = 0, //knight
                ['b'] = 0, //bishop
                ['r'] = 0, //rook
                ['q'] = 0, //queen
                ['k'] = 0  //king
            };

            var blackPieces = new Dictionary<char, int>
            {
                ['p'] = 0, //pawns 
                ['n'] = 0, //knight
                ['b'] = 0, //bishop
                ['r'] = 0, //rook
                ['q'] = 0, //queen
                ['k'] = 0  //king
            };

            var pieces = fen.Split(' ')[0]; //first part of fen has all the pieces
            foreach(char p in pieces){
                if(!char.IsLetter(p)) continue;

                int val = pieceValues[char.ToLower(p)]; //get piece value
                if(char.IsUpper(p)){
                    white += val;
                    whitePieces[char.ToLower(p)] = whitePieces[char.ToLower(p)] + 1;
                } else {
                    black += val;
                    blackPieces[char.ToLower(p)] = blackPieces[char.ToLower(p)] + 1;
                }
            }

            return new MaterialModel
            {
                WhiteMaterial = white,
                BlackMaterial = black,
                WhitePieces = whitePieces,
                BlackPieces = blackPieces
            };
        }

        private char DeterminePieceCaptured(Dictionary<char, int> whiteMaterialBefore, Dictionary<char, int> blackMaterialBefore, Dictionary<char, int> whiteMaterialAfter, Dictionary<char, int> blackMaterialAfter)
        {
            foreach(char p in whiteMaterialBefore.Keys){
                if(whiteMaterialBefore[p] > whiteMaterialAfter[p]){
                    return p;
                }
                if(blackMaterialBefore[p] > blackMaterialAfter[p]){
                    return p;
                }
            }
            return '0';
        }

        private string GetCapturedPiece(string fen, string san)
        {
            string dest = san.Split('x')[1].TrimEnd('+', '#'); //just want to get square
            dest = dest.Substring(dest.Length-2);
            char piece = _parseService.GetPieceAtSquare(fen, dest);
            return _parseService.DeterminePieceType(piece);
        }

        private async Task<List<MoveModel>> FindAllBlunders(PositionModel[] positions, int depth)
        {
            await _stockfishService.AnalyzeGame(positions, depth);
            var moves = CalculateEvaluationChange(positions);
            var blunders = GetBlunderList(moves);
            return blunders;
        }

        private List<MoveModel> FindCapturedPieceBlunders(List<MoveModel> blunders)
        {
            var captureBlunders = new List<MoveModel>();
            foreach(var blunder in blunders)
            {
                var before = CalculateMaterial(blunder.FenBefore);
                var after = CalculateMaterial(blunder.FenAfter);
                char result = DeterminePieceCaptured(before.WhitePieces, before.BlackPieces, after.WhitePieces, after.BlackPieces);
                if(result != '0'){
                    blunder.CapturedPiece = _parseService.DeterminePieceType(result);
                    blunder.BlunderType = "Captured Piece";
                    captureBlunders.Add(blunder);
                }   
            }

            return captureBlunders;
        }

        private List<MoveModel> FindMissedCaptureBlunders(List<MoveModel> blunders)
        {
            var missBlunders = new List<MoveModel>();
            foreach(var blunder in blunders)
            {
                if(blunder.BestMove.Contains("x")){
                    blunder.MissedPiece = GetCapturedPiece(blunder.FenBefore, blunder.BestMove);
                    blunder.BlunderType = "Missed Capture";
                    missBlunders.Add(blunder);
                }
            }
            return missBlunders;
        }

        private List<MoveModel> FindTacticalBlunders(List<MoveModel> blunders, List<MoveModel> captured, List<MoveModel> missedMaterial)
        {
            var tacticalBlunders = new List<MoveModel>();

            //if it's not a loss of material/loss of capture, catchall "tactical error"
            foreach(var blunder in blunders)
            {
                if(!captured.Contains(blunder) && !missedMaterial.Contains(blunder)){
                    tacticalBlunders.Add(blunder);
                    blunder.BlunderType = "Tactical";
                }
            }

            return tacticalBlunders;
        }

        public async Task<AnalysisModel> Analyze(string pgn, int depth)
        {
            var positions = _parseService.Parse(pgn);
            await _stockfishService.AnalyzeGame(positions, depth);
            var moves = CalculateEvaluationChange(positions);
            var blunders = GetBlunderList(moves);
            var capturedPieceBlunders = FindCapturedPieceBlunders(blunders);
            var missedCaptureBlunders = FindMissedCaptureBlunders(blunders);
            var tacticalBlunders = FindTacticalBlunders(blunders, capturedPieceBlunders, missedCaptureBlunders);

            var analysisModel = new AnalysisModel();

            analysisModel.Blunders = blunders;
            analysisModel.CapturedPieceBlunders = capturedPieceBlunders;
            analysisModel.MissedCaptureBlunders = missedCaptureBlunders;
            analysisModel.TacticalBlunders = tacticalBlunders;
            
            return analysisModel;
        }

        public string DisplayBoard(string fen){
            var board = ChessBoard.LoadFromFen(fen);
            return board.ToAscii();
        }

}

