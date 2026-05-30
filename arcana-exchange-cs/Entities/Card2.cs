using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace arcana_exchange_cs.Entities;

[Table("cards")]
public class Card2
{
    [Key]
    [Column("card_id")]
    public long CardId { get; set; }

    [Column("name_ru")]
    public string NameRu { get; set; } = string.Empty;

    [Column("name_en")]
    public string NameEn { get; set; } = string.Empty;

    [Column("image_url")]
    public string ImageUrl { get; set; } = string.Empty;

    [Column("external_image_code")]
    public string ExternalImageCode { get; set; } = string.Empty;

    [Column("count_wanted")]
    public int CountWanted { get; set; }

    [Column("count_owned")]
    public int CountOwned { get; set; }

    [Column("count_offered")]
    public int CountOffered { get; set; }
}