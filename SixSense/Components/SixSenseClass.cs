using SixSense.Enums;
using SixSense.Helpers;
using SixSense.Models;
using EFT;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace SixSense.Components
{
    public class SixSenseClass : MonoBehaviour
    {
        public static Player Player;

        public static RaycastHit hit;
        public static LayerMask LowLayerMask;
        public static LayerMask HighLayerMask;
        public static LayerMask FoliageLayerMask;

        public static float CooldownTime = 0f;
        public static float AlwaysOnTime = 0f;
        public static float Radius = 0f;

        public static PrismEffects prismEffects;

        public static ItemsJsonClass itemsJsonClass;

        public static float lastDoubleClickTime = 0.0f;

        public static Dictionary<string, Sprite> LoadedSprites = new Dictionary<string, Sprite>();
        public static Dictionary<string, AudioClip> LoadedAudioClips = new Dictionary<string, AudioClip>();

        public static Vector3[] SenseOverlapLocations = new Vector3[9] { Vector3.zero, Vector3.forward, Vector3.back, Vector3.left, Vector3.right, Vector3.forward + Vector3.left, Vector3.forward + Vector3.right, Vector3.back + Vector3.left, Vector3.back + Vector3.right };
        public static int CurrentOverlapLocation = 9;

        public static LayerMask BoxInteractiveLayerMask;
        public static LayerMask BoxDeadbodyLayerMask;
        public static int[] CurrentOverlapCount = new int[9];
        public static Collider[] CurrentOverlapLoctionColliders = new Collider[100];

        public static Dictionary<int, SixSenseWorld> SenseWorlds = new Dictionary<int, SixSenseWorld>();

        public static List<SenseDeadPlayer> DeadPlayers = new List<SenseDeadPlayer>();

        public static List<SixSenseExfil> SenseExfils = new List<SixSenseExfil>();
        public static SixSenseExfil ClosestSixSenseExfil = null;

        public static Transform parent;

        public static string scene;

        private AudioSource SenseAudioSource { get; set; }

        private readonly Queue<string> _audioQueue = new Queue<string>();
        private UnityWebRequest _currentAudioReq;
        private string _currentAudioFile;
        private bool _audioLoading;

        public void Initialize(AudioSource senseAudioSource)
        {
            this.SenseAudioSource = senseAudioSource;
        }

        public void Awake()
        {
            LowLayerMask = LayerMask.GetMask("Terrain", "LowPolyCollider", "HitCollider");
            HighLayerMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider");
            FoliageLayerMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider", "Foliage");

            BoxInteractiveLayerMask = LayerMask.GetMask("Interactive");
            BoxDeadbodyLayerMask = LayerMask.GetMask("Deadbody");
            SixSensePlugin.LogSource.LogDebug($"[SixSense] Interactive Mask: {BoxInteractiveLayerMask.value}, Deadbody Mask: {BoxDeadbodyLayerMask.value}");
        }

        public void Start()
        {
            string itemsJsonPath = Path.Combine(SixSensePlugin.PluginFolder, "Items.json");
            if (File.Exists(itemsJsonPath))
            {
                try { itemsJsonClass = ReadFromJsonFile<ItemsJsonClass>(itemsJsonPath); }
                catch (Exception ex) { SixSensePlugin.LogSource.LogError($"[SixSense] Items.json parse error: {ex}"); }
            }
            else
            {
                SixSensePlugin.LogSource.LogWarning($"[SixSense] Items.json not found: {itemsJsonPath}");
            }

            LoadSpritesSync();
            StartAudioLoading();

            SixSensePlugin.LogSource.LogDebug($"[SixSense] Sprites loaded: {LoadedSprites.Count} (sounds continue loading in background)");
        }

        private void LoadSpritesSync()
        {
            SixSensePlugin.LogSource.LogInfo("[SixSense] LoadSpritesSync START");
            if (LoadedSprites.Count > 0)
            {
                SixSensePlugin.LogSource.LogInfo($"[SixSense] LoadSpritesSync: словарь уже содержит {LoadedSprites.Count} спрайтов, пропускаем загрузку.");
                return;
            }

            string imagesPath = Path.Combine(SixSensePlugin.PluginFolder, "images");
            SixSensePlugin.LogSource.LogInfo($"[SixSense] Путь к иконкам: {imagesPath}, существует: {Directory.Exists(imagesPath)}");
            if (!Directory.Exists(imagesPath))
            {
                SixSensePlugin.LogSource.LogWarning("[SixSense] Папка images НЕ НАЙДЕНА!");
                return;
            }

            string[] files = Directory.GetFiles(imagesPath, "*.png");
            SixSensePlugin.LogSource.LogInfo($"[SixSense] Найдено {files.Length} PNG файлов.");

            foreach (string file in files)
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(file);
                    if (bytes == null || bytes.Length == 0)
                    {
                        SixSensePlugin.LogSource.LogWarning($"[SixSense] Пустой файл: {file}");
                        continue;
                    }

                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (!tex.LoadImage(bytes))
                    {
                        SixSensePlugin.LogSource.LogWarning($"[SixSense] LoadImage failed: {file}");
                        continue;
                    }
                    tex.Apply();
                    var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                    LoadedSprites[Path.GetFileName(file)] = sprite;
                    SixSensePlugin.LogSource.LogInfo($"[SixSense] Загружен спрайт: {Path.GetFileName(file)}");
                }
                catch (Exception ex)
                {
                    SixSensePlugin.LogSource.LogError($"[SixSense] Ошибка спрайта {file}: {ex}");
                }
            }
            SixSensePlugin.LogSource.LogInfo($"[SixSense] LoadSpritesSync END. Всего спрайтов: {LoadedSprites.Count}");
        }

        private void StartAudioLoading()
        {
            string soundsPath = Path.Combine(SixSensePlugin.PluginFolder, "sounds");
            SixSensePlugin.LogSource.LogDebug($"[SixSense] Sounds path: {soundsPath}, exists: {Directory.Exists(soundsPath)}");
            if (!Directory.Exists(soundsPath)) return;
            foreach (var f in Directory.GetFiles(soundsPath)) _audioQueue.Enqueue(f);
            _audioLoading = _audioQueue.Count > 0;
            SixSensePlugin.LogSource.LogDebug($"[SixSense] Queued {_audioQueue.Count} sound file(s)");
        }

        private void TickAudioLoading()
        {
            if (!_audioLoading) return;

            if (_currentAudioReq != null)
            {
                if (!_currentAudioReq.isDone) return;

                if (_currentAudioReq.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var clip = DownloadHandlerAudioClip.GetContent(_currentAudioReq);
                        if (clip != null && _currentAudioFile != null)
                            LoadedAudioClips[Path.GetFileName(_currentAudioFile)] = clip;
                    }
                    catch (Exception ex)
                    {
                        SixSensePlugin.LogSource.LogError($"[SixSense] Audio error {_currentAudioFile}: {ex}");
                    }
                }
                else
                {
                    SixSensePlugin.LogSource.LogWarning($"[SixSense] Audio load failed {_currentAudioFile}: {_currentAudioReq.error}");
                }

                try { _currentAudioReq.Dispose(); } catch { }
                _currentAudioReq = null;
                _currentAudioFile = null;
            }

            if (_audioQueue.Count == 0)
            {
                _audioLoading = false;
                SixSensePlugin.LogSource.LogDebug($"[SixSense] Sounds loaded: {LoadedAudioClips.Count}");
                return;
            }

            _currentAudioFile = _audioQueue.Dequeue();
            string uri = "file:///" + _currentAudioFile.Replace("\\", "/");
            AudioType audioType = Path.GetExtension(_currentAudioFile).ToLowerInvariant() == ".ogg"
                ? AudioType.OGGVORBIS
                : AudioType.WAV;
            _currentAudioReq = UnityWebRequestMultimedia.GetAudioClip(uri, audioType);
            _currentAudioReq.SendWebRequest();
        }

        public void Update()
        {
            TickAudioLoading();

            if (gameObject == null || Player == null || Player.Pointer == IntPtr.Zero || Player.Transform == null)
                return;

            if (Settings.Enabled == null || Settings.Enabled.Value == EnableSense.Off)
                return;

            if (CurrentOverlapLocation <= 8)
            {
                int idx = CurrentOverlapLocation;

                Collider[] colliders = Physics.OverlapBox(
                    Player.Transform.position + SenseOverlapLocations[idx] * (Settings.Radius.Value * 2f / 3f),
                    Vector3.one * (Settings.Radius.Value * 2f / 3f),
                    Quaternion.Euler(0f, 0f, 0f),
                    BoxInteractiveLayerMask,
                    QueryTriggerInteraction.Collide);

                int CurrentOverlapCountTest = colliders.Length;
                int nonNull = 0;

                for (int i = 0; i < CurrentOverlapCountTest; i++)
                {
                    var col = colliders[i];
                    if (col == null) continue;
                    nonNull++;

                    int id = col.GetInstanceID();

                    if (!SenseWorlds.ContainsKey(id))
                    {
                        GameObject SenseWorldGameObject = new GameObject("SenseWorld");
                        SixSenseWorld SixSenseWorld = SenseWorldGameObject.AddComponent<SixSenseWorld>();
                        SixSenseWorld.OwnerCollider = col;
                        SixSenseWorld.OwnerGameObject = col.gameObject;
                        SixSenseWorld.Id = id;
                        SixSenseWorld.Delay = Vector3.Distance(Player.Transform.position, col.transform.position) / Settings.Speed.Value;
                        SenseWorlds.Add(id, SixSenseWorld);
                    }
                    else if (SenseWorlds.TryGetValue(id, out var world) && world != null)
                    {
                        world.RestartSense();
                    }
                    else
                    {
                        SenseWorlds.Remove(id);
                    }
                }
                CurrentOverlapLocation++;
                SixSensePlugin.LogSource.LogDebug($"[SixSense] Point {idx}: found {CurrentOverlapCountTest}, nonNull={nonNull}, dict={SenseWorlds.Count}");
            }
            else if (Settings.SenseAlwaysOn != null && Settings.SenseAlwaysOn.Value)
            {
                AlwaysOnTime += Time.deltaTime;
                if (AlwaysOnTime > Settings.AlwaysOnFrequency.Value)
                {
                    AlwaysOnTime = 0f;
                    CurrentOverlapLocation = 0;
                    SenseDeadBodies();
                }
            }
            if (Settings.Cooldown != null && CooldownTime < Settings.Cooldown.Value)
            {
                CooldownTime += Time.deltaTime;
            }
            if (Settings.SenseKey != null && Input.GetKeyDown(Settings.SenseKey.Value.MainKey))
            {
                SixSensePlugin.LogSource.LogDebug($"[SixSense] Sense key pressed!");
                bool fire = false;
                if (Settings.DoubleClick.Value)
                {
                    float timeSinceLastClick = Time.time - lastDoubleClickTime;
                    lastDoubleClickTime = Time.time;
                    if (timeSinceLastClick <= 0.5f && CooldownTime >= Settings.Cooldown.Value)
                        fire = true;
                }
                else
                {
                    if (CooldownTime >= Settings.Cooldown.Value)
                        fire = true;
                }
                if (fire)
                {
                    CooldownTime = 0f;
                    CurrentOverlapLocation = 0;
                    SenseDeadBodies();
                    ShowSenseExfils();
                    Radius = 0f;

                    var snapshot = new List<SixSenseWorld>(SenseWorlds.Values);
                    SenseWorlds.Clear();
                    foreach (var world in snapshot)
                    {
                        if (world != null) world.RemoveSense();
                    }

                    if (prismEffects != null) prismEffects.useDof = Settings.useDof.Value;
                    if (SenseAudioSource != null && LoadedAudioClips.TryGetValue("Sense.wav", out var clip) && clip != null)
                    {
                        SenseAudioSource.PlayOneShot(clip, Settings.ActivateSenseVolume.Value);
                    }
                }
            }
            if (Radius < Mathf.Max(Settings.Radius.Value, Settings.DeadPlayerRadius.Value))
            {
                Radius += Settings.Speed.Value * Time.deltaTime;
                if (prismEffects != null)
                {
                    prismEffects.dofFocusPoint = Radius - prismEffects.dofFocusDistance;
                    if (prismEffects.dofRadius < 0.5f)
                    {
                        prismEffects.dofRadius += 2f * Time.deltaTime;
                    }
                }
            }
            else if (prismEffects != null && prismEffects.dofRadius > 0.001f)
            {
                prismEffects.dofRadius -= 0.5f * Time.deltaTime;
                if (prismEffects.dofRadius < 0.001f)
                {
                    prismEffects.useDof = false;
                }
            }
        }

        public static void Clear()
        {
            SixSensePlugin.LogSource.LogDebug("[SixSense] Clear() вызван");
            if (SenseWorlds != null && SenseWorlds.Count > 0)
            {
                var snapshot = new List<SixSenseWorld>(SenseWorlds.Values);
                SenseWorlds.Clear();
                foreach (var world in snapshot)
                {
                    if (world == null) continue;
                    try { world.RemoveSense(); } catch { }
                }
            }

            ClosestSixSenseExfil = null;

            if (SenseExfils != null)
            {
                SenseExfils = SenseExfils.Where(x => x != null).ToList();
            }

            if (DeadPlayers != null)
            {
                DeadPlayers.Clear();
            }

            CurrentOverlapLocation = 9;
            AlwaysOnTime = 0f;
            CooldownTime = 0f;
            Radius = 0f;
            lastDoubleClickTime = 0f;
            LoadedSprites.Clear();
            LoadedAudioClips.Clear();
            SixSensePlugin.LogSource.LogDebug("[SixSense] Clear() завершён");
        }

        public void SenseDeadBodies()
        {
            if (Settings.EnableBodies == null || !Settings.EnableBodies.Value) return;
            if (Player == null || Player.Pointer == IntPtr.Zero) return;

            for (int idx = DeadPlayers.Count - 1; idx >= 0; idx--)
            {
                var deadPlayer = DeadPlayers[idx];
                try
                {
                    if (deadPlayer.victim == null || deadPlayer.victim.Pointer == IntPtr.Zero)
                    {
                        DeadPlayers.RemoveAt(idx);
                        continue;
                    }

                    Vector3 pos;
                    try { pos = deadPlayer.victim.Transform.position; }
                    catch { DeadPlayers.RemoveAt(idx); continue; }

                    float dist = Vector3.Distance(Player.Transform.position, pos);
                    if (dist < Settings.DeadPlayerRadius.Value)
                    {
                        int victimId = deadPlayer.victim.GetInstanceID();
                        if (!SenseWorlds.ContainsKey(victimId))
                        {
                            GameObject SenseWorldGameObject = new GameObject("SenseWorld");
                            SixSenseWorld SixSenseWorld = SenseWorldGameObject.AddComponent<SixSenseWorld>();
                            SixSenseWorld.OwnerGameObject = deadPlayer.victim.gameObject;
                            SixSenseWorld.Id = victimId;
                            SixSenseWorld.Delay = dist / Settings.Speed.Value;
                            SixSenseWorld.Lazy = false;
                            SixSenseWorld.SenseWorldType = SenseWorldType.Deadbody;
                            SixSenseWorld.SenseDeadPlayer = deadPlayer.victim;
                            SenseWorlds.Add(SixSenseWorld.Id, SixSenseWorld);
                        }
                        else if (SenseWorlds.TryGetValue(victimId, out var world) && world != null)
                        {
                            world.RestartSense();
                        }
                    }
                }
                catch (Exception ex)
                {
                    SixSensePlugin.LogSource.LogError($"[SixSense] SenseDeadBodies error: {ex}");
                    DeadPlayers.RemoveAt(idx);
                }
            }
        }

        public void ShowSenseExfils()
        {
            if (!Settings.EnableExfilSense.Value) return;

            if (scene == "Factory_Day" || scene == "Factory_Night" || scene == "Laboratory_Scripts") return;

            float ClosestDistance = 10000000000f;
            if (ClosestSixSenseExfil != null && ClosestSixSenseExfil.light != null) ClosestSixSenseExfil.light.shadows = LightShadows.None;
            foreach (SixSenseExfil senseExfil in SenseExfils)
            {
                if (senseExfil == null) continue;

                if (Player != null && Vector3.Distance(senseExfil.transform.position, Player.gameObject.transform.position) < ClosestDistance)
                {
                    ClosestSixSenseExfil = senseExfil;
                    ClosestDistance = Vector3.Distance(senseExfil.transform.position, Player.gameObject.transform.position);
                }

                if (senseExfil.Intensity > 0.5f)
                {
                    senseExfil.LifeSpan = 0f;
                    senseExfil.UpdateSense();
                }
                else
                {
                    senseExfil.ShowSense();
                }
            }
            if (Settings.ExfilLightShadows.Value && ClosestSixSenseExfil != null && ClosestSixSenseExfil.light != null) ClosestSixSenseExfil.light.shadows = LightShadows.Hard;
        }

        public static SenseItemType GetSenseItemType(Type itemType)
        {
            if (JsonTypes.TypeTable["57864ada245977548638de91"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.BuildingMaterials;
            if (JsonTypes.TypeTable["57864a66245977548f04a81f"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Electronics;
            if (JsonTypes.TypeTable["57864ee62459775490116fc1"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.EnergyElements;
            if (JsonTypes.TypeTable["57864e4c24597754843f8723"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.FlammableMaterials;
            if (JsonTypes.TypeTable["57864c322459775490116fbf"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.HouseholdMaterials;
            if (JsonTypes.TypeTable["57864c8c245977548867e7f1"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.MedicalSupplies;
            if (JsonTypes.TypeTable["57864bb7245977548b3b66c2"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Tools;
            if (JsonTypes.TypeTable["57864a3d24597754843f8721"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Valuables;
            if (JsonTypes.TypeTable["590c745b86f7743cc433c5f2"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Others;
            if (JsonTypes.TypeTable["5448e53e4bdc2d60728b4567"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Backpacks;
            if (JsonTypes.TypeTable["5448e54d4bdc2dcc718b4568"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.BodyArmor;
            if (JsonTypes.TypeTable["5448e5724bdc2ddf718b4568"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Eyewear;
            if (JsonTypes.TypeTable["5a341c4686f77469e155819e"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Facecovers;
            if (JsonTypes.TypeTable["5a341c4086f77401f2541505"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Headgear;
            if (JsonTypes.TypeTable["57bef4c42459772e8d35a53b"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.GearComponents;
            if (JsonTypes.TypeTable["5b3f15d486f77432d0509248"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.GearComponents;
            if (JsonTypes.TypeTable["5645bcb74bdc2ded0b8b4578"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Headsets;
            if (JsonTypes.TypeTable["5448bf274bdc2dfc2f8b456a"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.SecureContainers;
            if (JsonTypes.TypeTable["5795f317245977243854e041"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.StorageContainers;
            if (JsonTypes.TypeTable["5448e5284bdc2dcb718b4567"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.TacticalRigs;
            if (JsonTypes.TypeTable["550aa4154bdc2dd8348b456b"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.FunctionalMods;
            if (JsonTypes.TypeTable["55802f3e4bdc2de7118b4584"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.GearMods;
            if (JsonTypes.TypeTable["5a74651486f7744e73386dd1"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.GearMods;
            if (JsonTypes.TypeTable["55802f4a4bdc2ddb688b4569"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.VitalParts;
            if (JsonTypes.TypeTable["5447e1d04bdc2dff2f8b4567"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.MeleeWeapons;
            if (JsonTypes.TypeTable["543be6564bdc2df4348b4568"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Throwables;
            if (JsonTypes.TypeTable["543be5cb4bdc2deb348b4568"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.AmmoPacks;
            if (JsonTypes.TypeTable["5485a8684bdc2da71d8b4567"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Rounds;
            if (JsonTypes.TypeTable["5448e8d64bdc2dce718b4568"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Drinks;
            if (JsonTypes.TypeTable["5448e8d04bdc2ddf718b4569"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Food;
            if (JsonTypes.TypeTable["5448f3a64bdc2d60728b456a"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Injectors;
            if (JsonTypes.TypeTable["5448f3ac4bdc2dce718b4569"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.InjuryTreatment;
            if (JsonTypes.TypeTable["5448f39d4bdc2d0a728b4568"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Medkits;
            if (JsonTypes.TypeTable["5448f3a14bdc2d27728b4569"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Pills;
            if (JsonTypes.TypeTable["5c164d2286f774194c5e69fa"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.ElectronicKeys;
            if (JsonTypes.TypeTable["5c99f98d86f7745c314214b3"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.MechanicalKeys;
            if (JsonTypes.TypeTable["5448ecbe4bdc2d60728b4568"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.InfoItems;
            if (JsonTypes.TypeTable["5447e0e74bdc2d3c308b4567"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.SpecialEquipment;
            if (JsonTypes.TypeTable["616eb7aea207f41933308f46"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.SpecialEquipment;
            if (JsonTypes.TypeTable["61605ddea09d851a0a0c1bbc"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.SpecialEquipment;
            if (JsonTypes.TypeTable["5f4fbaaca5573a5ac31db429"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.SpecialEquipment;
            if (JsonTypes.TypeTable["567849dd4bdc2d150f8b456e"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Maps;
            if (JsonTypes.TypeTable["543be5dd4bdc2deb348b4569"].IsAssignableFrom(Il2CppType.From(itemType))) return SenseItemType.Money;

            string fullName = "";
            try { fullName = itemType?.FullName ?? ""; } catch { }
            if (!string.IsNullOrEmpty(fullName))
            {
                if (fullName.Contains("Ammo")) return SenseItemType.Rounds;
                if (fullName.Contains("Barter")) return SenseItemType.Others;
                if (fullName.Contains("Money")) return SenseItemType.Money;
                if (fullName.Contains("Meds") || fullName.Contains("MedKit")) return SenseItemType.Medkits;
                if (fullName.Contains("Food") || fullName.Contains("Drink")) return SenseItemType.Food;
                if (fullName.Contains("Key")) return SenseItemType.MechanicalKeys;
                if (fullName.Contains("Throwable") || fullName.Contains("Grenade")) return SenseItemType.Throwables;
                if (fullName.Contains("Backpack")) return SenseItemType.Backpacks;
                if (fullName.Contains("Armor") || fullName.Contains("Armored")) return SenseItemType.BodyArmor;
                if (fullName.Contains("Headwear") || fullName.Contains("Helmet")) return SenseItemType.Headgear;
                if (fullName.Contains("Vest") || fullName.Contains("Rig")) return SenseItemType.TacticalRigs;
                if (fullName.Contains("Mod")) return SenseItemType.FunctionalMods;
            }

            return SenseItemType.All;
        }

        public static void WriteToJsonFile<T>(string filePath, T objectToWrite, bool append = false) where T : new()
        {
            var options = new JsonSerializerOptions { WriteIndented = true, IncludeFields = false };
            var contentsToWriteToFile = JsonSerializer.Serialize(objectToWrite, options);
            File.WriteAllText(filePath, contentsToWriteToFile);
        }

        public static T ReadFromJsonFile<T>(string filePath) where T : new()
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, IncludeFields = false };
            var fileContents = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<T>(fileContents, options);
        }

        public static void ReloadFiles(bool onlySounds)
        {
            var inst = UnityEngine.Object.FindObjectOfType<SixSenseClass>();
            if (inst == null) return;
            if (!onlySounds) inst.LoadSpritesSync();
            inst.StartAudioLoading();
        }
    }
}