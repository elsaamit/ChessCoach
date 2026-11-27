using ChessCoach.API.Models;

namespace ChessCoach.API.Services;

public class GameAnalysisService
{
    private readonly ParseService _parseService;

    public GameAnalysisService() 
    {
        _parseService = new ParseService();
    }
        //get swing in evaluation score for each move
        public MoveModel[] CalculateEvaluationChange(PositionModel[] positions)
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
            if(change <= -20 && change > -50) {
                return "inaccuracy";
            } else if(change <= -50 && change > -100){
                return "mistake";
            } else if (change <= -100){
                return "blunder";
            } else {
                return "good";
            }
        }

        public List<MoveModel> FindBlunders(MoveModel[] moves)
        {
            var blunders = new List<MoveModel>();
            for(int i = 1; i < moves.Length; i++) //first move always saved as 0 due to referencing
            {
                if(moves[i].ActualVsBestEvaluation < -100){
                    blunders.Add(moves[i]);
                }
            }
            return blunders;
        }

        public MaterialModel CalculateMaterial(string fen)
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

        public char DeterminePieceCaptured(Dictionary<char, int> whiteMaterialBefore, Dictionary<char, int> blackMaterialBefore, Dictionary<char, int> whiteMaterialAfter, Dictionary<char, int> blackMaterialAfter)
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
    
        public List<MoveModel> FindPieceLoss(List<MoveModel> blunders)
        {
            var captureBlunders = new List<MoveModel>();
            foreach(var blunder in blunders)
            {
                var before = CalculateMaterial(blunder.FenBefore);
                var after = CalculateMaterial(blunder.FenAfter);
                char result = DeterminePieceCaptured(before.WhitePieces, before.BlackPieces, after.WhitePieces, after.BlackPieces);
                if(result != '0'){
                    blunder.CapturedPiece = _parseService.DeterminePieceType(result);
                    captureBlunders.Add(blunder);
                }   
            }

            return captureBlunders;
        }
}

