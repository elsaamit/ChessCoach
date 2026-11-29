using Microsoft.AspNetCore.Mvc;
using ChessCoach.API.Contracts;

namespace ChessCoach.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ChessController: ControllerBase
{
    private readonly IGameAnalysisService _gameAnalysisService;

    public ChessController(IGameAnalysisService gameAnalysisService)
    {
        _gameAnalysisService = gameAnalysisService;
    }

    [HttpPost]
    [Route("analyze")]
    public async Task<IActionResult> Analyze(IFormFile file, [FromQuery] int depth = 10)
    {
       if(file == null || file.Length == 0){
            return BadRequest("Please upload a pgn file.");
       }

       if(!Path.GetExtension(file.FileName).Equals(".pgn", StringComparison.OrdinalIgnoreCase)){
            return BadRequest("Ensure that file type is .pgn");
       }

       using var reader = new StreamReader(file.OpenReadStream());
       string pgn = await reader.ReadToEndAsync();
       var result = await _gameAnalysisService.Analyze(pgn, depth);
       return Ok(result);
    }
    
    [HttpGet]
    [Route("display")]
    public IActionResult Display([FromQuery] string fen){
        return Ok(_gameAnalysisService.DisplayBoard(fen));
    }

}