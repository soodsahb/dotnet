using System.ComponentModel.DataAnnotations;

namespace Game.Api.Dtos;

public record class CreateGameDto(

[Required][StringLength(50)] string Name,
string Genre,
[Range(1,100)]decimal Price,
DateOnly ReleaseDate
);