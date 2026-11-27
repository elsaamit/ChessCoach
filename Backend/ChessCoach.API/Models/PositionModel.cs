//current board position; move number, the actual move made, FEN of current board, player active
namespace ChessCoach.API.Models;
public class PositionModel
{
    public int MoveNumber {get; set;}
    public string Piece {get; set;} = "";
    public string Move {get; set;} = "";
    public string Fen {get; set;} = ""; //after move made
    public string Player {get; set;} = ""; //player who made move
    public StockfishResultModel Result {get; set;} = new StockfishResultModel
    {
        Fen = "",
        BestMove = "",
        ScoreType = "",
        Score = 0,
        Depth = 0,
        PrincipalVariation = ""
    };
    public double BestMoveScore {get; set;}
}