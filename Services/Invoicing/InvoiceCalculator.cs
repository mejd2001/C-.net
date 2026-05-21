using Services.DTOs;
using Services.Common;
using Services.Enums;

namespace Services.Invoicing;

public static class InvoiceCalculator
{
    public static decimal LineTotalHT(decimal quantity, decimal unitPriceHt) =>
        Tnd.Round(quantity * unitPriceHt);

    public static decimal LineTvaAmount(decimal lineHt, TvaRate rate) =>
        Tnd.Round(lineHt * ((decimal)rate / 100m));

    public static InvoiceTotals CalculateTotals(IEnumerable<InvoiceLineDto> lines, decimal timbreFiscal)
    {
        var tvaByRate = new Dictionary<TvaRate, decimal>();
        decimal totalHt = 0m;

        foreach (var line in lines)
        {
            var lineHt = LineTotalHT(line.Quantity, line.UnitPriceHT);
            totalHt += lineHt;

            var tva = LineTvaAmount(lineHt, line.TvaRate);
            if (tvaByRate.TryGetValue(line.TvaRate, out var current))
                tvaByRate[line.TvaRate] = Tnd.Round(current + tva);
            else
                tvaByRate[line.TvaRate] = tva;
        }

        totalHt = Tnd.Round(totalHt);
        return InvoiceTotals.Create(totalHt, tvaByRate, timbreFiscal);
    }
}

