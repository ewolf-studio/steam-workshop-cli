using SteamWorkshopCli;

try
{
    if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
    {
        PrintUsage();
        return 0;
    }

    switch (args[0])
    {
        case "publish":
        {
            var manifestPath = GetOption(args, "--manifest");
            if (manifestPath is null)
            {
                Console.Error.WriteLine("publish requires --manifest <path>");
                return 2;
            }
            var manifest = Manifest.Load(manifestPath);
            return await PublishCommand.RunAsync(manifest, allowCreate: HasFlag(args, "--create"), dryRun: HasFlag(args, "--dry-run"));
        }

        case "info":
        {
            var app = GetOption(args, "--app");
            var item = GetOption(args, "--item");
            if (app is null || item is null)
            {
                Console.Error.WriteLine("info requires --app <appId> --item <fileId>");
                return 2;
            }
            return await InfoCommand.RunAsync(uint.Parse(app), ulong.Parse(item));
        }

        default:
            Console.Error.WriteLine($"unknown command: {args[0]}");
            PrintUsage();
            return 2;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine("error: " + ex.Message);
    for (var inner = ex.InnerException; inner is not null; inner = inner.InnerException)
        Console.Error.WriteLine("caused by: " + inner.GetType().Name + ": " + inner.Message);
    return 1;
}

static void PrintUsage()
{
    Console.WriteLine(
"""
steam-workshop-cli, publish and update Steam Workshop items with per-language descriptions and change notes.

Requirements: the Steam client must be running and logged in with an account that owns the target app.

Usage:
  steam-workshop-cli publish --manifest <path> [--dry-run] [--create]
  steam-workshop-cli info --app <appId> --item <fileId>

Commands:
  publish   Upload content and set localized title/description/change notes from a manifest.
  info      Print the current state of a Workshop item as JSON.

Flags:
  --dry-run   Validate the manifest and print the plan without touching Steam.
  --create    Allow creating a new item when publishedFileId is 0 (otherwise refused).

See README.md for the manifest format and Steam language codes.
""");
}

static string? GetOption(string[] a, string name)
{
    var i = Array.IndexOf(a, name);
    return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
}

static bool HasFlag(string[] a, string name) => Array.IndexOf(a, name) >= 0;
