using System.Text.Json;
using Steamworks;
using Steamworks.Data;
using Steamworks.Ugc;

namespace SteamWorkshopCli;

public static class PublishCommand
{
    public static async Task<int> RunAsync(Manifest manifest, bool allowCreate, bool dryRun)
    {
        manifest.Validate(allowCreate);

        var defaultLang = manifest.Languages.First(l => l.Lang == manifest.DefaultLanguage);
        var otherLangs = manifest.Languages.Where(l => l.Lang != manifest.DefaultLanguage).ToList();

        if (dryRun)
        {
            Console.WriteLine($"[dry-run] app {manifest.AppId}, item {manifest.PublishedFileId}");
            Console.WriteLine($"[dry-run] content: {manifest.ContentFolder}");
            Console.WriteLine($"[dry-run] visibility: {manifest.Visibility}");
            Console.WriteLine($"[dry-run] default language: {defaultLang.Lang} (content + metadata pass)");
            foreach (var l in otherLangs)
                Console.WriteLine($"[dry-run] language: {l.Lang} (metadata pass)");
            return 0;
        }

        using var _ = SteamSession.Start(manifest.AppId);

        // First pass: upload content and set the default-language metadata.
        var editor = manifest.PublishedFileId == 0
            ? Editor.NewCommunityFile
            : new Editor(new PublishedFileId { Value = manifest.PublishedFileId });

        editor = editor
            .ForAppId(manifest.AppId)
            .WithContent(manifest.ContentFolder)
            .InLanguage(defaultLang.Lang);

        // Only set metadata fields the manifest actually provides. Submitting an empty value
        // would overwrite the existing (localized) Workshop description/change note, so an
        // update that only ships change notes must leave description and title untouched.
        if (defaultLang.DescriptionFile is not null) editor = editor.WithDescription(ReadText(defaultLang.DescriptionFile));
        if (defaultLang.ChangelogFile is not null) editor = editor.WithChangeLog(ReadText(defaultLang.ChangelogFile));
        if (defaultLang.Title is not null) editor = editor.WithTitle(defaultLang.Title);
        if (manifest.PreviewFile is not null) editor = editor.WithPreviewFile(manifest.PreviewFile);
        editor = ApplyVisibility(editor, manifest.Visibility);
        if (manifest.Tags is not null)
            foreach (var tag in manifest.Tags) editor = editor.WithTag(tag);

        var result = await editor.SubmitAsync(new ConsoleProgress());
        if (!result.Success)
        {
            Console.Error.WriteLine($"publish failed ({manifest.DefaultLanguage}): {result.Result}");
            return 1;
        }

        var fileId = result.FileId.Value;
        var perLanguage = new List<(string Lang, bool Ok)> { (defaultLang.Lang, true) };

        // Subsequent passes: set localized metadata only, no content re-upload.
        foreach (var lang in otherLangs)
        {
            var langEditor = new Editor(new PublishedFileId { Value = fileId })
                .ForAppId(manifest.AppId)
                .InLanguage(lang.Lang);

            if (lang.DescriptionFile is not null) langEditor = langEditor.WithDescription(ReadText(lang.DescriptionFile));
            if (lang.ChangelogFile is not null) langEditor = langEditor.WithChangeLog(ReadText(lang.ChangelogFile));
            if (lang.Title is not null) langEditor = langEditor.WithTitle(lang.Title);

            var langResult = await langEditor.SubmitAsync();
            perLanguage.Add((lang.Lang, langResult.Success));
            if (!langResult.Success)
                Console.Error.WriteLine($"language '{lang.Lang}' failed: {langResult.Result}");
        }

        var output = new
        {
            success = perLanguage.All(p => p.Ok),
            fileId = fileId.ToString(),
            languages = perLanguage.Select(p => new { lang = p.Lang, success = p.Ok }),
        };
        Console.WriteLine(JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true }));

        return perLanguage.All(p => p.Ok) ? 0 : 2;
    }

    private static string ReadText(string? path) =>
        path is null ? "" : File.ReadAllText(path);

    private static Editor ApplyVisibility(Editor editor, string visibility)
    {
        switch (visibility.ToLowerInvariant())
        {
            case "public": return editor.WithPublicVisibility();
            case "friends": return editor.WithFriendsOnlyVisibility();
            case "private": return editor.WithPrivateVisibility();
            default:
                Console.Error.WriteLine($"warning: unsupported visibility '{visibility}', falling back to private.");
                return editor.WithPrivateVisibility();
        }
    }
}

// Renders SubmitAsync progress (0..1) on stderr.
public sealed class ConsoleProgress : IProgress<float>
{
    private int _last = -1;

    public void Report(float value)
    {
        var pct = (int)(value * 100);
        if (pct == _last) return;
        _last = pct;
        Console.Error.Write($"\rupload: {pct,3}%");
        if (pct >= 100) Console.Error.WriteLine();
    }
}
