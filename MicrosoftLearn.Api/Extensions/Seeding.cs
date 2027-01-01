using Infra.Domain;
using Infra.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace MicrosoftLearn.Api.Extensions;

public static class Seeding
{

    public static async void UseSeeding(this WebApplication app, CancellationToken ct = default)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync(ct);

        if (!db.Categoria.Any())
        {
            await db.Categoria.AddRangeAsync(
                new Categoria("Decoração"),
                new Categoria("Tecnologia"),
                new Categoria("Entretenimento"),
                new Categoria("Mobiliário"));
        }
        await db.SaveChangesAsync(ct);

        if (!db.Produto.Any())
        {
            await db.Produto.AddRangeAsync(
                new Produto("123u", "Cadeira", 15.99m, 152, 4),
                new Produto("491s", "Teclado", 150.99m, 200, 2),
                new Produto("291d", "Blue Ray Harry Potter", 29.99m, 49, 3),
                new Produto("958f", "Gabinete", 130.99m, 100, 2));
        }
        await db.SaveChangesAsync(ct);
    }
}