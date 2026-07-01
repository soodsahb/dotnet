using System.ComponentModel.DataAnnotations;

namespace Game.Api.Dtos;

public record class CreateGameDto(

[Required][StringLength(50)] string Name,
[Range(1,100)]int GenreId,
[Range(1,100)]decimal Price,
DateOnly ReleaseDate
);