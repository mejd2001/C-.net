using Services.Enums;

namespace Services.DTOs;

public sealed record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal UnitPriceHT,
    TvaRate TvaRate
);

