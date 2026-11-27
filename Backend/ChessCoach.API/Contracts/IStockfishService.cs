using ChessCoach.API.Models;

namespace ChessCoach.API.Contracts;

public interface IStockfishService
{
    Task<StockfishResultModel> AnalyzeBestMove(StreamWriter input, StreamReader output, string fen, string best, int depth);
    Task<PositionModel[]> AnalyzeGame(PositionModel[] positions, int depth);
}