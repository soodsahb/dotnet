using System;
using Game.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Game.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        context.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var connectionString=builder.Configuration.GetConnectionString("GameStoreDb");
builder.Services.AddSqlite<GameStoreContext>(connectionString, optionsAction: options => options.UseSeeding((context, _) =>
{
    if(!context.Set<Genre>().Any())
    {
        context.Set<Genre>().AddRange(
            new Genre{Name="Action"},
            new Genre{Name="Adventure"},
            new Genre{Name="RPG"},
            new Genre{Name="Sports"},
            new Genre{Name="Strategy"}
        );
        context.SaveChanges();
    }
}));
    }
}