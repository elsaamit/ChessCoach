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

var result = await stockfish.AnalyzeGame(positions, 15);

foreach(PositionModel r in result){
    Console.WriteLine($"Best Move: {r.Result.BestMove}");
    Console.WriteLine($"Score: {r.Result.ScoreType} {r.Result.Score}");
    Console.WriteLine($"Depth: {r.Result.Depth}");
    Console.WriteLine($"PV: {r.Result.PrincipalVariation}");
}

var gameService = new GameAnalysisService();
var moves = gameService.CalculateEvaluationChange(positions);

for(int i = 1; i < moves.Length; i ++){
Console.WriteLine($"Player: {moves[i].Player}");
Console.WriteLine($"Actual: {moves[i].EvaluationAfter}");
Console.WriteLine($"Best move score: {positions[i].BestMoveScore}");
Console.WriteLine($"Difference: {moves[i].ActualVsBestEvaluation}");
}