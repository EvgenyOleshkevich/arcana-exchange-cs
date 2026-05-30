using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Entities;
using arcana_exchange_cs.Exceptions;
using HtmlAgilityPack;
using System.Text.Json;

namespace arcana_exchange_cs.Utils;

public static class TarotParser
{

    public static List<ParsedCard> ParseHtml(string html)
    {
        try
        {
            var document = new HtmlDocument();

        document.LoadHtml(html);

        return document
            .DocumentNode
            .SelectNodes("//*[contains(@class,'tarot-item')]")?
            .Select(ParseCard)
            .Where(card => card.Quantity != 0)
            .ToList()
            ?? [];
        }
        catch (Exception ex)
        {
            throw new InvalidHoyolabHtmlException(
                "Invalid HoYoLAB HTML",
                ex);
        }
    }

    private static ParsedCard ParseCard(HtmlNode item)
    {
        var name = item
            .SelectSingleNode(".//*[contains(@class,'tarot-name')]")?
            .InnerText
            .Trim() ?? "";

        var image = item.SelectSingleNode(".//img");

        var imageUrl = image?
            .GetAttributeValue("src", "") ?? "";

        var isMissing = imageUrl.Contains("tarot_default");

        var quantity = 0;

        if (!isMissing)
        {
            var unlockNum = item.SelectSingleNode(".//*[contains(@class,'unlock-num')]");

            quantity = unlockNum == null
                ? 1
                : int.Parse(unlockNum.InnerText.Trim());
        }

        return new ParsedCard(
            name,
            quantity,
            ExtractImageCode(imageUrl)
        );
    }

    public static List<ParsedCard> ParseJson(string json)
    {
        HoyolabCardsResponse? response;

        try
        {
            response = JsonSerializer.Deserialize<HoyolabCardsResponse>(json);
        }
        catch (JsonException ex)
        {
            throw new InvalidHoyolabJsonException(
                "Invalid HoYoLAB JSON",
                ex);
        }

        var cards = response?.Data?.TarotCardState?.List
            ?? throw new InvalidHoyolabJsonException(
                "Invalid HoYoLAB JSON");

        return cards
                .Where(card => card.Unlocked && card.UnlockNum > 0)
                .Select(card => new ParsedCard(
                        card.Name,
                        card.UnlockNum,
                        ExtractImageCode(card.Icon)
                ))
                .ToList();

    }

    private static string ExtractImageCode(string imageUrl)
    {
        var start = imageUrl.LastIndexOf('/') + 1;
        var end = imageUrl.LastIndexOf('.');

        if (start <= 0 || end <= start)
        {
            throw new BadRequestException($"Invalid image url: {imageUrl}");
        }

        return imageUrl[start..end];
    }
}
