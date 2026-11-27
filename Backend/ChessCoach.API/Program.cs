using ChessCoach.API.Contracts;
using ChessCoach.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IParseService, ParseService>();
builder.Services.AddScoped<IStockfishService, StockfishService>();
builder.Services.AddScoped<IGameAnalysisService, GameAnalysisService>(); 

var app = builder.Build();

app.MapControllers();

app.Run();

