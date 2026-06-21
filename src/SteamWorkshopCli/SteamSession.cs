using Steamworks;

namespace SteamWorkshopCli;

// Attaches to the already running Steam client as the given app. Disposing shuts the API down.
public sealed class SteamSession : IDisposable
{
    private SteamSession() { }

    public static SteamSession Start(uint appId)
    {
        // Lets the Steam API resolve which app this process acts as when not launched from Steam.
        File.WriteAllText("steam_appid.txt", appId.ToString());

        try
        {
            SteamClient.Init(appId, asyncCallbacks: true);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Could not initialize Steam. Make sure the Steam client is running and logged in, " +
                "and that the logged in account owns the app.", ex);
        }

        return new SteamSession();
    }

    public void Dispose() => SteamClient.Shutdown();
}
