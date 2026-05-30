using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Mappers;
using arcana_exchange_cs.Services;
using arcana_exchange_cs.Utils.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace arcana_exchange_cs.Controllers;

[ApiController]
[Route("api/player")]
public class PlayerController(PlayerService playerService, CardService cardService) : ControllerBase
{
    [HttpGet("{playerId:long}")]
    public async Task<ActionResult<PlayerDto>> GetPlayer(long playerId)
    {
        var player = await playerService.GetPlayer(playerId);
        var cards = await cardService.GetPlayerCardsAsync(playerId);
        return Ok(player.ToDto(cards));
    }

    [HttpPost("{playerId:long}/create")]
    public async Task<ActionResult<PlayerDto>> CreatePlayer(long playerId)
    {
        var player = await playerService.CreatePlayer(playerId);
        return Ok(player.ToDto());
    }

    [HttpPut("{playerId:long}/cards/html")]
    public async Task<IActionResult> UpdatePlayerCardHtml([FromRoute] long playerId)
    {
        using var reader = new StreamReader(Request.Body);

        var html = await reader.ReadToEndAsync();
        await playerService.UpdateCards(playerId, html, DataType.Html);
        return NoContent();
    }

    [HttpPut("{playerId:long}/cards/json")]
    public async Task<IActionResult> UpdatePlayerCardJson([FromRoute] long playerId, [FromBody] JsonElement json)
    {
        var rawJson = json.ValueKind == JsonValueKind.String
        ? json.GetString()!
        : json.GetRawText();
        await playerService.UpdateCards(playerId, rawJson, DataType.Json);
        return NoContent();
    }

    [HttpPut("{playerId:long}/cards/manual")]
    public async Task<IActionResult> UpdatePlayerCardManual([FromRoute] long playerId, [FromBody] List<PlayerCardDto> input)
    {
        await playerService.UpdateCards(playerId, input);
        return NoContent();
    }

    [HttpPut("{playerId:long}/info")]
    public async Task<ActionResult<PlayerDto>> UpdatePlayerInfo(long playerId)
    {
        return Ok((await playerService.UpdateProfile(playerId)).ToDto());
    }

    [HttpPost("{playerId:long}/verification-code")]
    public async Task<ActionResult<string>> RequestCode(long playerId)
    {
        return Ok(await playerService.RequestCode(playerId));
    }

    [HttpGet("{playerId:long}/verify")]
    public async Task<ActionResult<bool>> VerifyCode(long playerId)
    {
        return Ok(await playerService.VerifyCode(playerId));
    }

    [HttpGet("{playerId:long}/match")]
    public async Task<ActionResult<List<MatchDto>>> GetPlayersPerfectMatch(long playerId)
    {
        return Ok(await cardService.GetPlayersPerfectMatchAsync(playerId));
    }
}