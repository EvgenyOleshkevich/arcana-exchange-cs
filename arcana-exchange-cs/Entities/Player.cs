using arcana_exchange_cs.Utils.Enums;

namespace arcana_exchange_cs.Entities
{
    public class Player
    {
        public long PlayerId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string AvatarPath { get; set; } = string.Empty;

        public string? VerificationCode { get; set; } = string.Empty;

        public Server Server { get; set; } = Server.EUROPE;

        public int CountCards { get; set; }

        public DateTime? ProfileUpdatedAt { get; set; }

        public DateTime? CardsUpdatedAt { get; set; }
    }
}
