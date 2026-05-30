namespace arcana_exchange_cs.Entities;

public class PlayerCard
{
    public long PlayerId { get; set; }

    public long CardId { get; set; }

    public int Quantity { get; set; }

    public Player Player { get; set; } = null!;

    public Card Card { get; set; } = null!;
}