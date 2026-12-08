using SixSense.Components;
using SixSense.Helpers;
using SixSense.Patches;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using System;
using System.IO;
using System.Reflection;

namespace SixSense
{
    [BepInPlugin("zzzNIKOzzz.SixSense", "SixSense", "2.0.0")]
    public class SixSensePlugin : BasePlugin
    {
        internal static ManualLogSource LogSource;
        public static string PluginFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        public override void Load()
        {
            LogSource = base.Log;

            LogSource.LogInfo("zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz");
            LogSource.LogInfo("______________________[SixSense] ЗАГРУЖАЕТСЯ_______________________");

            Settings.Init(Config, typeof(SixSensePlugin).Assembly.GetName().Version.ToString());
            ItemsDatabase.Init();

            ClassInjector.RegisterTypeInIl2Cpp<SixSenseClass>();
            ClassInjector.RegisterTypeInIl2Cpp<SixSenseConstructor>();
            ClassInjector.RegisterTypeInIl2Cpp<SixSenseItem>();
            ClassInjector.RegisterTypeInIl2Cpp<SixSenseContainer>();
            ClassInjector.RegisterTypeInIl2Cpp<SixSenseDeadPlayer>();
            ClassInjector.RegisterTypeInIl2Cpp<SixSenseExfil>();
            ClassInjector.RegisterTypeInIl2Cpp<SixSenseWorld>();

            var harmony = new Harmony("zzzNIKOzzz.SixSense");
            TryPatch(harmony, typeof(GameStartedPatch));
            TryPatch(harmony, typeof(AmandsKillPatch));
            TryPatch(harmony, typeof(SixSenseExfiltrationPatch));
            TryPatch(harmony, typeof(SixSensePrismEffectsPatch));

            SixSenseHelper.Init();

            LogSource.LogInfo("[SixSense] ЗАГРУЖЕН");
            LogSource.LogInfo("zzzNIKOzzz: Поиск пикселей официально закрыт! Теперь лут подписали!");
            LogSource.LogInfo("zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz");
        }

        private static void TryPatch(Harmony harmony, Type patchType)
        {
            try
            {
                harmony.CreateClassProcessor(patchType).Patch();
                LogSource.LogInfo($"[SixSense] пропатчен {patchType.Name}");
            }
            catch (Exception ex)
            {
                LogSource.LogError($"[SixSense] ошибка патча {patchType.Name}: {ex}");
            }
        }
    }
}