namespace ChessCoach.API.Models;

public class StockfishResultModel
{
    public string Fen {get; set;} = "";
    public string BestMove {get; set;} = "";
    public string ScoreType {get; set;} = "";
    public int Score {get; set;}
    public int Depth {get; set;}
    public string PrincipalVariation {get; set;} = "";
}
