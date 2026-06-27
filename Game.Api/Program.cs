using Game.Api.Data;
using Game.Api.Dtos;
using Game.Api.Endpoints;
using Game.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.AddGameStoreDb();

var app = builder.Build();

app.MigrateDb();
app.MapGamesEndpoints();
app.Run();
