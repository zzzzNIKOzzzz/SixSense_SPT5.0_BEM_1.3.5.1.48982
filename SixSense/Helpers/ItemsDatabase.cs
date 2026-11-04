using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SixSense.Enums;
using BepInEx;

namespace SixSense.Helpers
{
    public static class ItemsDatabase
    {
        private static readonly Dictionary<string, string> _parentMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly BepInEx.Logging.ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("SixSense.ItemsDatabase");

        // Соответствие ID корневых категорий из SPT -> SenseItemType
        private static readonly Dictionary<string, SenseItemType> CategoryMap = new Dictionary<string, SenseItemType>
        {
            { "5448e8d64bdc2dce718b4568", SenseItemType.Drinks },
            { "5448e8d04bdc2ddf718b4569", SenseItemType.Food },
            { "5448f3a14bdc2d27728b4569", SenseItemType.Pills },
            { "5448f3ac4bdc2dce718b4569", SenseItemType.InjuryTreatment },
            { "5a341c4086f77401f2541505", SenseItemType.Headgear },
            { "5a341c4686f77469e155819e", SenseItemType.Facecovers },
            { "5448e5724bdc2ddf718b4568", SenseItemType.Eyewear },
            { "5645bcb74bdc2ded0b8b4578", SenseItemType.Headsets },
            { "5448e5284bdc2dcb718b4567", SenseItemType.TacticalRigs },
            { "644120aa86ffbe10ee032b6f", SenseItemType.BodyArmor },
            { "57864bb7245977548b3b66c2", SenseItemType.Tools },
            { "57864c8c245977548867e7f1", SenseItemType.Tools },
            { "57864ada245977548638de91", SenseItemType.BuildingMaterials },
            { "57864a66245977548f04a81f", SenseItemType.Electronics },
            { "57864c322459775490116fbf", SenseItemType.HouseholdMaterials },
            { "57864a3d24597754843f8721", SenseItemType.Valuables },
            { "57864e4c24597754843f8723", SenseItemType.FlammableMaterials },
            { "57864ee62459775490116fc1", SenseItemType.EnergyElements },
            { "5b47574386f77428ca22b33b", SenseItemType.Rounds },
            { "5b47574386f77428ca22b33c", SenseItemType.AmmoPacks },
            { "5b5f701386f774093f2ecf0f", SenseItemType.BodyArmor },
            { "5b5f6f6c86f774093f2ecf0b", SenseItemType.Backpacks },
            { "5b5f6fa186f77409407a7eb7", SenseItemType.StorageContainers },
            { "5b5f704686f77447ec5d76d7", SenseItemType.GearComponents },
            { "5b47574386f77428ca22b32f", SenseItemType.Facecovers },
            { "5b5f6f3c86f774094242ef87", SenseItemType.Headsets },
            { "5b47574386f77428ca22b330", SenseItemType.Headgear },
            { "5b5f6f8786f77447ed563642", SenseItemType.TacticalRigs },
            { "5b5f6fd286f774093f2ecf0d", SenseItemType.SecureContainers },
            { "5b47574386f77428ca22b331", SenseItemType.Eyewear },
            { "5b47574386f77428ca22b341", SenseItemType.InfoItems },
            { "5c518ed586f774119a772aee", SenseItemType.ElectronicKeys },
            { "5c518ec986f7743b68682ce2", SenseItemType.MechanicalKeys },
            { "5b47574386f77428ca22b343", SenseItemType.Maps },
            { "5b47574386f77428ca22b33a", SenseItemType.Injectors },
            { "5b47574386f77428ca22b339", SenseItemType.InjuryTreatment },
            { "5b47574386f77428ca22b338", SenseItemType.Medkits },
            { "5b47574386f77428ca22b337", SenseItemType.Pills },
            { "5b5f71b386f774093f2ecf11", SenseItemType.FunctionalMods },
            { "5b5f750686f774093e6cb503", SenseItemType.GearMods },
            { "5b5f75b986f77447ec5d7710", SenseItemType.VitalParts },
            { "5b5f7a0886f77409407a7f96", SenseItemType.MeleeWeapons },
            { "5b5f7a2386f774093f2ed3c4", SenseItemType.Throwables },
            { "5b47574386f77428ca22b2f4", SenseItemType.Others },
            { "5b5f78b786f77447ed5636af", SenseItemType.Money },
        };

        public static bool IsLoaded => _parentMap.Count > 0;

        public static void Init()
        {
            try
            {
                string path = FindItemsJsonPath();
                if (path == null)
                {
                    Log.LogError("[SixSense] Не найден items.json! Категории будут определяться только по ParentId/TryCast.");
                    return;
                }

                Log.LogInfo($"[SixSense] Загрузка items.json: {path}");
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                string json = File.ReadAllText(path);
                using (var doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var element in doc.RootElement.EnumerateArray())
                            ParseItem(element);
                    }
                    else if (doc.RootElement.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in doc.RootElement.EnumerateObject())
                            ParseItem(prop.Value);
                    }
                }

                stopwatch.Stop();
                Log.LogInfo($"[SixSense] Загружено {_parentMap.Count} предметов за {stopwatch.ElapsedMilliseconds} мс.");
            }
            catch (Exception ex)
            {
                Log.LogError($"[SixSense] Ошибка загрузки items.json: {ex}");
            }
        }

        private static void ParseItem(JsonElement element)
        {
            try
            {
                if (element.TryGetProperty("_id", out var idProp) && idProp.ValueKind == JsonValueKind.String)
                {
                    string id = idProp.GetString();
                    if (element.TryGetProperty("_parent", out var parentProp) && parentProp.ValueKind == JsonValueKind.String)
                    {
                        string parent = parentProp.GetString();
                        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(parent))
                            _parentMap[id] = parent;
                    }
                }
            }
            catch { }
        }

        public static SenseItemType GetCategory(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return SenseItemType.All;

            string currentId = itemId;
            int depth = 0;

            while (!string.IsNullOrEmpty(currentId) && depth < 15)
            {
                if (CategoryMap.TryGetValue(currentId, out var type)) return type;
                if (!_parentMap.TryGetValue(currentId, out currentId)) break;
                depth++;
            }

            return SenseItemType.All;
        }

        private static string FindItemsJsonPath()
        {
            string baseDir = Directory.GetCurrentDirectory();

            string[] paths = new[]
            {
                Path.Combine(baseDir, "SPT_Runtime", "SPT_Data", "database", "templates", "items.json"),
                Path.Combine(baseDir, "SPT_Data", "database", "templates", "items.json"),
                Path.Combine(baseDir, "..", "SPT_Runtime", "SPT_Data", "database", "templates", "items.json"),
            };

            foreach (var p in paths)
            {
                if (File.Exists(p)) return Path.GetFullPath(p);
            }

            return null;
        }
    }
}