namespace Services.DTOs;

public sealed record AppSettingsDto(
    CompanyInfoDto Company,
    decimal TimbreFiscalDefault
);

