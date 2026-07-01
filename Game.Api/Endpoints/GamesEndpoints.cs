using System;
using Game.Api.Data;
using Game.Api.Dtos;
using Game.Api.Models;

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
       var group=app.MapGroup("/games");

       

//get /games

group.MapGet("/",()=>games);



//get /games/1

group.MapGet("/{id}",(int id)=>{
    var game=games.Find(game=>game.Id==id);

    return game is null? Results.NotFound():Results.Ok(game);
    }
    )
 .WithName(EndpointName);

//post games

group.MapPost("/",(CreateGameDto newGame,GameStoreContext dbContext) =>
{
   Gamee game= new()
   {
       Name=newGame.Name,
       GenreId=newGame.GenreId,
       Price=newGame.Price,
       RelaseDate=newGame.ReleaseDate
   };

   dbContext.Games.Add(game);
   dbContext.SaveChanges();

   GameDetailsDto gameDetails= new(
    game.Id,
    game.Name,
    game.GenreId,
    game.Price,
    game.RelaseDate
   );
   

   return Results.CreatedAtRoute(EndpointName,new {id=gameDetails.Id},gameDetails);
});

//put route 

group.MapPut("/{id}", (int id,UpdateGameDto updateGame) =>
{
    var index=games.FindIndex(game=>game.Id==id);

    if (index == -1)
    {
        return Results.NotFound();
    }

    games[index]= new GameDto(
        id,
        updateGame.Name,
        updateGame.Genre,
        updateGame.Price,
        updateGame.ReleaseDate
    );

    return Results.NoContent();
});

//delete 

group.MapDelete("/{id}",(int id) =>
{
    games.RemoveAll(game=>game.Id==id);

    return Results.NoContent();
});
    }

}