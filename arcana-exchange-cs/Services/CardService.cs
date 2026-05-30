using arcana_exchange_cs.Data;
using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Entities;
using arcana_exchange_cs.Mappers;
using arcana_exchange_cs.Utils.Enums;
using Microsoft.EntityFrameworkCore;

namespace arcana_exchange_cs.Services;

public class CardService(AppDbContext context)
{

    public async Task<List<Card>> GetAllCardsAsync()
    {
        return await context.Cards
            .OrderBy(c => c.CardId)
            .ToListAsync();
    }

    public async Task<List<PlayerCard>> GetPlayerCardsAsync(long playerId)
    {
        return await context.PlayerCards
            .Where(c => c.PlayerId == playerId)
            .OrderBy(c => c.CardId)
            .ToListAsync();
    }

    internal async Task RecalculateAllAsync(List<Card> cards)
    {
        var totalPlayers = await context.Players.CountAsync();

        foreach (var card in cards)
        {
            var cardId = card.CardId;

            var ownersCount = await context.PlayerCards
                .CountAsync(pc => pc.CardId == cardId);

            var ownedCount = await context.PlayerCards
                .Where(pc => pc.CardId == cardId)
                .SumAsync(pc => pc.Quantity);

            var offeredCount = await context.PlayerCards
                .Where(pc => pc.CardId == cardId && pc.Quantity > 1)
                .SumAsync(pc => pc.Quantity - 1);

            card.CountWanted = totalPlayers - ownersCount;
            card.CountOwned = ownedCount;
            card.CountOffered = offeredCount;
        }
    }

    public async Task<List<PlayerDto>> GetPlayersOfferingCardAsync(long cardId, Server server)
    {
        return await context.PlayerCards
            .Where(pc =>
                pc.CardId == cardId &&
                pc.Quantity > 1 &&
                pc.Player.Server == server)
            .Select(pc => pc.Player.ToDto())
            .Take(20)
            .ToListAsync();
    }

    public async Task<List<PlayerDto>> GetPlayersHavingCardAsync(long cardId, Server server)
    {
        return await context.PlayerCards
            .Where(pc =>
                pc.CardId == cardId &&
                pc.Quantity > 0 &&
                pc.Player.Server == server)
            .Select(pc => pc.Player.ToDto())
            .Take(20)
            .ToListAsync();
    }

    public async Task<List<PlayerDto>> GetPlayersWantingCardAsync(long cardId, Server server)
    {
        return await context.Players
            .Where(p =>
                p.Server == server &&
                !context.PlayerCards.Any(pc =>
                    pc.PlayerId == p.PlayerId &&
                    pc.CardId == cardId))
            .Select(p => p.ToDto())
            .Take(20)
            .ToListAsync();
    }

    public async Task<List<MatchDto>> GetPlayersPerfectMatchAsync(long playerId)
    {
        var allCardIds = await context.Cards
            .Select(c => c.CardId)
            .ToListAsync();

        var myCards = await context.PlayerCards
            .Where(pc => pc.PlayerId == playerId)
            .ToListAsync();

        var myOffer = GetOffers(myCards);
        var myNeed = GetWanted(myCards, allCardIds);

        if (myOffer.Count == 0 || myNeed.Count == 0)
        {
            return [];
        }

        var players = await context.Players
            .Where(p => p.PlayerId != playerId)
            .ToListAsync();

        var playerIds = players
            .Select(p => p.PlayerId)
            .Append(playerId)
            .ToList();

        var allCards = await context.PlayerCards
            .Where(pc => playerIds.Contains(pc.PlayerId))
            .ToListAsync();

        var cardsByPlayerId = allCards
            .GroupBy(pc => pc.PlayerId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<MatchDto>();

        foreach (var player in players)
        {
            var otherCards = cardsByPlayerId.GetValueOrDefault(player.PlayerId, []);

            var otherOffer = GetOffers(otherCards);
            var otherNeed = GetWanted(otherCards, allCardIds);

            var match = BuildMatchDto(
                player,
                myOffer,
                myNeed,
                otherOffer,
                otherNeed
            );

            if (match.CardsYouCanGive.Count > 0 &&
                match.CardsYouCanReceive.Count > 0)
            {
                result.Add(match);
            }
        }

        return result;
    }

    private static List<long> GetOffers(List<PlayerCard> playerCards)
    {
        return playerCards
            .Where(pc => pc.Quantity > 1)
            .Select(pc => pc.CardId)
            .ToList();
    }

    private static HashSet<long> GetWanted(List<PlayerCard> playerCards, List<long> allCardIds)
    {
        var ownedCardIds = playerCards
            .Select(pc => pc.CardId)
            .ToHashSet();

        return allCardIds
            .Where(cardId => !ownedCardIds.Contains(cardId))
            .ToHashSet();
    }

    private static MatchDto BuildMatchDto(
        Player player,
        List<long> myOffer,
        HashSet<long> myNeed,
        List<long> otherOffer,
        HashSet<long> otherNeed)
    {
        var cardsYouCanGive = myOffer
            .Where(otherNeed.Contains)
            .ToList();

        var cardsYouCanReceive = otherOffer
            .Where(myNeed.Contains)
            .ToList();

        return new MatchDto(
            player.ToDto(),
            cardsYouCanGive,
            cardsYouCanReceive
        );
    }
}