//current board position; move number, the actual move made, FEN of current board, player active
namespace ChessCoach.API.Models;
public class PositionModel
{
    public int MoveNumber {get; set;}
    public string Piece {get; set;} = "";
    public string Move {get; set;} = "";
    public string Fen {get; set;} = "";
    public string Player {get; set;} = "";
}