using ChessCoach.API.Models;
using Chess;

namespace ChessCoach.API.Contracts;

public interface IParseService
{
    PositionModel[] Parse(string pgn);
    string UCIToSan(string uci, string fen);
    string DeterminePieceType(char p);
    char GetPieceAtSquare(string fen, string square);
}


