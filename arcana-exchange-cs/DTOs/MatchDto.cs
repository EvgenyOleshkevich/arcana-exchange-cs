namespace arcana_exchange_cs.DTOs;

public record MatchDto(
    PlayerDto Player,
    List<long> CardsYouCanGive,
    List<long> CardsYouCanReceive
);