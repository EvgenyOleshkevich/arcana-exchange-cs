using arcana_exchange_cs.Configuration;
using arcana_exchange_cs.Data;
using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Entities;
using arcana_exchange_cs.Exceptions;
using arcana_exchange_cs.Utils;
using arcana_exchange_cs.Utils.Enums;
using Microsoft.EntityFrameworkCore;

namespace arcana_exchange_cs.Services;
public class PlayerService(AppOptions options,
    AppDbContext context,
    CardService cardService,
    PlayerCardService playerCardService,
    EnkaService enkaService,
    AvatarIconService avatarIconService)
{
    private static readonly TimeSpan UpdateProfileCooldown = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan UpdateCardCooldown = TimeSpan.FromMinutes(0);

    public async Task<List<Player>> GetAllPlayers()
    {
        return await context.Players.ToListAsync();
    }

    public async Task<Player> GetPlayer(long playerId)
    {
        return await context.Players.FirstOrDefaultAsync(p => p.PlayerId == playerId) is Player player
            ? player
            : throw new PlayerNotFoundException(playerId);
    }

    public async Task<Player> CreatePlayer(long id)
    {
        if (await context.Players.AnyAsync(p => p.PlayerId == id))
        {
            throw new BadRequestException("Player with this id already exists");
        }

        PlayerInfoResponse response = await enkaService.GetPlayerInfoAsync(id);
        var info = response.PlayerInfo;

        var player = new Player
        {
            Name = info.Nickname,
            AvatarPath = avatarIconService.GetIconPath(info.ProfilePicture.ResolvedId),
            VerificationCode = VerificationCodeGenerator.GenerateCode(),
            Server = GetServer(response.Region),
            CountCards = 0,
            ProfileUpdatedAt = NowForDb()
        };

        context.Players.Add(player);
        await context.SaveChangesAsync();

        return player;
    }

    public async Task UpdateCards(long id, List<PlayerCardDto> input)
    {
        var player = await GetPlayer(id);

        var info = (await enkaService.GetPlayerInfoAsync(id)).PlayerInfo;

        if (!options.Debug)
        {
            ValidateUpdateCardCooldown(player);
            if (info.Signature == null ||
                    player.VerificationCode == null ||
                    !info.Signature.Contains(player.VerificationCode))
            {
                throw new BadRequestException("Verification Code does not match");
            }
        }

        if (input.Count != input
                .Select(card => card.CardId)
                .Distinct()
                .Count())
        {
            throw new BadRequestException("Duplicate cards in inpit");
        }

        var sumCard = input.Sum(card => card.Quantity);
        if (!CountCardChecker.CanHaveCards(sumCard))
        {
            throw new BadRequestException(
                    "Suspicious profile:\n" +
                            "claimed cards exceed expected monthly maximum");
        }

        player.Name = info.Nickname;
        player.CountCards = sumCard;
        player.VerificationCode = null;
        player.AvatarPath = avatarIconService.GetIconPath(info.ProfilePicture.ResolvedId);
        player.ProfileUpdatedAt = NowForDb();
        player.CardsUpdatedAt = player.ProfileUpdatedAt;

        List<Card> allCards = await context.Cards.ToListAsync();
        Dictionary<long, Card> cardsById = allCards.ToDictionary(card => card.CardId);

        List<PlayerCard> playerCards = input.Select(cardInput =>
            {
                if (!cardsById.TryGetValue(cardInput.CardId, out var card))
                {
                    throw new CardNotFoundException(cardInput.CardId);
                }

                return new PlayerCard
                {
                    PlayerId = player.PlayerId,
                    Player = player,
                    CardId = card.CardId,
                    Card = card,
                    Quantity = cardInput.Quantity
                };
            })
            .ToList();

        await playerCardService.ReplacePlayerCardsAsync(player.PlayerId, playerCards);
        await cardService.RecalculateAllAsync(allCards);
        await context.SaveChangesAsync();
    }

    public async Task UpdateCards(long id, string data, DataType dataType)
    {
        var player = await GetPlayer(id);

        var info = (await enkaService.GetPlayerInfoAsync(id)).PlayerInfo;

        if (!options.Debug)
        {
            ValidateUpdateCardCooldown(player);
            if (info.Signature == null ||
                    player.VerificationCode == null ||
                    !info.Signature.Contains(player.VerificationCode))
            {
                throw new BadRequestException("Verification Code does not match");
            }
        }

        var parsedCards = dataType switch
        {
            DataType.Json => TarotParser.ParseJson(data),
            DataType.Html => TarotParser.ParseHtml(data),
            _ => throw new BadRequestException($"Unsupported data type: {dataType}")
        };

        if (parsedCards.Count != parsedCards
                .Select(card => card.ExternalImageCode)
                .Distinct()
                .Count())
        {
            throw new BadRequestException("Duplicate cards in input");
        }

        var sumCard = parsedCards.Sum(card => card.Quantity);
        if (!CountCardChecker.CanHaveCards(sumCard))
        {
            throw new BadRequestException(
                    "Suspicious profile:\n" +
                            "claimed cards exceed expected monthly maximum");
        }

        player.Name = info.Nickname;
        player.CountCards = sumCard;
        player.VerificationCode = null;
        player.AvatarPath = avatarIconService.GetIconPath(info.ProfilePicture.ResolvedId);
        player.ProfileUpdatedAt = NowForDb();
        player.CardsUpdatedAt = player.ProfileUpdatedAt;

        List<Card> allCards = await context.Cards.ToListAsync();
        Dictionary<string, Card> cardsByCode = allCards.ToDictionary(card => card.ExternalImageCode);
        Dictionary<string, Card> cardsByNameRu = allCards.ToDictionary(card => card.NameRu);
        Dictionary<string, Card> cardsByNameEn = allCards.ToDictionary(card => card.NameEn);
        HashSet<Card> updatedCards = [];

        List<PlayerCard> playerCards = parsedCards.Select(parsed =>
        {
            Card card = TryGetCard(parsed, cardsByCode, cardsByNameRu, cardsByNameEn, updatedCards);

            return new PlayerCard
            {
                PlayerId = player.PlayerId,
                Player = player,
                CardId = card.CardId,
                Card = card,
                Quantity = parsed.Quantity
            };
        })
            .ToList();

        await playerCardService.ReplacePlayerCardsAsync(player.PlayerId, playerCards);
        await cardService.RecalculateAllAsync(allCards);
        await context.SaveChangesAsync();
    }

    public async Task<Player> UpdateProfile(long id)
    {
        var player = await GetPlayer(id);

        ValidateUpdateProfileCooldown(player);

        var info = (await enkaService.GetPlayerInfoAsync(id)).PlayerInfo;
        player.Name = info.Nickname;
        player.AvatarPath = avatarIconService.GetIconPath(info.ProfilePicture.ResolvedId);
        player.ProfileUpdatedAt = NowForDb();

        await context.SaveChangesAsync();
        return player;
    }

    public async Task<string> RequestCode(long id)
    {
        var player = await GetPlayer(id);

        if (player.VerificationCode == null)
        {
            player.VerificationCode = VerificationCodeGenerator.GenerateCode();
            player.ProfileUpdatedAt = NowForDb();
            await context.SaveChangesAsync();
        }
        return player.VerificationCode;
    }

    public async Task<bool> VerifyCode(long id)
    {
        if (options.Debug)
        {
            return true;
        }
        var player = await GetPlayer(id);

        if (player.VerificationCode == null)
        {
            throw new BadRequestException("Verification code is null, you need request new code");
        }

        var info = (await enkaService.GetPlayerInfoAsync(id)).PlayerInfo;

        return info.Signature?.Contains(player.VerificationCode) == true;
    }

    public async Task Delete(long id)
    {
        var player = await GetPlayer(id);
        context.Players.Remove(player);
        await context.SaveChangesAsync();
    }

    private static Server GetServer(string region)
    {
        return region switch
        {
            "EU" => Server.EUROPE,
            "NA" => Server.AMERICA,
            "ASIA" => Server.ASIA,
            "TW" => Server.TW_HK_MO,
            _ => throw new BadRequestException($"Unknown region: {region}")
        };
    }

    private static Card TryGetCard(
        ParsedCard parsed,
        Dictionary<string, Card> cardsByCode,
        Dictionary<string, Card> cardsByNameRu,
        Dictionary<string, Card> cardsByNameEn,
        HashSet<Card> updatedCards)
    {

        if (cardsByCode.TryGetValue(parsed.ExternalImageCode, out var card))
        {
            return card;
        }

        if (cardsByNameRu.TryGetValue(parsed.Name, out card))
        {
            card.ExternalImageCode = parsed.ExternalImageCode;
            updatedCards.Add(card);
            return card;
        }
        if (cardsByNameEn.TryGetValue(parsed.Name, out card))
        {
            card.ExternalImageCode = parsed.ExternalImageCode;
            updatedCards.Add(card);
            return card;
        }
        throw new BadRequestException($"Unknown card name: {parsed.Name}");
    }

    private static void ValidateUpdateProfileCooldown(Player player)
    {
        if (player.CardsUpdatedAt == null)
        {
            return;
        }

        if (NowForDb() < player.CardsUpdatedAt + UpdateProfileCooldown)
        {
            throw new TooManyRequestsException(
                    "You can update profile only once per minute"
            );
        }
    }

    private static void ValidateUpdateCardCooldown(Player player)
    {
        if (player.CardsUpdatedAt == null)
        {
            return;
        }

        if (NowForDb() < player.CardsUpdatedAt + UpdateCardCooldown)
        {
            throw new TooManyRequestsException(
                    "You can update card only once per 5 minutes"
            );
        }
    }

    private static DateTime NowForDb()
    {
        return DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
    }

}
