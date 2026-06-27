using System;
using Game.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Game.Api.Data;

public class GameStoreContext(DbContextOptions<GameStoreContext> options):DbContext(options)
{
    public DbSet<Gamee> Games=>Set<Gamee>();

    public DbSet<Genre> Genres=> Set<Genre>();
}