namespace arcana_exchange_cs.DTOs;

public record ParsedCard(
    string Name,
    int Quantity,
    string ExternalImageCode
);