using Chess;
using ChessCoach.API.Models;

namespace ChessCoach.API.Services;
public class ParseService
{
    public PositionModel[] Parse(string pgn)
    {

        ChessBoard board = ChessBoard.LoadFromPgn(pgn);

        var positions = new List<PositionModel>();

        //navigate to first move
        for(int i = 0; i < board.ExecutedMoves.Count; i++){
            board.Previous(); //at the beginning now
        }

        //get fen & data for each move
        var moveNum = 0;
        foreach (var move in board.ExecutedMoves){
            var position = new PositionModel();
            position.MoveNumber = moveNum; 
            position.Fen = board.ToFen();
            position.Piece = move.Piece.Type.ToString();
            position.Move = move.NewPosition.ToString();
            position.Player = move.Piece.Color.ToString();

            //add to list
            positions.Add(position);

            //increment
            board.Next();
            moveNum++;
        }
        
        return positions.ToArray();
    }
}
