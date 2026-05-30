using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Entities;
using arcana_exchange_cs.Services;
using arcana_exchange_cs.Utils.Enums;
using Microsoft.AspNetCore.Mvc;

namespace arcana_exchange_cs.Controllers;

[ApiController]
[Route("api/cards")]
public class CardController( CardService cardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Card>>> getCards()
    {
        return Ok(await cardService.GetAllCardsAsync());
    }

    [HttpGet("{cardId}/offers")]
        public async Task<ActionResult<List<PlayerDto>>> getPlayersOfferingCard(
        [FromRoute] long cardId,
        [FromQuery] Server server
    )
    {
        return Ok(await cardService.GetPlayersOfferingCardAsync(cardId, server));
    }

    [HttpGet("{cardId}/wanted")]
        public async Task<ActionResult<List<PlayerDto>>> getPlayersWantingCard(
        [FromRoute] long cardId,
        [FromQuery] Server server
    )
    {
        return Ok(await cardService.GetPlayersWantingCardAsync(cardId, server));
    }

    [HttpGet("{cardId}/exchange-players")]
        public async Task<ActionResult<CardExchangePlayersDto>> getPlayersExchangingCard(
        [FromRoute] long cardId,
        [FromQuery] Server server
    )
    {
        return Ok(new CardExchangePlayersDto(
            await cardService.GetPlayersOfferingCardAsync(cardId, server),
            await cardService.GetPlayersWantingCardAsync(cardId, server)));
    }
}
