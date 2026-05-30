namespace arcana_exchange_cs.DTOs;

public record CardExchangePlayersDto(
    List<PlayerDto> OfferedBy,
    List<PlayerDto> WantedBy
);
