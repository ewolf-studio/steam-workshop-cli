# Linux native (libsteam_api.so)

The Posix build of Facepunch.Steamworks does not bundle the Steam native library, and Valve
redistributables are not committed here. To build a working `linux-x64` bundle, drop the file:

```
native/linux-x64/libsteam_api.so
```

Sources:
- Steamworks SDK (`sdk/redistributable_bin/linux64/libsteam_api.so`).
- Or copy it from an existing Steam install, for example
  `~/.steam/steam/steamrt64/libsteam_api.so` (or the distribution's Steam runtime path).

It is then copied next to the executable by the build for `linux-x64` publishes.
