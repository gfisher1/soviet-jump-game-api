# SJG API

The shared **mod API** for *Soviet Jump Game*. Every other SJG mod depends on this
package, and it is the only thing that patches the game's core.

## What it gives you

- **`SjgMod`** — a base class for your mod with lifecycle hooks
  (`OnApiReady`, `OnLocalPlayerSpawned`, `OnRoundStart`, `OnRoundEnd`, `OnWallSpawn`).
- **`SjgApi.Game`** — typed accessors for the live game (round state, the wall,
  players, characters/skins, maps, menu, networking).
- **`SjgApi.Events`** — subscribe to game events, or publish your own so mods can talk.
- **`SjgApi.Content`** — register characters, maps, abilities and game modes.
- **`SjgApi.Assets`** — load AssetBundles (characters, maps, art).
- **`ReflectionHelper`** — helpers for the game's private members.

## Writing a mod

```csharp
using BepInEx;
using Sjg.Api;

[BepInPlugin("you.example.mymod", "My Mod", "1.0.0")]
public class MyMod : SjgMod
{
    protected override void OnApiReady()
    {
        SjgApi.Info("My Mod is ready. " + SjgApi.Game.MapNames.Count + " maps.");
    }

    protected override void OnWallSpawn()
    {
        SjgApi.Info("The wall just spawned.");
    }
}
```

Reference `SjgApi.dll` (and `BepInEx.dll`, `0Harmony.dll`) when you build.

## Why an API

Without it, every mod patches the same game methods and they collide. With it, the
API owns the patches, and mods read state and register content through stable
abstractions — so a future game change only needs the API updated once.

## License

MIT.
