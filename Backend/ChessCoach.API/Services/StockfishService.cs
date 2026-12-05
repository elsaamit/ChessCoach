using System.Diagnostics;
using ChessCoach.API.Models;
using ChessCoach.API.Contracts;

namespace ChessCoach.API.Services;

public class StockfishService : IStockfishService
{
    private readonly string stockfishPath;

    public StockfishService(IConfiguration configuration)
    {
    stockfishPath = configuration["Stockfish:ExecutablePath"]
        ?? throw new InvalidOperationException(
            "Stockfish executable path is not configured.");
    }

    public async Task<PositionModel[]> AnalyzeGame(PositionModel[] positions, int depth)
    {
        var startInfo = new ProcessStartInfo() {
            FileName = stockfishPath,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true,
        };

        using var process = new Process {StartInfo = startInfo};

        process.Start();

        var input = process.StandardInput;
        var output = process.StandardOutput;

        await input.WriteLineAsync("uci"); //initalize Stockfish
        await checkResponse(output, "uciok");
        await input.WriteLineAsync("isready");
        await checkResponse(output, "readyok");


        //analyze each move
        foreach(PositionModel pos in positions){
            var posStockfishResult = await AnalyzePosition(input, output, pos.Fen, depth);
            pos.Result = posStockfishResult;
        }

        //get best move
        for(int i = 1; i < positions.Length; i++){
            var bestStockfishResult = await AnalyzeBestMove(input, output, positions[i-1].Fen, positions[i-1].Result.BestMove, depth); //have to consider the move of the active player, not opponent, so going back one move
            positions[i].BestMoveScore = bestStockfishResult.Score;
        }

        //quit when done with full game
        await input.WriteLineAsync("quit");
        await process.WaitForExitAsync();

        return positions;
    }

    private StockfishResultModel ParseResult(string fen, string bestMove, string infoLine, string player)
    {
        var result = new StockfishResultModel
        {
            Fen = fen,
            BestMove = bestMove //in UCI notation
        };

        //break response into parts returned: depth analyzed, score/eval, principle variation
        string[] substrings = infoLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        //response is sent as : {depth: x, score: y, principle variation: abcde}
        for(int i = 0; i < substrings.Length; i++)
        {
            
            if(substrings[i] == "depth")
            {
                result.Depth = int.Parse(substrings[i+1]);
            }

            if(substrings[i] == "score")
            {
                result.ScoreType = substrings[i+1];
                result.Score = int.Parse(substrings[i+2]);

            }

            if(substrings[i] == "pv"){
                result.PrincipalVariation = string.Join(" ", substrings.Skip(i+1));
                break;
            }
        }

            //score is reported from the player's perspective; normalize to white for comparison
            if(player == "b"){
                result.Score *= -1;
            }

        return result;
    }

    private async Task checkResponse(StreamReader output, string expected)
    {
        string? line;

        while ((line = await output.ReadLineAsync()) != null) //read until get expected response
        {
            Console.WriteLine($"Stockfish: {line}");
            if (line.Trim() == expected)
                {
                    return;
                }
        }

        throw new Exception($"Stockfish did not respond with {expected}");
    }

    private async Task<StockfishResultModel> AnalyzePosition(StreamWriter input, StreamReader output, string fen, int depth)
    {
        await input.WriteLineAsync($"position fen {fen}");
        await input.WriteLineAsync($"go depth {depth}");

        string? infoLine = null;
        string? bestMove = null;
        string? line;

        while((line = await output.ReadLineAsync()) != null)
        {
            if(line.StartsWith("info") && line.Contains(" score "))
            {
                infoLine = line;
            }

            if(line.StartsWith("bestmove"))
            {
                bestMove = line.Split(' ')[1];
                break;
            }
        }


        if(infoLine == null || bestMove == null)
        {
            throw new Exception("Invalid analysis from Stockfish");
        }

        string player = fen.Split(' ')[1];

        return ParseResult(fen, bestMove, infoLine, player);
    }

    public async Task<StockfishResultModel> AnalyzeBestMove(StreamWriter input, StreamReader output, string fen, string best, int depth)
    {
        await input.WriteLineAsync($"position fen {fen} moves {best}");
        await input.WriteLineAsync($"go depth {depth}");

        string? infoLine = null;
        string? bestMove = null;
        string? line;

        while((line = await output.ReadLineAsync()) != null)
        {
            if(line.StartsWith("info") && line.Contains(" score "))
            {
                infoLine = line;
            }

            if(line.StartsWith("bestmove"))
            {
                bestMove = line.Split(' ')[1];
                break;
            }
        }


        if(infoLine == null || bestMove == null)
        {
            throw new Exception("Invalid analysis from Stockfish");
        }

        //toggle because looking at previous fen, not current
        string player = fen.Split(' ')[1] == "b" ? "w" : "b";

        return ParseResult(fen, bestMove, infoLine, player);
    }

}