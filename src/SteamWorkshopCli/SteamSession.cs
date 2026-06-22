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

    public void Dispose()
    {
        // Intentionally does NOT call SteamClient.Shutdown(). In asyncCallbacks mode Facepunch's
        // shutdown races its own dispatch loop and the native pipe asserts
        // (!m_bOutstandingCallback), segfaulting the process *after* the work is done and turning
        // a success into exit 139. This CLI is short-lived, so process exit releases the Steam
        // pipe instead; Steam detects the gone process and drops the session cleanly.
    }
}
