# Soviet Jump Game - Mod API

The shared **mod API** for *Soviet Jump Game* (Steam AppID `1072710`). Every other
SJG mod depends on this package, and it is the only thing that patches the game's
core.

Ships as a BepInEx 5 plugin (`SjgApi.dll`, GUID `games.gfi.sjg.api`).

## Public surface

| Member | Purpose |
| --- | --- |
| `SjgApi.Plugin` / `SjgApi.Log` | the plugin instance and shared log |
| `SjgApi.Game` | typed accessors for round, wall, players, characters, maps, menu, network |
| `SjgApi.Events` | subscribe to game events, or publish your own |
| `SjgApi.Content` | register characters, maps, abilities, game modes |
| `SjgApi.Assets` | load AssetBundles (characters, maps, art) |
| `ReflectionHelper` | helpers for the game's private members |
| `SjgMod` | base class for mods (lifecycle hooks) |

## Writing a mod

```csharp
using BepInEx;
using Sjg.Api;

[BepInPlugin("you.example.mymod", "My Mod", "1.0.0")]
public class MyMod : SjgMod
{
    protected override void OnApiReady() => SjgApi.Info("ready");
    protected override void OnWallSpawn() => SjgApi.Info("wall spawned");
}
```

## Build

```sh
./build.sh "/path/to/Soviet Jump Game"   # -> dist/SjgApi.dll
```

Requires Mono (`mcs`) and the game's `SovietJumpGame_Data/Managed` DLLs plus a
BepInEx 5 install.

## Why an API

Without it every mod patches the same game methods and they collide. With it the
API owns the patches, and mods read state and register content through stable
abstractions — so a future game change only needs the API updated once.

## Related repos

- [`soviet-jump-game-auth`](https://github.com/gfisher1/soviet-jump-game-auth) — auth bypass / offline play
- [`soviet-jump-game-server-connect`](https://github.com/gfisher1/soviet-jump-game-server-connect) — connect to a self-hosted server
- [`REDACTED`](https://REDACTED/gfisher/REDACTED) — companion project
- [`soviet-jump-game-modding`](https://github.com/gfisher1/soviet-jump-game-modding) — how to make mods

## License

MIT.
