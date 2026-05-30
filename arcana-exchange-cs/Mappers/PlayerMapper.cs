using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Entities;

namespace arcana_exchange_cs.Mappers;
public static class PlayerMapper
{
    public static PlayerDto ToDto(this Player player)
    {
        return ToDto(player, new List<PlayerCard>());
    }

    public static PlayerDto ToDto(this Player player, List<PlayerCard> cards)
    {
        return new PlayerDto(
                player.PlayerId,
                player.Name,
                player.AvatarPath,
                player.Server,
                player.CountCards,
                player.ProfileUpdatedAt,
                player.CardsUpdatedAt,
                cards.Select(card=> card.ToDto()).ToList());
    }
}
