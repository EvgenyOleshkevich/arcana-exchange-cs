namespace arcana_exchange_cs.Entities;

public class Card
{
    public long CardId { get; set; }

    public string NameRu { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public string ExternalImageCode { get; set; } = string.Empty;

    public int CountWanted { get; set; }

    public int CountOwned { get; set; }

    public int CountOffered { get; set; }
}