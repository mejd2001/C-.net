namespace Services.DTOs;

public sealed record CompanyInfoDto(
    string Name,
    string Address,
    string TaxId,
    string Phone,
    string Rib
);

