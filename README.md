# steam-workshop-cli

A small, generic command line tool to publish and update **Steam Workshop** items, with
**per-language descriptions and change notes**. Driven by a JSON manifest, it produces
machine-readable JSON output so it can be wrapped by a build pipeline or a dashboard.

It is game agnostic: you pass the App ID and the published file ID, it does the rest. It was
extracted from a RimWorld mod release pipeline but contains nothing specific to any game.

## Why

`steamcmd +workshop_build_item` only sets a single change note in a single language. The
Steam Workshop itself supports a localized description **and a localized change note per
language**. This tool exposes that through the Steamworks API (Facepunch.Steamworks), so a
release can ship its changelog translated into every language in one run.

## Requirements

- The **Steam client must be running and logged in** with an account that **owns the target app**.
  Publishing attaches to that live session (there is no headless web API for uploading Workshop content).
- **Windows x64 and Linux x64** are supported. The wrapper (Facepunch.Steamworks) is vendored as a
  git submodule and built per platform.
- .NET 8 SDK or newer to build.

This repo uses a submodule, so clone it with:

```
git clone --recursive <repo-url>
# or, after a plain clone:
git submodule update --init --recursive
```

## Build

Windows (x64):

```
dotnet build src/SteamWorkshopCli/SteamWorkshopCli.csproj -c Release
```

The Windows native (`steam_api64.dll`) is bundled by the submodule and copied next to the executable.

Linux (x64), self contained:

```
dotnet publish src/SteamWorkshopCli/SteamWorkshopCli.csproj -c Release -r linux-x64 --self-contained
```

Drop `libsteam_api.so` into `native/linux-x64/` first (see
[`native/linux-x64/README.md`](native/linux-x64/README.md)); it is copied next to the executable.

## Usage

```
steam-workshop-cli publish --manifest <path> [--dry-run] [--create]
steam-workshop-cli info --app <appId> --item <fileId>
```

- `publish` uploads the content folder once, then sets the localized title, description and
  change note for each language listed in the manifest.
- `info` prints the current state of an item (title, visibility, tags, counts) as JSON.
- `--dry-run` validates the manifest and prints the plan without touching Steam.
- `--create` allows publishing a **new** item when `publishedFileId` is `0`. Without it, a `0`
  is refused, so you cannot accidentally create a duplicate while meaning to update.

## Manifest

```json
{
  "appId": 294100,
  "publishedFileId": 3733416045,
  "contentFolder": "C:/path/to/built/mod",
  "previewFile": "C:/path/to/preview.png",
  "visibility": "private",
  "tags": ["1.6"],
  "defaultLanguage": "english",
  "languages": [
    { "lang": "english", "title": "My Item", "descriptionFile": "text/english/description.txt", "changelogFile": "text/english/changelog.txt" },
    { "lang": "french", "descriptionFile": "text/french/description.txt", "changelogFile": "text/french/changelog.txt" }
  ]
}
```

- Paths (`contentFolder`, `previewFile`, `descriptionFile`, `changelogFile`) may be absolute
  or relative to the manifest file.
- `visibility`: `public`, `friends` or `private`.
- `lang` values are **Steam API language codes** (`english`, `french`, `german`, `schinese`,
  `tchinese`, `koreana`, `brazilian`, ...). See
  https://partner.steamgames.com/doc/store/localization/languages (the "API language code" column).
- Description and change note files are plain text and may contain Steam **BBCode**
  (`[h1] [h2] [b] [i] [list] [*] [url]` ...).

A self contained example is in [`examples/`](examples/). Try it with:

```
steam-workshop-cli publish --manifest examples/manifest.example.json --dry-run
```

## Output

`publish` prints a JSON summary:

```json
{
  "success": true,
  "fileId": "3733416045",
  "languages": [
    { "lang": "english", "success": true },
    { "lang": "french", "success": true }
  ]
}
```

`fileId` is a string to stay safe for JSON consumers that do not handle 64-bit integers.

## License

MIT. See [LICENSE](LICENSE).
