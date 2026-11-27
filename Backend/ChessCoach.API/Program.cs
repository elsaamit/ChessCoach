using ChessCoach.API.Contracts;
using ChessCoach.API.Services;
using Microsoft.AspNetCore.Routing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IParseService, ParseService>();
builder.Services.AddScoped<IStockfishService, StockfishService>();
builder.Services.AddScoped<IGameAnalysisService, GameAnalysisService>(); 

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors("VueFrontend");
Console.WriteLine(typeof(ChessCoach.API.Controllers.ChessController).FullName);
app.MapControllers();

app.Run();

