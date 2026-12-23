using System.Collections;
using HarmonyLib;
using UnityEngine;

namespace Sjg.Api
{
    /// <summary>
    /// The API's own Harmony patches. These only observe the game and raise events;
    /// they do not change behaviour. Mods should not patch these methods themselves.
    /// </summary>
    internal static class SjgApiPatches
    {
        private static bool _apiReady;
        private static bool _wasRoundInProgress;
        private static bool _wallEventFired;

        // The menu is reachable once PlayFabManager exists. Fire ApiReady once.
        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayFabManager), "Update")]
        private static void PlayFabManager_Update()
        {
            if (_apiReady)
                return;
            if (Object.FindObjectOfType<PlayFabManager>() == null)
                return;
            _apiReady = true;
            SjgApi.Events.Publish(new ApiReadyEvent());
            SjgApi.Events.Publish(new MenuLoadedEvent());
        }

        // Round start/end transitions.
        [HarmonyPostfix]
        [HarmonyPatch(typeof(RoundManager), "Update")]
        private static void RoundManager_Update(RoundManager __instance)
        {
            if (__instance == null || __instance.state == null)
                return;

            bool inProgress = __instance.state.RoundInProgress;
            if (inProgress && !_wasRoundInProgress)
            {
                _wallEventFired = false;
                SjgApi.Events.Publish(new RoundStartEvent());
            }
            else if (!inProgress && _wasRoundInProgress)
            {
                SjgApi.Events.Publish(new RoundEndEvent());
            }
            _wasRoundInProgress = inProgress;
        }

        // The wall spawns via BoltNetwork.Instantiate; catch it on attach.
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Wall), "Attached")]
        private static void Wall_Attached(Wall __instance)
        {
            if (_wallEventFired)
                return;
            _wallEventFired = true;
            SjgApi.Events.Publish(new WallSpawnEvent { Wall = __instance });
        }

        // Local player spawn.
        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerMachine), "Attached")]
        private static void PlayerMachine_Attached(PlayerMachine __instance)
        {
            if (__instance != null && __instance.IsController)
                SjgApi.Events.Publish(new LocalPlayerSpawnedEvent { Player = __instance });
        }
    }
}
