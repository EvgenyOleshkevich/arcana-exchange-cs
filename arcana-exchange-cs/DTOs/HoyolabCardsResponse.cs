using System.Text.Json.Serialization;

namespace arcana_exchange_cs.DTOs;

public class HoyolabCardsResponse
{
    [JsonPropertyName("data")]
    public DataJson? Data { get; set; }

    public class DataJson
    {
        [JsonPropertyName("tarot_card_state")]
        public TarotCardState? TarotCardState { get; set; }
    }

    public class TarotCardState
    {
        [JsonPropertyName("list")]
        public List<TarotCard>? List { get; set; }
    }

    public class TarotCard
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("icon")]
        public string Icon { get; set; } = string.Empty;
        [JsonPropertyName("is_unlock")]
        public bool Unlocked { get; set; }
        [JsonPropertyName("unlock_num")]
        public int UnlockNum { get; set; }
    }
}