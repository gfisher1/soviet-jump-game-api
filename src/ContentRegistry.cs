using System;
using System.Collections.Generic;

namespace Sjg.Api
{
    /// <summary>A character/skin definition a mod can register.</summary>
    public sealed class CharacterDef
    {
        public string Id;
        public string DisplayName;
        public PlayerSkinAsset Skin;
        public bool IsPublic = true;
    }

    /// <summary>A map definition a mod can register.</summary>
    public sealed class MapDef
    {
        public string Id;
        public string DisplayName;
        /// <summary>Unity scene name to load, or an AssetBundle scene path.</summary>
        public string SceneName;
    }

    /// <summary>An ability a mod can register (transforms the character).</summary>
    public sealed class AbilityDef
    {
        public string Id;
        public string DisplayName;
        public Action<PlayerMachine> OnActivate;
        public Action<PlayerMachine> OnDeactivate;
    }

    /// <summary>A game mode a mod can register (e.g. jump-only).</summary>
    public sealed class GameModeDef
    {
        public string Id;
        public string DisplayName;
        public Action OnStart;
        public Action OnStop;
    }

    /// <summary>
    /// Registries for the content the future mods add: characters, maps,
    /// abilities and game modes. Registration is idempotent by id.
    /// </summary>
    public class ContentRegistry
    {
        public readonly Dictionary<string, CharacterDef> Characters = new Dictionary<string, CharacterDef>();
        public readonly Dictionary<string, MapDef> Maps = new Dictionary<string, MapDef>();
        public readonly Dictionary<string, AbilityDef> Abilities = new Dictionary<string, AbilityDef>();
        public readonly Dictionary<string, GameModeDef> GameModes = new Dictionary<string, GameModeDef>();

        public void RegisterCharacter(CharacterDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return;
            Characters[def.Id] = def;
            SjgApi.Info($"Registered character '{def.Id}'.");
        }

        public void RegisterMap(MapDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return;
            Maps[def.Id] = def;
            SjgApi.Info($"Registered map '{def.Id}'.");
        }

        public void RegisterAbility(AbilityDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return;
            Abilities[def.Id] = def;
            SjgApi.Info($"Registered ability '{def.Id}'.");
        }

        public void RegisterGameMode(GameModeDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return;
            GameModes[def.Id] = def;
            SjgApi.Info($"Registered game mode '{def.Id}'.");
        }
    }
}
