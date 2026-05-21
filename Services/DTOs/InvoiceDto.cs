using Services.Enums;

namespace Services.DTOs;

public sealed record InvoiceDto(
    int Id,
    string Number,
    DateTime Date,
    int ClientId,
    string ClientName,
    decimal TimbreFiscal,
    InvoiceStatus Status,
    IReadOnlyList<InvoiceLineDto> Lines
);

