using Game.Api.Dtos;
using Game.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


app.MapGamesEndpoints();
app.Run();
