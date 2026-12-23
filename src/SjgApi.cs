using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Sjg.Api
{
    /// <summary>
    /// The Soviet Jump Game mod API.
    ///
    /// This is the single plugin that patches the game's core. Every other mod
    /// depends on it (via <c>[BepInDependency(SjgApi.PluginGuid)]</c>) and talks to
    /// the game through the abstractions here instead of patching the game itself.
    /// That keeps mods from fighting over the same Harmony patches.
    ///
    /// Public surface:
    ///   SjgApi.Plugin    - the BepInEx plugin instance (logging, coroutines, config)
    ///   SjgApi.Log       - shared log source
    ///   SjgApi.Game      - typed accessors for the live game state
    ///   SjgApi.Events    - subscribe to game lifecycle events
    ///   SjgApi.Content   - register characters, maps, abilities and game modes
    ///   SjgApi.Assets    - load AssetBundles
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class SjgApiPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "games.gfi.sjg.api";
        public const string PluginName = "Soviet Jump Game API";
        public const string PluginVersion = "1.1.0";

        /// <summary>API contract version. Mods can require a minimum.</summary>
        public const int ApiVersion = 1;

        internal static SjgApiPlugin Instance;
        internal static ManualLogSource SharedLog;

        private Harmony _harmony;

        private void Awake()
        {
            Instance = this;
            SharedLog = Logger;

            SjgApi.Plugin = this;
            SjgApi.Log = Logger;
            SjgApi.Game = new GameApi();
            SjgApi.Events = new EventBus();
            SjgApi.Content = new ContentRegistry();
            SjgApi.Assets = new AssetApi();

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll(typeof(SjgApiPatches));

            Logger.LogInfo($"{PluginName} {PluginVersion} (api v{ApiVersion}) loaded.");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }

        /// <summary>Run a coroutine on the API's persistent plugin object.</summary>
        public static Coroutine Run(System.Collections.IEnumerator routine)
        {
            return Instance == null ? null : Instance.StartCoroutine(routine);
        }
    }

    /// <summary>Static entry point to the API. Populated by <see cref="SjgApiPlugin"/>.</summary>
    public static class SjgApi
    {
        public const string PluginGuid = SjgApiPlugin.PluginGuid;
        public const int ApiVersion = SjgApiPlugin.ApiVersion;

        public static SjgApiPlugin Plugin { get; internal set; }
        public static ManualLogSource Log { get; internal set; }
        public static GameApi Game { get; internal set; }
        public static EventBus Events { get; internal set; }
        public static ContentRegistry Content { get; internal set; }
        public static AssetApi Assets { get; internal set; }

        /// <summary>True once the API has finished loading.</summary>
        public static bool Ready => Plugin != null && Game != null;

        public static void Info(string message) => Log?.LogInfo(message);
        public static void Warn(string message) => Log?.LogWarning(message);
        public static void Error(string message) => Log?.LogError(message);
    }

    /// <summary>
    /// Base class for mods built on the API. Derive from this instead of
    /// <see cref="BaseUnityPlugin"/> so the API can drive your lifecycle.
    /// </summary>
    [BepInDependency(SjgApiPlugin.PluginGuid)]
    public abstract class SjgMod : BaseUnityPlugin
    {
        /// <summary>Called once, after the API is ready and the game is at the menu.</summary>
        protected virtual void OnApiReady() { }

        /// <summary>Called when the local player spawns into a match.</summary>
        protected virtual void OnLocalPlayerSpawned() { }

        /// <summary>Called when a round begins.</summary>
        protected virtual void OnRoundStart() { }

        /// <summary>Called when a round ends.</summary>
        protected virtual void OnRoundEnd() { }

        /// <summary>Called when the closing wall spawns.</summary>
        protected virtual void OnWallSpawn() { }

        private void Awake()
        {
            SjgApi.Events.Subscribe<ApiReadyEvent>(_ => OnApiReady());
            SjgApi.Events.Subscribe<LocalPlayerSpawnedEvent>(_ => OnLocalPlayerSpawned());
            SjgApi.Events.Subscribe<RoundStartEvent>(_ => OnRoundStart());
            SjgApi.Events.Subscribe<RoundEndEvent>(_ => OnRoundEnd());
            SjgApi.Events.Subscribe<WallSpawnEvent>(_ => OnWallSpawn());
            OnLoad();
        }

        /// <summary>Override for one-time setup (config binding, etc.).</summary>
        protected virtual void OnLoad() { }
    }
}
