namespace ChessCoach.API.Models;

public class MoveModel
{
    public string Player { get; set; } = "";
    public string Move { get; set; } = "";
    public string Piece {get; set; }= "";
    public double EvaluationBefore { get; set; }
    public double EvaluationAfter { get; set; }
    public double EvaluationChange { get; set; }
    public string Classification { get; set; } = "";
    public double ActualVsBestEvaluation {get; set; }
    public string BestMove { get; set; } = "";
    public string FenBefore {get; set;} = "";
    public string FenAfter {get; set;} = "";
    public string CapturedPiece {get; set;} = "";
    public string MissedPiece {get; set;} = "";
    public int MoveNumber {get; set;}
    public string BlunderType {get; set;} = "";
}