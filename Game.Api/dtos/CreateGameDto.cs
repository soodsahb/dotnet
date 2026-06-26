using System.ComponentModel.DataAnnotations;

namespace Game.Api.Dtos;

public record class CreateGameDto(

[Required] string Name,
string Genre,
decimal Price,
DateOnly ReleaseDate
);