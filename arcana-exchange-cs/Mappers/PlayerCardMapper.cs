using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Entities;

namespace arcana_exchange_cs.Mappers;

public static class PlayerCardMapper
{
    public static PlayerCardDto ToDto(this PlayerCard pc)
    {
        return new PlayerCardDto(
            pc.CardId,
            pc.Quantity);
    }
}
