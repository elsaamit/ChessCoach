using Chess;
using ChessCoach.API.Models;

namespace ChessCoach.API.Services;

public class ParseService
{
    public List<Position> Parse(string pgn)
    {

        ChessBoard board = ChessBoard.LoadFromPgn(pgn);

        var positions = new List<Position>();

        //navigate to first move
        for(int i = 0; i < board.ExecutedMoves.Count; i++){
            board.Previous();
        }
    }
}
