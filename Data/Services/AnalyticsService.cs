using Services.Analytics;
using Services.DTOs;
using Services.Invoicing;
using Services.Interfaces;
using Services.Common;
using Services.Enums;
using Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Data.Services;

public sealed class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _db;

    public AnalyticsService(AppDbContext db) => _db = db;

    public async Task<VatSummary> GetVatSummaryAsync(DateRange range, CancellationToken ct = default)
    {
        var q = _db.Invoices
            .AsNoTracking()
            .Include(i => i.Lines)
            .AsQueryable();

        if (range.From is not null) q = q.Where(i => i.Date >= range.From.Value.Date);
        if (range.To is not null) q = q.Where(i => i.Date <= range.To.Value.Date);

        var invoices = await q.ToListAsync(ct);

        var vatByRate = new Dictionary<TvaRate, decimal>();
        decimal totalTimbre = 0m;
        foreach (var inv in invoices)
        {
            totalTimbre += inv.TimbreFiscal;
            foreach (var l in inv.Lines)
            {
                var lineHt = InvoiceCalculator.LineTotalHT(l.Quantity, l.UnitPriceHT);
                var vat = InvoiceCalculator.LineTvaAmount(lineHt, l.TvaRate);
                vatByRate[l.TvaRate] = Tnd.Round((vatByRate.TryGetValue(l.TvaRate, out var v) ? v : 0m) + vat);
            }
        }

        var totalVat = Tnd.Round(vatByRate.Values.Sum());
        return new VatSummary(
            TotalVat: totalVat,
            VatByRate: vatByRate,
            TotalTimbre: Tnd.Round(totalTimbre)
        );
    }

    public async Task<SalesSummary> GetSalesSummaryAsync(DateRange range, int topN = 10, CancellationToken ct = default)
    {
        var q = _db.Invoices
            .AsNoTracking()
            .Include(i => i.Client)
            .Include(i => i.Lines).ThenInclude(l => l.Product)
            .AsQueryable();

        if (range.From is not null) q = q.Where(i => i.Date >= range.From.Value.Date);
        if (range.To is not null) q = q.Where(i => i.Date <= range.To.Value.Date);

        var invoices = await q.ToListAsync(ct);

        var monthly = new Dictionary<(int y, int m), (decimal ht, decimal ttc)>();
        var clientHt = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        var productHt = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        decimal totalHt = 0m;
        decimal totalTtc = 0m;

        foreach (var inv in invoices)
        {
            var linesDto = inv.Lines.Select(l => new InvoiceLineDto(
                Id: l.Id,
                ProductId: l.ProductId,
                ProductName: l.Product?.Name ?? "",
                Quantity: l.Quantity,
                UnitPriceHT: l.UnitPriceHT,
                TvaRate: l.TvaRate
            )).ToList();

            var totals = InvoiceCalculator.CalculateTotals(linesDto, inv.TimbreFiscal);
            totalHt = Tnd.Round(totalHt + totals.TotalHT);
            totalTtc = Tnd.Round(totalTtc + totals.TotalTTC);

            var key = (inv.Date.Year, inv.Date.Month);
            monthly.TryGetValue(key, out var cur);
            monthly[key] = (Tnd.Round(cur.ht + totals.TotalHT), Tnd.Round(cur.ttc + totals.TotalTTC));

            var clientName = inv.Client?.Name ?? "Inconnu";
            clientHt[clientName] = Tnd.Round((clientHt.TryGetValue(clientName, out var ch) ? ch : 0m) + totals.TotalHT);

            foreach (var l in inv.Lines)
            {
                var pName = l.Product?.Name ?? "Produit";
                var lineHt = InvoiceCalculator.LineTotalHT(l.Quantity, l.UnitPriceHT);
                productHt[pName] = Tnd.Round((productHt.TryGetValue(pName, out var ph) ? ph : 0m) + lineHt);
            }
        }

        var monthlyPoints = monthly
            .OrderBy(k => k.Key.y).ThenBy(k => k.Key.m)
            .Select(k => new MonthlySalesPoint(k.Key.y, k.Key.m, k.Value.ht, k.Value.ttc))
            .ToList();

        var topClients = clientHt
            .OrderByDescending(kv => kv.Value)
            .Take(topN)
            .Select(kv => new TopItemPoint(kv.Key, kv.Value))
            .ToList();

        var topProducts = productHt
            .OrderByDescending(kv => kv.Value)
            .Take(topN)
            .Select(kv => new TopItemPoint(kv.Key, kv.Value))
            .ToList();

        return new SalesSummary(
            TotalHt: totalHt,
            TotalTtc: totalTtc,
            Monthly: monthlyPoints,
            TopClientsByHt: topClients,
            TopProductsByHt: topProducts
        );
    }
}

