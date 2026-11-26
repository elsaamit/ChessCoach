using ChessCoach.API.Models;

namespace ChessCoach.API.Services;

public class GameAnalysisService
{
    //get swing in evaluation score for each move
    public int[] CalculateEvaluationChange(PositionModel[] positions)
    {
        var evaluationChanges = new int[positions.Length];

        for(int i = 1; i < positions.Length; i++)
        {
            var nextPlayer = positions[i].Result.Fen.Split(' ')[1];

            //scores normalized to white, make them relative
            if(activePlayer == "b"){
                var change = positions[i-1].Result.Score - positions[i].Result.Score;
            } else {
                var change = positions[i].Result.Score - positions[i-1].Result.Score;
            }

            evaluationChanges[i] = change;
        }

        return evaluationChanges;
    }

}
