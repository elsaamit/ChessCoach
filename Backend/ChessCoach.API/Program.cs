using Chess;
using ChessCoach.API.Services;
using ChessCoach.API.Models;

string testPgn = """
[Event "Casual Game"]
[White "Alice"]
[Black "Bob"]
[Result "1-0"]

1. e4 e5
2. Nf3 Nc6
3. Bb5 a6
""";

ParseService p = new ParseService();

var positions = p.Parse(testPgn);

StockfishService stockfish = new StockfishService();

var result = await stockfish.AnalyzeGame(positions.ToArray(), 15);

foreach(PositionModel r in result){
    Console.WriteLine($"Best Move: {r.Result.BestMove}");
    Console.WriteLine($"Score: {r.Result.ScoreType} {r.Result.Score}");
    Console.WriteLine($"Depth: {r.Result.Depth}");
    Console.WriteLine($"PV: {r.Result.PrincipalVariation}");
}
