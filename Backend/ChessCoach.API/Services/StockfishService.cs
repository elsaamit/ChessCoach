public class StockfishService
{
    private readonly stockfishPath = "C:\Users\allis\Desktop\ChessAnalysis\External\stockfish.exe"

    public async Task<StockfishResult> Analyze(string fen, int depth = 10)
    {
        var startInfo = newProcessStartInfo{
            FileName = stockfishPath,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        }

        var process = new Process { StartInfo = startInfo };
        var input = process.StandardInput;
        var output = process.StandardOutput;

        await input.WriteLineAsync("uci"); //initalize Stockfish
        await checkResponse(output, "uciok");
        await input.WriteLineAsync("isready");
        await checkResponse(output, "readyok");

        await input.WriteLineAsync($"position fen {fen}");
        await input.WriteLineAsync($"go depth {depth}");
        

    }

    private async Task checkResponse(StreamReader output, string expected)
    {
        string line = "";
        line = await output.ReadLineAsync();
        if(line.Trim() == expected){
            return;
        } else {
            throw new Exception($"Stockfish did respond with {expected}");
        }
    }
}