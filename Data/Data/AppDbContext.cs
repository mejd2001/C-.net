using Services.Entities;
using Services.Enums;
using Microsoft.EntityFrameworkCore;

namespace Data.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Address).HasMaxLength(400);
            b.Property(x => x.TaxId).HasMaxLength(50);
            b.Property(x => x.Phone).HasMaxLength(50);
            b.Property(x => x.Email).HasMaxLength(200);
        });

        modelBuilder.Entity<Product>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(800);
            b.Property(x => x.UnitPriceHT).HasPrecision(18, 3);
            b.Property(x => x.StockQuantity).HasPrecision(18, 3);
            b.Property(x => x.TvaRate).HasConversion<int>();
        });

        modelBuilder.Entity<Invoice>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Number).HasMaxLength(20).IsRequired();
            b.HasIndex(x => x.Number).IsUnique();
            b.Property(x => x.TimbreFiscal).HasPrecision(18, 3);
            b.Property(x => x.Status).HasConversion<int>();

            b.HasOne(x => x.Client)
                .WithMany(c => c.Invoices)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InvoiceLine>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Quantity).HasPrecision(18, 3);
            b.Property(x => x.UnitPriceHT).HasPrecision(18, 3);
            b.Property(x => x.TvaRate).HasConversion<int>();

            b.HasOne(x => x.Invoice)
                .WithMany(i => i.Lines)
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Product)
                .WithMany(p => p.InvoiceLines)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AppSetting>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Key).HasMaxLength(200).IsRequired();
            b.Property(x => x.Value).HasMaxLength(4000).IsRequired();
            b.HasIndex(x => x.Key).IsUnique();
        });

        // Default settings (can be edited via UI)
        modelBuilder.Entity<AppSetting>().HasData(
            new AppSetting { Id = 1, Key = "Company.Name", Value = "Société Démo" },
            new AppSetting { Id = 2, Key = "Company.Address", Value = "Tunis, Tunisie" },
            new AppSetting { Id = 3, Key = "Company.TaxId", Value = "MF1234567" },
            new AppSetting { Id = 4, Key = "Company.Phone", Value = "+216 00 000 000" },
            new AppSetting { Id = 5, Key = "Company.RIB", Value = "RIB 00 000 00000000000000" },
            new AppSetting { Id = 6, Key = "Invoice.TimbreFiscalDefault", Value = "1.000" }
        );
    }
}

