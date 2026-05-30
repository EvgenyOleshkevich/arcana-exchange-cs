using arcana_exchange_cs.Utils.Enums;

namespace arcana_exchange_cs.DTOs;

public record PlayerDto(
    long PlayerId,

    string Name,

    string AvatarPath,

    Server Server,

    int CountCards,

    DateTime? ProfileUpdatedAt,

    DateTime? CardsUpdatedAt,

    IReadOnlyList<PlayerCardDto> Cards
);

