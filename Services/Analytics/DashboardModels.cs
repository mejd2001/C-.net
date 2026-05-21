using Services.Enums;

namespace Services.Analytics;

public sealed record DateRange(DateTime? From, DateTime? To);

public sealed record VatSummary(
    decimal TotalVat,
    IReadOnlyDictionary<TvaRate, decimal> VatByRate,
    decimal TotalTimbre
);

public sealed record SalesSummary(
    decimal TotalHt,
    decimal TotalTtc,
    IReadOnlyList<MonthlySalesPoint> Monthly,
    IReadOnlyList<TopItemPoint> TopClientsByHt,
    IReadOnlyList<TopItemPoint> TopProductsByHt
);

public sealed record MonthlySalesPoint(int Year, int Month, decimal TotalHt, decimal TotalTtc);
public sealed record TopItemPoint(string Label, decimal Value);

