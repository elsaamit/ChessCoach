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
            position.Piece = move.Piece.Type.ToString();
            position.Move = move.San;
            position.Player = move.Piece.Color.ToString();

            board.Next(); //player moves
            position.Fen = board.ToFen(); //ending position after move

            //add to list
            positions.Add(position);

            //increment
            moveNum++;
        }
        
        return positions.ToArray();
    }

    public string UCIToSan(string uci, string fen)
    {
        ChessBoard board = ChessBoard.LoadFromFen(fen); //arrange board before move
        string start = uci.Substring(0, 2);
        string end = uci.Substring(2,2);
        var move = new Chess.Move(start, end); //move object
        board.Move(move); //apply move-- has to occur for Gera Chess library to convert to San
        return move.San;
    }

    public string DeterminePieceType(char p)
    {
        switch(p)
        {
            case 'p':
                return "Pawn";
                break;
            case 'n':
                return "Knight";
                break;
            case 'b':
                return "Bishop";
                break;
            case 'r':
                return "Rook";
                break;
            case 'q':
                return "Queen";
                break;
            case 'k':
                return "King";
                break;
        }
        
        return "";
    }

}
