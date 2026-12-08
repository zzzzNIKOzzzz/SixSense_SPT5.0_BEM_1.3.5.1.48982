using SixSense.Components;
using EFT.Interactive;
using HarmonyLib;
using UnityEngine;

namespace SixSense.Patches
{
    [HarmonyPatch(typeof(ExfiltrationPoint), nameof(ExfiltrationPoint.Awake))]
    internal class SixSenseExfiltrationPatch
    {
        [HarmonyPostfix]
        private static void Postfix(ExfiltrationPoint __instance)
        {
            var go = new GameObject("SenseExfil");
            var exfil = go.AddComponent<SixSenseExfil>();
            exfil.SetSense(__instance);
            exfil.Construct();
            exfil.ShowSense();
            SixSenseClass.SenseExfils.Add(exfil);
        }
    }
}