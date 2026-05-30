namespace arcana_exchange_cs.DTOs;

public class PlayerInfoResponse
{

    public PlayerInfoDto PlayerInfo { get; set; } = null!;
    public string Region { get; set; } = string.Empty;

    public class PlayerInfoDto
    {
        public string Nickname { get; set; } = string.Empty;
        public string? Signature { get; set; } = string.Empty;
        public ProfilePicture ProfilePicture { get; set; } = null!;
    }

    public class ProfilePicture
    {
        public long? Id { get; set; }
        public long? AvatarId { get; set; }
        public long ResolvedId => Id ?? AvatarId ?? 0L;
    }
}