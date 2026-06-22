# Linux native (libsteam_api.so)

The Posix build of Facepunch.Steamworks does not bundle the Steam native library, and Valve
redistributables are not committed here. To build a working `linux-x64` bundle, drop the file:

```
native/linux-x64/libsteam_api.so
```

Source (use this one):
- The vendored submodule already ships a matching redistributable at
  `external/Facepunch.Steamworks/UnityPlugin/redistributable_bin/linux64/libsteam_api.so`.
  Copy that file here. Because it pairs with the same Facepunch.Steamworks build the CLI links
  against, its flat API entry points line up with the wrapper.

Do NOT copy the `.so` from a running Steam install (for example
`~/.steam/.../steamrt64/libsteam_api.so`). That runtime library is a different version and may
not export the entry points the wrapper expects, which fails at runtime with
`EntryPointNotFoundException: Unable to find an entry point named 'SteamAPI_SteamApps_v0XX'`.

It is then copied next to the executable by the build for `linux-x64` publishes.
