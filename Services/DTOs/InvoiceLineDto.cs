using Services.Enums;

namespace Services.DTOs;

public sealed record InvoiceLineDto(
    int Id,
    int ProductId,
    string ProductName,
    decimal Quantity,
    decimal UnitPriceHT,
    TvaRate TvaRate
);

