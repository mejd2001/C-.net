namespace Services.DTOs;

public sealed record ClientDto(
    int Id,
    string Name,
    string Address,
    string TaxId,
    string Phone,
    string Email
);

