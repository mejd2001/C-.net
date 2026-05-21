using Services.Common;
using Services.Enums;

namespace Services.Invoicing;

public sealed record InvoiceTotals(
    decimal TotalHT,
    IReadOnlyDictionary<TvaRate, decimal> TvaByRate,
    decimal TotalTva,
    decimal TimbreFiscal,
    decimal TotalTTC
)
{
    public static InvoiceTotals Create(decimal totalHt, Dictionary<TvaRate, decimal> tvaByRate, decimal timbreFiscal)
    {
        var totalTva = Tnd.Round(tvaByRate.Values.Sum());
        var totalTtc = Tnd.Round(totalHt + totalTva + timbreFiscal);
        return new InvoiceTotals(
            TotalHT: Tnd.Round(totalHt),
            TvaByRate: tvaByRate,
            TotalTva: totalTva,
            TimbreFiscal: Tnd.Round(timbreFiscal),
            TotalTTC: totalTtc
        );
    }
}

