using SixSense.Components;
using HarmonyLib;

namespace SixSense.Patches
{
    [HarmonyPatch(typeof(PrismEffects), nameof(PrismEffects.OnEnable))]
    internal class SixSensePrismEffectsPatch
    {
        [HarmonyPostfix]
        private static void Postfix(PrismEffects __instance)
        {
            if (__instance.gameObject.name == "FPS Camera")
            {
                SixSenseClass.prismEffects = __instance;
                __instance.debugDofPass = false;
                __instance.dofForceEnableMedian = false;
                __instance.dofBokehFactor = 157f;
                __instance.dofFocusDistance = 2f;
                __instance.dofNearFocusDistance = 100f;
                __instance.dofRadius = 0f;
            }
        }
    }
}