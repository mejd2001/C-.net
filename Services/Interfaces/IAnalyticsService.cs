using Services.Analytics;

namespace Services.Interfaces;

public interface IAnalyticsService
{
    Task<VatSummary> GetVatSummaryAsync(DateRange range, CancellationToken ct = default);
    Task<SalesSummary> GetSalesSummaryAsync(DateRange range, int topN = 10, CancellationToken ct = default);
}

