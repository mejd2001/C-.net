using Services.Entities;
using Services.Enums;
using Microsoft.EntityFrameworkCore;

namespace Data.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        if (!await TableExistsAsync(db, "Clients", ct))
        {
            await db.Database.EnsureDeletedAsync(ct);
            await db.Database.MigrateAsync(ct);
        }

        if (!await db.Clients.AnyAsync(ct))
        {
            db.Clients.AddRange(
                new Client
                {
                    Name = "Client Démo SARL",
                    Address = "Avenue Habib Bourguiba, Tunis",
                    TaxId = "MF7654321",
                    Phone = "+216 71 000 111",
                    Email = "contact@client-demo.tn"
                },
                new Client
                {
                    Name = "Boutique Carthage",
                    Address = "La Marsa, Tunis",
                    TaxId = "MF1122334",
                    Phone = "+216 55 222 333",
                    Email = "admin@carthage.tn"
                });

            db.Products.AddRange(
                new Product { Name = "Service de consultation", Description = "Prestation", UnitPriceHT = 150.000m, TvaRate = TvaRate.Tva19, StockQuantity = 0m },
                new Product { Name = "Article A", Description = "Produit taxable", UnitPriceHT = 35.500m, TvaRate = TvaRate.Tva19, StockQuantity = 100.000m },
                new Product { Name = "Article B", Description = "Produit à taux réduit", UnitPriceHT = 20.000m, TvaRate = TvaRate.Tva7, StockQuantity = 5.000m });

            await db.SaveChangesAsync(ct);
        }

        if (!await db.Invoices.AnyAsync(ct))
        {
            var client = await db.Clients.OrderBy(c => c.Id).FirstAsync(ct);
            var products = await db.Products.OrderBy(p => p.Id).Take(2).ToListAsync(ct);

            db.Invoices.Add(new Invoice
            {
                Number = $"{DateTime.Today.Year}-0001",
                Date = DateTime.Today.AddDays(-15),
                ClientId = client.Id,
                TimbreFiscal = 1.000m,
                Status = InvoiceStatus.Issued,
                Lines =
                {
                    new InvoiceLine
                    {
                        ProductId = products[0].Id,
                        Quantity = 2m,
                        UnitPriceHT = products[0].UnitPriceHT,
                        TvaRate = products[0].TvaRate
                    },
                    new InvoiceLine
                    {
                        ProductId = products[1].Id,
                        Quantity = 5m,
                        UnitPriceHT = products[1].UnitPriceHT,
                        TvaRate = products[1].TvaRate
                    }
                }
            });

            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task<bool> TableExistsAsync(AppDbContext db, string tableName, CancellationToken ct)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync(ct);
        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $name;";
            var p = cmd.CreateParameter();
            p.ParameterName = "$name";
            p.Value = tableName;
            cmd.Parameters.Add(p);
            var count = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
            return count > 0;
        }
        finally
        {
            if (conn.State == System.Data.ConnectionState.Open)
                await conn.CloseAsync();
        }
    }
}
