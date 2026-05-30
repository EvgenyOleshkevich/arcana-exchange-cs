using System.Text.Json;

namespace arcana_exchange_cs.Services;

public class AvatarIconService
{
    private readonly Dictionary<string, string> icons;
    private readonly Dictionary<string, string> characterIcons;
    private static readonly string DEFAULT_PATH = "UI_AvatarIcon_Default_Circle";

    public AvatarIconService()
    {

        var path = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            "icons.json");
        var json = File.ReadAllText(path);

        icons = JsonSerializer.Deserialize<
            Dictionary<string, string>>(json)
            ?? [];

        path = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            "characters.json");
        json = File.ReadAllText(path);

        characterIcons = JsonSerializer.Deserialize<
            Dictionary<string, string>>(json)
            ?? [];
    }

    public string GetIconPath(long avatarId)
    {
        var id = avatarId.ToString();
        return icons.GetValueOrDefault(
                id,
                characterIcons.GetValueOrDefault(
                        id,
                        DEFAULT_PATH
                ));
    }
}