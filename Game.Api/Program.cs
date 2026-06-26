using Game.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = [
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

app.MapGet("/", () => "Hello World!");

//get /games

app.MapGet("/games",()=>games);

const string EndpointName = "GetGame";

//get /games/1

app.MapGet("/games/{id}",(int id)=>{
    var game=games.Find(game=>game.Id==id);

    return game is null? Results.NotFound():Results.Ok(game);
    }
    )
 .WithName(EndpointName);

//post games

app.MapPost("/games",(CreateGameDto newGame) =>
{
   GameDto game= new(
       games.Count+1,
       newGame.Name,
       newGame.Genre,
       newGame.Price,
       newGame.ReleaseDate

   ); 

   games.Add(game);

   return Results.CreatedAtRoute(EndpointName,new {id=game.Id},game);
});

//put route 

app.MapPut("/games/{id}", (int id,UpdateGameDto updateGame) =>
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

app.MapDelete("/games/{id}",(int id) =>
{
    games.RemoveAll(game=>game.Id==id);

    return Results.NoContent();
});

app.Run();
