using System;
using Game.Api.Data;
using Game.Api.Dtos;
using Game.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Game.Api.Endpoints;

public static class GamesEndPoints
{
    const string EndpointName = "GetGame";

    private static readonly List<GameDto> games = [
    new (

        1,
        "Street Fighter 2",
        "FIGHTING",
        19.99M,
        new DateOnly(1992,7,15)
    ),
     new (

        2,
        "Street Fighter 3",
        "FIGHTING",
        19.99M,
        new DateOnly(1992,7,15)
    ),

];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");



        //get /games

        group.MapGet("/", async (GameStoreContext dbContext) => await dbContext.Games.Include(g => g.Genre).Select(game => new GameDto(
            game.Id,
            game.Name,
             game.Genre!.Name,
            game.Price,
            game.RelaseDate
        )).ToListAsync()
        );



        //get /games/1

        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var game = await dbContext.Games.FindAsync(id);

            return game is null ? Results.NotFound() : Results.Ok(
        new GameDetailsDto(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.RelaseDate
            ));
        }
            )
         .WithName(EndpointName);

        //post games

        group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            Gamee game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                RelaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();

            GameDetailsDto gameDetails = new(
     game.Id,
     game.Name,
     game.GenreId,
     game.Price,
     game.RelaseDate
    );


            return Results.CreatedAtRoute(EndpointName, new { id = gameDetails.Id }, gameDetails);
        });

        //put route

        group.MapPut("/{id}", async (int id, UpdateGameDto updateGame, GameStoreContext dbContext) =>
        {
            var game = await dbContext.Games.FindAsync(id);

            if (game is null)
            {
                return Results.NotFound();
            }

            game.Name = updateGame.Name;
            game.GenreId = updateGame.GenreId;
            game.Price = updateGame.Price;
            game.RelaseDate = updateGame.ReleaseDate;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        //delete

        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games.Where(g => g.Id == id).ExecuteDeleteAsync();

            return Results.NoContent();
        });
    }

}