namespace Game.Api.Dtos;

public record class UpdateGameDto
(
    String Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
