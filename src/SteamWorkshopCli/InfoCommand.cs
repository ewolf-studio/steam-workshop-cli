using System.Text.Json;
using Steamworks;
using Steamworks.Data;
using Steamworks.Ugc;

namespace SteamWorkshopCli;

public static class InfoCommand
{
    public static async Task<int> RunAsync(uint appId, ulong fileId)
    {
        using var _ = SteamSession.Start(appId);

        var item = await Item.GetAsync(new PublishedFileId { Value = fileId });
        if (item is null)
        {
            Console.Error.WriteLine($"item {fileId} not found.");
            return 1;
        }

        var i = item.Value;
        var info = new
        {
            id = i.Id.Value.ToString(),
            title = i.Title,
            visibility = i.IsPublic ? "public" : i.IsFriendsOnly ? "friends" : "private",
            banned = i.IsBanned,
            owner = i.Owner.Id.Value.ToString(),
            tags = i.Tags,
            created = i.Created,
            updated = i.Updated,
            score = i.Score,
            subscriptions = i.NumSubscriptions,
            favorites = i.NumFavorites,
            previewImageUrl = i.PreviewImageUrl,
        };

        Console.WriteLine(JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true }));
        return 0;
    }
}
