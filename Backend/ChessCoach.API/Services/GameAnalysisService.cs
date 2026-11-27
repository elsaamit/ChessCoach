using ChessCoach.API.Models;

namespace ChessCoach.API.Services;

public class GameAnalysisService
{
    private readonly StockfishService _stockfishService;

    public GameAnalysisService() 
    {
        _stockfishService = new StockfishService();
    }
        //get swing in evaluation score for each move
        public MoveModel[] CalculateEvaluationChange(PositionModel[] positions)
        {
            var moves = new MoveModel[positions.Length];

            for(int i = 1; i < positions.Length; i++)
            {
                var nextPlayer = positions[i].Result.Fen.Split(' ')[1];
                int change = 0;
                //scores normalized to white, make them relative
                if(nextPlayer == "b"){
                    change = positions[i-1].Result.Score - positions[i].Result.Score;
                } else {
                    change = positions[i].Result.Score - positions[i-1].Result.Score;
                }

                var move = new MoveModel();

                if(nextPlayer=="b") {
                    move.Player = "White";
                } else {
                    move.Player = "Black";
                }

                move.Move = positions[i].Move;
                move.EvaluationBefore = positions[i-1].Result.Score;
                move.EvaluationAfter = positions[i].Result.Score;
                move.EvaluationChange = change;
                move.Classification = ClassifyMove(change);

                move.ActualVsBestEvaluation = move.Player == "White" ? move.EvaluationAfter-positions[i].BestMoveScore : positions[i].BestMoveScore-move.EvaluationAfter;
                
                moves[i] = move;
            }

            return moves;
        }

        private string ClassifyMove(int change)
        {
            if(change < 0 && change > -20) {
                return "okay";
            } else if(change <= -20 && change > -50) {
                return "inaccuracy";
            } else if(change <= -50 && change > -100){
                return "mistake";
            } else if (change <= -100){
                return "blunder";
            } else {
                return "good";
            }
        }

        private List<MoveModel> FindBlunders(MoveModel[] moves)
        {
            var blunders = new List<MoveModel>();
            foreach(MoveModel m in moves)
            {
                if(m.ActualVsBestEvaluation < -100){
                    blunders.Add(m);
                }
            }
            return blunders;
        }
}

