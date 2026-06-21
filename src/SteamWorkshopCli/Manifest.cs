using System.Text.Json;

namespace SteamWorkshopCli;

public sealed class Manifest
{
    public uint AppId { get; set; }
    public ulong PublishedFileId { get; set; }
    public string ContentFolder { get; set; } = "";
    public string? PreviewFile { get; set; }
    public string Visibility { get; set; } = "private";
    public string[]? Tags { get; set; }
    public string DefaultLanguage { get; set; } = "english";
    public List<LanguageEntry> Languages { get; set; } = new();

    public static Manifest Load(string path)
    {
        var json = File.ReadAllText(path);
        var manifest = JsonSerializer.Deserialize<Manifest>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? throw new InvalidDataException("Manifest is empty or invalid.");

        var baseDir = Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".";
        manifest.ResolvePaths(baseDir);
        return manifest;
    }

    public void Validate(bool allowCreate)
    {
        if (AppId == 0)
            throw new InvalidDataException("appId is required and must be non-zero.");

        // Guard against accidentally publishing a brand new item (which would create a Workshop duplicate).
        if (PublishedFileId == 0 && !allowCreate)
            throw new InvalidDataException("publishedFileId is 0. Pass --create to publish a new item on purpose.");

        if (!Directory.Exists(ContentFolder))
            throw new DirectoryNotFoundException($"contentFolder not found: {ContentFolder}");

        if (Languages.Count == 0)
            throw new InvalidDataException("at least one language entry is required.");

        if (Languages.All(l => l.Lang != DefaultLanguage))
            throw new InvalidDataException($"defaultLanguage '{DefaultLanguage}' must be present in languages.");
    }

    // Description and changelog files are written relative to the manifest; resolve them once at load.
    private void ResolvePaths(string baseDir)
    {
        ContentFolder = Resolve(baseDir, ContentFolder);
        if (PreviewFile is not null) PreviewFile = Resolve(baseDir, PreviewFile);

        foreach (var lang in Languages)
        {
            if (lang.DescriptionFile is not null) lang.DescriptionFile = Resolve(baseDir, lang.DescriptionFile);
            if (lang.ChangelogFile is not null) lang.ChangelogFile = Resolve(baseDir, lang.ChangelogFile);
        }
    }

    private static string Resolve(string baseDir, string p) =>
        Path.IsPathRooted(p) ? p : Path.GetFullPath(Path.Combine(baseDir, p));
}

public sealed class LanguageEntry
{
    public string Lang { get; set; } = "";
    public string? Title { get; set; }
    public string? DescriptionFile { get; set; }
    public string? ChangelogFile { get; set; }
}
