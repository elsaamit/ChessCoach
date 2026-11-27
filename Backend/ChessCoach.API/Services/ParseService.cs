using Chess;
using ChessCoach.API.Models;
using ChessCoach.API.Contracts;


namespace ChessCoach.API.Services;
public class ParseService : IParseService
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
        switch(char.ToLower(p))
        {
            case 'p':
                return "Pawn";
            case 'n':
                return "Knight";
            case 'b':
                return "Bishop";
            case 'r':
                return "Rook";
            case 'q':
                return "Queen";
            case 'k':
                return "King";
        }

        return "";
    }

    public char GetPieceAtSquare(string fen, string square)
    {
        string board = fen.Split(' ')[0];
        string[] ranks = board.Split('/');

        //position from square in rank/file
        int file = square[0] - 'a'; //convert to integer from char ascii
        int rank = 8 - int.Parse(square[1].ToString());

        int currentFile = 0;

        foreach (char c in ranks[rank])
        {
            if (char.IsDigit(c)) {
                currentFile += int.Parse(c.ToString());
            } else {
                if (currentFile == file) return c;
                currentFile++;
            }
        }

        return '0';
    }

}
