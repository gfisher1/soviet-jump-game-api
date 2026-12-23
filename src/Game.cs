using System.Collections.Generic;
using System.Linq;
using Bolt;
using PlayFab.Internal;
using UnityEngine;

namespace Sjg.Api
{
    /// <summary>
    /// Typed, read-mostly accessors over the live game. Mods use these instead of
    /// reaching into the game's classes directly, so a future game change only
    /// needs the API updated in one place.
    /// </summary>
    public class GameApi
    {
        // ---- Round -----------------------------------------------------------

        public RoundManager Round => RoundManager.CurrentRound;

        public bool InGym => RoundManager.InGym;

        public bool InHub
        {
            get { var r = Round; return r != null && r.state != null && r.state.InHub; }
        }

        public bool RoundInProgress
        {
            get { var r = Round; return r != null && r.state != null && r.state.RoundInProgress; }
        }

        public int ActivePlayers
        {
            get { var r = Round; return r == null || r.state == null ? 0 : r.state.ActivePlayers; }
        }

        public float TimeSinceRoundStart => Round == null ? 0f : Round.TimeSinceRoundStart();

        /// <summary>The game's configured maximum match length, in seconds.</summary>
        public float MaximumMatchLength
        {
            get
            {
                var mgr = SingletonMonoBehaviour<PlayFabManager>.Instance;
                return mgr == null || mgr.TitleData == null ? 900f : mgr.TitleData.MaximumMatchLength;
            }
        }

        // ---- Wall -----------------------------------------------------------

        public Wall Wall => Wall.CurrentWall;

        public bool WallSpawned => Wall.CurrentWall != null && Wall.CurrentWall.entity.IsAttached;

        public int WallUnitsGrown => Wall.CurrentWall == null ? 0 : Wall.CurrentWall.UnitsGrown;

        /// <summary>How many units the wall starts already grown (the head start).</summary>
        public int WallUnitsGrownOffset
        {
            get => Wall.UnitsGrownOffset;
            set => Wall.UnitsGrownOffset = value;
        }

        public bool IsInsideWall(Vector3 pos) => Wall.IsInsideWall(pos);

        // ---- Players --------------------------------------------------------

        public PlayerMachine LocalPlayer => PlayerMachine.ControllerPlayer;

        public IEnumerable<PlayerMachine> AllMachines => PlayerObjectRegistry.PlayerMachines;

        public IEnumerable<PlayerMachine> Humans => PlayerObjectRegistry.PlayerMachines.Where(m => m != null && !m.IsBot);

        public IEnumerable<PlayerMachine> Bots => PlayerObjectRegistry.PlayerMachines.Where(m => m != null && m.IsBot);

        public int HumanCount => PlayerObjectRegistry.PlayerMachines.Count(m => m != null && !m.IsBot);

        public int BotCount => PlayerObjectRegistry.PlayerMachines.Count(m => m != null && m.IsBot);

        // ---- Characters / skins ---------------------------------------------

        /// <summary>Every character skin the game ships with (the full pool).</summary>
        public IReadOnlyList<PlayerSkinAsset> AllSkins
        {
            get
            {
                var mgr = DefaultSkinManager.Instance;
                if (mgr == null || mgr.FullSkinPool == null)
                    return new List<PlayerSkinAsset>();
                return mgr.FullSkinPool.Skins;
            }
        }

        /// <summary>Skins that are free / public by default.</summary>
        public IReadOnlyList<PlayerSkinAsset> PublicSkins
        {
            get
            {
                var mgr = DefaultSkinManager.Instance;
                if (mgr == null || mgr.PublicSkinPool == null)
                    return new List<PlayerSkinAsset>();
                return mgr.PublicSkinPool.Skins;
            }
        }

        /// <summary>The skin id the local player currently has equipped (may be empty).</summary>
        public string EquippedSkinId
        {
            get
            {
                var mgr = SingletonMonoBehaviour<PlayFabManager>.Instance;
                if (mgr == null || mgr.CurrentPlayer == null)
                    return null;
                return mgr.CurrentPlayer.GetSetting("CurrentSkin");
            }
            set
            {
                var mgr = SingletonMonoBehaviour<PlayFabManager>.Instance;
                if (mgr != null && mgr.CurrentPlayer != null)
                    mgr.CurrentPlayer.SetSetting("CurrentSkin", value);
            }
        }

        // ---- Maps -----------------------------------------------------------

        public IReadOnlyList<string> MapNames
        {
            get
            {
                var mgr = SingletonMonoBehaviour<PlayFabManager>.Instance;
                if (mgr == null || mgr.TitleData == null || mgr.TitleData.MapNames == null)
                    return new List<string>();
                return mgr.TitleData.MapNames;
            }
        }

        public string ActiveScene => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        // ---- Menu -----------------------------------------------------------

        public bool MenuActive
        {
            get => OptionsMenu.Active;
            set => OptionsMenu.Active = value;
        }

        // ---- Networking -----------------------------------------------------

        public bool IsServer => BoltNetwork.IsServer;
        public bool IsClient => BoltNetwork.IsClient;
        public bool IsRunning => BoltNetwork.IsRunning;

        public int ConnectionCount
        {
            get
            {
                int n = 0;
                foreach (BoltConnection _ in BoltNetwork.Connections) n++;
                return n;
            }
        }
    }
}
