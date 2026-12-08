using SixSense.Components;
using SixSense.Helpers;
using SixSense.Models;
using EFT;
using HarmonyLib;
using Il2CppInterop.Runtime;
using System;

namespace SixSense.Patches
{
    [HarmonyPatch(typeof(Player), nameof(Player.OnBeenKilledByAggressor))]
    internal class AmandsKillPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance, IPlayer aggressor)
        {
            try
            {
                if (Settings.EnableBodies == null || !Settings.EnableBodies.Value)
                    return;

                if (__instance == null || __instance.Pointer == IntPtr.Zero)
                    return;

                if (aggressor == null || aggressor.Pointer == IntPtr.Zero)
                    return;


                Player aggressorPlayer = null;
                try
                {
                    aggressorPlayer = aggressor.TryCast<Player>();
                }
                catch
                {
                    aggressorPlayer = null;
                }

                if (aggressorPlayer == null)
                    return;

                SixSenseClass.DeadPlayers.Add(new SenseDeadPlayer(__instance, aggressorPlayer));
            }
            catch (Exception ex)
            {
                SixSensePlugin.LogSource.LogError($"[SixSense] Kill patch error: {ex}");
            }
        }
    }
}