using ChessCoach.API.Models;

namespace ChessCoach.API.Contracts;

public interface IGameAnalysisService
{
    Task<AnalysisModel> Analyze(string pgn, int depth);
    string DisplayBoard(string fen);
}