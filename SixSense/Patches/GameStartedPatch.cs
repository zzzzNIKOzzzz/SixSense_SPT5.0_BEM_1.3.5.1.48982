using SixSense.Components;
using EFT;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SixSense.Patches
{
    [HarmonyPatch(typeof(GameWorld), nameof(GameWorld.OnGameStarted))]
    internal class GameStartedPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameWorld __instance)
        {
            SixSensePlugin.LogSource.LogDebug("[SixSense] GameStarted");

            var mainPlayer = __instance.MainPlayer;
            if (mainPlayer != null && mainPlayer.Transform != null)
            {
                SixSenseClass.Player = mainPlayer;
                SixSenseClass.scene = SceneManager.GetActiveScene().name;
                SixSenseClass.Clear();
            }
            else
            {
                SixSensePlugin.LogSource.LogWarning("[SixSense] MainPlayer is null or Transform is missing on OnGameStarted");
            }

            var senseClass = __instance.gameObject.AddComponent<SixSenseClass>();
            var senseAudioSource = __instance.gameObject.AddComponent<AudioSource>();
            senseClass.Initialize(senseAudioSource);
        }
    }
}