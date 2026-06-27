using System;
namespace Game.Api.Models;

public class Gamee
{
    public int Id {get;set;}

    public required string Name{get;set;}

    public Genre? Genre {get;set;}

    public int GenreId {get;set;}

    public decimal Price{get;set;}

    public DateOnly RelaseDate{get;set;}
}