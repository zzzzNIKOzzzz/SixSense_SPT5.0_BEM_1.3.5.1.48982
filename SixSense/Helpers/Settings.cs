using SixSense.Enums;
using SixSense.Helpers;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP.Configuration;
using UnityEngine;

namespace SixSense.Helpers
{
    internal class Settings
    {
        private static string senseSectionTitle = "SixSense";
        private static string effectsSectionTitle = "SixSense Effects";
        private static string colorsSectionTitle = "Colors";

        public static ConfigEntry<EnableSense> Enabled { get; set; }
        public static ConfigEntry<bool> EnableExfilSense { get; set; }
        public static ConfigEntry<bool> SenseAlwaysOn { get; set; }
        public static ConfigEntry<bool> EnableContainers { get; set; }
        public static ConfigEntry<bool> EnableBodies { get; set; }
        public static ConfigEntry<bool> EnableLooseLoot { get; set; }

        public static ConfigEntry<KeyboardShortcut> SenseKey { get; set; }
        public static ConfigEntry<bool> DoubleClick { get; set; }
        public static ConfigEntry<float> Cooldown { get; set; }

        public static ConfigEntry<float> Duration { get; set; }
        public static ConfigEntry<float> ExfilDuration { get; set; }
        public static ConfigEntry<int> Radius { get; set; }
        public static ConfigEntry<int> DeadPlayerRadius { get; set; }
        public static ConfigEntry<float> Speed { get; set; }
        public static ConfigEntry<float> MaxHeight { get; set; }
        public static ConfigEntry<float> MinHeight { get; set; }

        public static ConfigEntry<bool> ContainerLootcount { get; set; }
        public static ConfigEntry<bool> EnableFlea { get; set; }
        public static ConfigEntry<bool> FleaIncludeAmmo { get; set; }
        public static ConfigEntry<bool> UseBackgroundColor { get; set; }

        public static ConfigEntry<float> Size { get; set; }
        public static ConfigEntry<float> IconSize { get; set; }
        public static ConfigEntry<float> SizeClamp { get; set; }

        public static ConfigEntry<float> VerticalOffset { get; set; }
        public static ConfigEntry<float> TextOffset { get; set; }
        public static ConfigEntry<float> ExfilVerticalOffset { get; set; }

        public static ConfigEntry<float> IntensitySpeed { get; set; }
        public static ConfigEntry<float> AlwaysOnFrequency { get; set; }

        public static ConfigEntry<float> LightIntensity { get; set; }
        public static ConfigEntry<float> LightRange { get; set; }
        public static ConfigEntry<bool> LightShadows { get; set; }

        public static ConfigEntry<float> ExfilLightIntensity { get; set; }
        public static ConfigEntry<float> ExfilLightRange { get; set; }
        public static ConfigEntry<bool> ExfilLightShadows { get; set; }

        public static ConfigEntry<float> AudioDistance { get; set; }
        public static ConfigEntry<int> AudioRolloff { get; set; }
        public static ConfigEntry<float> AudioVolume { get; set; }
        public static ConfigEntry<float> ContainerAudioVolume { get; set; }
        public static ConfigEntry<float> ActivateSenseVolume { get; set; }
        public static ConfigEntry<bool> SenseRareSound { get; set; }

        public static ConfigEntry<bool> useDof { get; set; }

        public static ConfigEntry<Color> ExfilColor { get; set; }
        public static ConfigEntry<Color> ExfilUnmetColor { get; set; }
        public static ConfigEntry<Color> TextColor { get; set; }
        public static ConfigEntry<Color> RareItemsColor { get; set; }
        public static ConfigEntry<Color> WishListItemsColor { get; set; }
        public static ConfigEntry<Color> NonFleaItemsColor { get; set; }
        public static ConfigEntry<Color> KappaItemsColor { get; set; }
        public static ConfigEntry<Color> LootableContainerColor { get; set; }
        public static ConfigEntry<Color> ObservedLootItemColor { get; set; }
        public static ConfigEntry<Color> OthersColor { get; set; }
        public static ConfigEntry<Color> BuildingMaterialsColor { get; set; }
        public static ConfigEntry<Color> ElectronicsColor { get; set; }
        public static ConfigEntry<Color> EnergyElementsColor { get; set; }
        public static ConfigEntry<Color> FlammableMaterialsColor { get; set; }
        public static ConfigEntry<Color> HouseholdMaterialsColor { get; set; }
        public static ConfigEntry<Color> MedicalSuppliesColor { get; set; }
        public static ConfigEntry<Color> ToolsColor { get; set; }
        public static ConfigEntry<Color> ValuablesColor { get; set; }
        public static ConfigEntry<Color> BackpacksColor { get; set; }
        public static ConfigEntry<Color> BodyArmorColor { get; set; }
        public static ConfigEntry<Color> EyewearColor { get; set; }
        public static ConfigEntry<Color> FacecoversColor { get; set; }
        public static ConfigEntry<Color> GearComponentsColor { get; set; }
        public static ConfigEntry<Color> HeadgearColor { get; set; }
        public static ConfigEntry<Color> HeadsetsColor { get; set; }
        public static ConfigEntry<Color> SecureContainersColor { get; set; }
        public static ConfigEntry<Color> StorageContainersColor { get; set; }
        public static ConfigEntry<Color> TacticalRigsColor { get; set; }
        public static ConfigEntry<Color> FunctionalModsColor { get; set; }
        public static ConfigEntry<Color> GearModsColor { get; set; }
        public static ConfigEntry<Color> VitalPartsColor { get; set; }
        public static ConfigEntry<Color> AssaultCarbinesColor { get; set; }
        public static ConfigEntry<Color> AssaultRiflesColor { get; set; }
        public static ConfigEntry<Color> BoltActionRiflesColor { get; set; }
        public static ConfigEntry<Color> GrenadeLaunchersColor { get; set; }
        public static ConfigEntry<Color> MachineGunsColor { get; set; }
        public static ConfigEntry<Color> MarksmanRiflesColor { get; set; }
        public static ConfigEntry<Color> PistolsColor { get; set; }
        public static ConfigEntry<Color> SMGsColor { get; set; }
        public static ConfigEntry<Color> ShotgunsColor { get; set; }
        public static ConfigEntry<Color> SpecialWeaponsColor { get; set; }
        public static ConfigEntry<Color> MeleeWeaponsColor { get; set; }
        public static ConfigEntry<Color> ThrowablesColor { get; set; }
        public static ConfigEntry<Color> AmmoPacksColor { get; set; }
        public static ConfigEntry<Color> RoundsColor { get; set; }
        public static ConfigEntry<Color> DrinksColor { get; set; }
        public static ConfigEntry<Color> FoodColor { get; set; }
        public static ConfigEntry<Color> InjectorsColor { get; set; }
        public static ConfigEntry<Color> InjuryTreatmentColor { get; set; }
        public static ConfigEntry<Color> MedkitsColor { get; set; }
        public static ConfigEntry<Color> PillsColor { get; set; }
        public static ConfigEntry<Color> ElectronicKeysColor { get; set; }
        public static ConfigEntry<Color> MechanicalKeysColor { get; set; }
        public static ConfigEntry<Color> InfoItemsColor { get; set; }
        public static ConfigEntry<Color> QuestItemsColor { get; set; }
        public static ConfigEntry<Color> SpecialEquipmentColor { get; set; }
        public static ConfigEntry<Color> MapsColor { get; set; }
        public static ConfigEntry<Color> MoneyColor { get; set; }

        public static void Init(ConfigFile Config, string version)
        {
            Localization.DetectLanguage();

            Enabled = Config.Bind(senseSectionTitle, "EnableSense", EnableSense.OnText, new ConfigDescription(Localization.T("Desc_EnableSense"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EnableSense"), Order = 380 }));
            EnableExfilSense = Config.Bind(senseSectionTitle, "EnableExfilSense", true, new ConfigDescription(Localization.T("Desc_EnableExfilSense"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EnableExfilSense"), Order = 370 }));
            SenseAlwaysOn = Config.Bind(senseSectionTitle, "AlwaysOn", false, new ConfigDescription(Localization.T("Desc_SenseAlwaysOn"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_SenseAlwaysOn"), Order = 360 }));

            EnableContainers = Config.Bind(senseSectionTitle, "EnableContainers", true, new ConfigDescription(Localization.T("Desc_EnableContainers"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EnableContainers"), Order = 355 }));
            EnableBodies = Config.Bind(senseSectionTitle, "EnableBodies", true, new ConfigDescription(Localization.T("Desc_EnableBodies"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EnableBodies"), Order = 355 }));
            EnableLooseLoot = Config.Bind(senseSectionTitle, "EnableLooseLoot", true, new ConfigDescription(Localization.T("Desc_EnableLooseLoot"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EnableLooseLoot"), Order = 355 }));

            SenseKey = Config.Bind(senseSectionTitle, "SenseKey", new KeyboardShortcut(KeyCode.F), new ConfigDescription(Localization.T("Desc_SenseKey"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_SenseKey"), Order = 350 }));
            DoubleClick = Config.Bind(senseSectionTitle, "DoubleClick", true, new ConfigDescription(Localization.T("Desc_DoubleClick"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_DoubleClick"), Order = 340, IsAdvanced = true }));
            Cooldown = Config.Bind(senseSectionTitle, "Cooldown", 2f, new ConfigDescription(Localization.T("Desc_Cooldown"), new AcceptableValueRange<float>(0f, 10f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_Cooldown"), Order = 330, IsAdvanced = true }));

            Duration = Config.Bind(senseSectionTitle, "Duration", 10f, new ConfigDescription(Localization.T("Desc_Duration"), new AcceptableValueRange<float>(1f, 60f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_Duration"), Order = 320 }));
            ExfilDuration = Config.Bind(senseSectionTitle, "ExfilDuration", 30f, new ConfigDescription(Localization.T("Desc_ExfilDuration"), new AcceptableValueRange<float>(1f, 120f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_ExfilDuration"), Order = 320 }));
            Radius = Config.Bind(senseSectionTitle, "Radius", 10, new ConfigDescription(Localization.T("Desc_Radius"), new AcceptableValueRange<int>(1, 100), new ConfigurationManagerAttributes { DispName = Localization.T("Name_Radius"), Order = 310 }));
            DeadPlayerRadius = Config.Bind(senseSectionTitle, "DeadPlayerRadius", 20, new ConfigDescription(Localization.T("Desc_DeadPlayerRadius"), new AcceptableValueRange<int>(1, 100), new ConfigurationManagerAttributes { DispName = Localization.T("Name_DeadPlayerRadius"), Order = 310 }));
            Speed = Config.Bind(senseSectionTitle, "Speed", 20f, new ConfigDescription(Localization.T("Desc_Speed"), new AcceptableValueRange<float>(1f, 100f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_Speed"), Order = 300 }));
            MaxHeight = Config.Bind(senseSectionTitle, "MaxHeight", 3f, new ConfigDescription(Localization.T("Desc_MaxHeight"), new AcceptableValueRange<float>(-5f, 10f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_MaxHeight"), Order = 290, IsAdvanced = true }));
            MinHeight = Config.Bind(senseSectionTitle, "MinHeight", -1f, new ConfigDescription(Localization.T("Desc_MinHeight"), new AcceptableValueRange<float>(-10f, 5f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_MinHeight"), Order = 280, IsAdvanced = true }));

            ContainerLootcount = Config.Bind(senseSectionTitle, "ContainerLootcount", true, new ConfigDescription(Localization.T("Desc_ContainerLootcount"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ContainerLootcount"), Order = 272, IsAdvanced = true }));
            EnableFlea = Config.Bind(senseSectionTitle, "EnableFlea", true, new ConfigDescription(Localization.T("Desc_EnableFlea"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EnableFlea"), Order = 270 }));
            FleaIncludeAmmo = Config.Bind(senseSectionTitle, "FleaIncludeAmmo", false, new ConfigDescription(Localization.T("Desc_FleaIncludeAmmo"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_FleaIncludeAmmo"), Order = 260 }));

            UseBackgroundColor = Config.Bind(senseSectionTitle, "UseBackgroundColor", false, new ConfigDescription(Localization.T("Desc_UseBackgroundColor"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_UseBackgroundColor"), Order = 255 }));

            Size = Config.Bind(senseSectionTitle, "Size", 0.5f, new ConfigDescription(Localization.T("Desc_Size"), new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_Size"), Order = 250 }));
            IconSize = Config.Bind(senseSectionTitle, "IconSize", 0.1f, new ConfigDescription(Localization.T("Desc_IconSize"), new AcceptableValueRange<float>(0.01f, 0.5f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_IconSize"), Order = 240 }));
            SizeClamp = Config.Bind(senseSectionTitle, "SizeClamp", 3.0f, new ConfigDescription(Localization.T("Desc_SizeClamp"), new AcceptableValueRange<float>(1f, 10f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_SizeClamp"), Order = 230, IsAdvanced = true }));

            VerticalOffset = Config.Bind(senseSectionTitle, "VerticalOffset", 0.22f, new ConfigDescription(Localization.T("Desc_VerticalOffset"), new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_VerticalOffset"), Order = 220 }));
            TextOffset = Config.Bind(senseSectionTitle, "TextOffset", 0.15f, new ConfigDescription(Localization.T("Desc_TextOffset"), new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_TextOffset"), Order = 217 }));
            ExfilVerticalOffset = Config.Bind(senseSectionTitle, "ExfilVerticalOffset", 40f, new ConfigDescription(Localization.T("Desc_ExfilVerticalOffset"), new AcceptableValueRange<float>(0f, 200f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_ExfilVerticalOffset"), Order = 215, IsAdvanced = true }));

            IntensitySpeed = Config.Bind(senseSectionTitle, "IntensitySpeed", 2f, new ConfigDescription(Localization.T("Desc_IntensitySpeed"), new AcceptableValueRange<float>(0.1f, 10f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_IntensitySpeed"), Order = 210, IsAdvanced = true }));
            AlwaysOnFrequency = Config.Bind(senseSectionTitle, "AlwaysOnFrequency", 2f, new ConfigDescription(Localization.T("Desc_AlwaysOnFrequency"), new AcceptableValueRange<float>(0.1f, 10f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_AlwaysOnFrequency"), Order = 200, IsAdvanced = true }));

            LightIntensity = Config.Bind(senseSectionTitle, "LightIntensity", 0.6f, new ConfigDescription(Localization.T("Desc_LightIntensity"), new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_LightIntensity"), Order = 190 }));
            LightRange = Config.Bind(senseSectionTitle, "LightRange", 2.5f, new ConfigDescription(Localization.T("Desc_LightRange"), new AcceptableValueRange<float>(0.5f, 20f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_LightRange"), Order = 180 }));
            LightShadows = Config.Bind(senseSectionTitle, "LightShadows", false, new ConfigDescription(Localization.T("Desc_LightShadows"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_LightShadows"), Order = 170, IsAdvanced = true }));

            ExfilLightIntensity = Config.Bind(senseSectionTitle, "ExfilLightIntensity", 1.0f, new ConfigDescription(Localization.T("Desc_ExfilLightIntensity"), new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_ExfilLightIntensity"), Order = 160 }));
            ExfilLightRange = Config.Bind(senseSectionTitle, "ExfilLightRange", 50f, new ConfigDescription(Localization.T("Desc_ExfilLightRange"), new AcceptableValueRange<float>(1f, 200f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_ExfilLightRange"), Order = 150 }));
            ExfilLightShadows = Config.Bind(senseSectionTitle, "ExfilLightShadows", true, new ConfigDescription(Localization.T("Desc_ExfilLightShadows"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ExfilLightShadows"), Order = 140 }));

            AudioDistance = Config.Bind(senseSectionTitle, "AudioDistance", 99f, new ConfigDescription(Localization.T("Desc_AudioDistance"), new AcceptableValueRange<float>(1f, 200f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_AudioDistance"), Order = 130, IsAdvanced = true }));
            AudioRolloff = Config.Bind(senseSectionTitle, "AudioRolloff", 100, new ConfigDescription(Localization.T("Desc_AudioRolloff"), new AcceptableValueRange<int>(1, 500), new ConfigurationManagerAttributes { DispName = Localization.T("Name_AudioRolloff"), Order = 120, IsAdvanced = true }));
            AudioVolume = Config.Bind(senseSectionTitle, "AudioVolume", 0.5f, new ConfigDescription(Localization.T("Desc_AudioVolume"), new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_AudioVolume"), Order = 112 }));
            ContainerAudioVolume = Config.Bind(senseSectionTitle, "ContainerAudioVolume", 0.5f, new ConfigDescription(Localization.T("Desc_ContainerAudioVolume"), new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_ContainerAudioVolume"), Order = 110 }));
            ActivateSenseVolume = Config.Bind(senseSectionTitle, "ActivateSenseVolume", 0.5f, new ConfigDescription(Localization.T("Desc_ActivateSenseVolume"), new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { DispName = Localization.T("Name_ActivateSenseVolume"), Order = 108 }));
            SenseRareSound = Config.Bind(senseSectionTitle, "SenseRareSound", false, new ConfigDescription(Localization.T("Desc_SenseRareSound"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_SenseRareSound"), Order = 106 }));

            useDof = Config.Bind(effectsSectionTitle, "useDof", true, new ConfigDescription(Localization.T("Desc_useDof"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_useDof"), Order = 100 }));

            // Colors
            ExfilColor = Config.Bind(colorsSectionTitle, "ExfilColor", new Color(0.01f, 1.0f, 0.01f, 1.0f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ExfilColor"), Order = 570 }));
            ExfilUnmetColor = Config.Bind(colorsSectionTitle, "ExfilUnmetColor", new Color(1.0f, 0.01f, 0.01f, 1.0f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ExfilUnmetColor"), Order = 560 }));
            TextColor = Config.Bind(colorsSectionTitle, "TextColor", new Color(0.84f, 0.88f, 0.95f, 1.0f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_TextColor"), Order = 550 }));
            RareItemsColor = Config.Bind(colorsSectionTitle, "RareItemsColor", new Color(1.0f, 0.01f, 0.01f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_RareItemsColor"), Order = 540 }));
            WishListItemsColor = Config.Bind(colorsSectionTitle, "WishListItemsColor", new Color(1.0f, 0.01f, 0.2f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_WishListItemsColor"), Order = 530 }));
            NonFleaItemsColor = Config.Bind(colorsSectionTitle, "NonFleaItemsColor", new Color(1.0f, 0.12f, 0.01f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_NonFleaItemsColor"), Order = 520 }));
            KappaItemsColor = Config.Bind(colorsSectionTitle, "KappaItemsColor", new Color(1.0f, 1.0f, 0.01f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_KappaItemsColor"), Order = 510 }));

            LootableContainerColor = Config.Bind(colorsSectionTitle, "LootableContainerColor", new Color(0.36f, 0.18f, 1.0f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_LootableContainerColor"), Order = 500 }));
            ObservedLootItemColor = Config.Bind(colorsSectionTitle, "ObservedLootItemColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ObservedLootItemColor"), Order = 490 }));

            OthersColor = Config.Bind(colorsSectionTitle, "OthersColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_OthersColor"), Order = 480 }));
            BuildingMaterialsColor = Config.Bind(colorsSectionTitle, "BuildingMaterialsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_BuildingMaterialsColor"), Order = 470 }));
            ElectronicsColor = Config.Bind(colorsSectionTitle, "ElectronicsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ElectronicsColor"), Order = 460 }));
            EnergyElementsColor = Config.Bind(colorsSectionTitle, "EnergyElementsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EnergyElementsColor"), Order = 450 }));
            FlammableMaterialsColor = Config.Bind(colorsSectionTitle, "FlammableMaterialsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_FlammableMaterialsColor"), Order = 440 }));
            HouseholdMaterialsColor = Config.Bind(colorsSectionTitle, "HouseholdMaterialsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_HouseholdMaterialsColor"), Order = 430 }));
            MedicalSuppliesColor = Config.Bind(colorsSectionTitle, "MedicalSuppliesColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MedicalSuppliesColor"), Order = 420 }));
            ToolsColor = Config.Bind(colorsSectionTitle, "ToolsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ToolsColor"), Order = 410 }));
            ValuablesColor = Config.Bind(colorsSectionTitle, "ValuablesColor", new Color(0.36f, 0.18f, 1.0f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ValuablesColor"), Order = 400 }));

            BackpacksColor = Config.Bind(colorsSectionTitle, "BackpacksColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_BackpacksColor"), Order = 390 }));
            BodyArmorColor = Config.Bind(colorsSectionTitle, "BodyArmorColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_BodyArmorColor"), Order = 380 }));
            EyewearColor = Config.Bind(colorsSectionTitle, "EyewearColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_EyewearColor"), Order = 370 }));
            FacecoversColor = Config.Bind(colorsSectionTitle, "FacecoversColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_FacecoversColor"), Order = 360 }));
            GearComponentsColor = Config.Bind(colorsSectionTitle, "GearComponentsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_GearComponentsColor"), Order = 350 }));
            HeadgearColor = Config.Bind(colorsSectionTitle, "HeadgearColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_HeadgearColor"), Order = 340 }));
            HeadsetsColor = Config.Bind(colorsSectionTitle, "HeadsetsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_HeadsetsColor"), Order = 330 }));
            SecureContainersColor = Config.Bind(colorsSectionTitle, "SecureContainersColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_SecureContainersColor"), Order = 320 }));
            StorageContainersColor = Config.Bind(colorsSectionTitle, "StorageContainersColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_StorageContainersColor"), Order = 310 }));
            TacticalRigsColor = Config.Bind(colorsSectionTitle, "TacticalRigsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_TacticalRigsColor"), Order = 300 }));

            FunctionalModsColor = Config.Bind(colorsSectionTitle, "FunctionalModsColor", new Color(0.1f, 0.35f, 0.65f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_FunctionalModsColor"), Order = 290 }));
            GearModsColor = Config.Bind(colorsSectionTitle, "GearModsColor", new Color(0.15f, 0.5f, 0.1f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_GearModsColor"), Order = 280 }));
            VitalPartsColor = Config.Bind(colorsSectionTitle, "VitalPartsColor", new Color(0.7f, 0.2f, 0.1f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_VitalPartsColor"), Order = 270 }));

            AssaultCarbinesColor = Config.Bind(colorsSectionTitle, "AssaultCarbinesColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_AssaultCarbinesColor"), Order = 260 }));
            AssaultRiflesColor = Config.Bind(colorsSectionTitle, "AssaultRiflesColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_AssaultRiflesColor"), Order = 250 }));
            BoltActionRiflesColor = Config.Bind(colorsSectionTitle, "BoltActionRiflesColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_BoltActionRiflesColor"), Order = 240 }));
            GrenadeLaunchersColor = Config.Bind(colorsSectionTitle, "GrenadeLaunchersColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_GrenadeLaunchersColor"), Order = 230 }));
            MachineGunsColor = Config.Bind(colorsSectionTitle, "MachineGunsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MachineGunsColor"), Order = 220 }));
            MarksmanRiflesColor = Config.Bind(colorsSectionTitle, "MarksmanRiflesColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MarksmanRiflesColor"), Order = 210 }));
            MeleeWeaponsColor = Config.Bind(colorsSectionTitle, "MeleeWeaponsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MeleeWeaponsColor"), Order = 200 }));
            PistolsColor = Config.Bind(colorsSectionTitle, "PistolsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_PistolsColor"), Order = 190 }));
            SMGsColor = Config.Bind(colorsSectionTitle, "SMGsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_SMGsColor"), Order = 180 }));
            ShotgunsColor = Config.Bind(colorsSectionTitle, "ShotgunsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ShotgunsColor"), Order = 170 }));
            SpecialWeaponsColor = Config.Bind(colorsSectionTitle, "SpecialWeaponsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_SpecialWeaponsColor"), Order = 160 }));
            ThrowablesColor = Config.Bind(colorsSectionTitle, "ThrowablesColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ThrowablesColor"), Order = 150 }));

            AmmoPacksColor = Config.Bind(colorsSectionTitle, "AmmoPacksColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_AmmoPacksColor"), Order = 140 }));
            RoundsColor = Config.Bind(colorsSectionTitle, "RoundsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_RoundsColor"), Order = 130 }));
            DrinksColor = Config.Bind(colorsSectionTitle, "DrinksColor", new Color(0.13f, 0.66f, 1.0f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_DrinksColor"), Order = 120 }));
            FoodColor = Config.Bind(colorsSectionTitle, "FoodColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_FoodColor"), Order = 110 }));
            InjectorsColor = Config.Bind(colorsSectionTitle, "InjectorsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_InjectorsColor"), Order = 100 }));
            InjuryTreatmentColor = Config.Bind(colorsSectionTitle, "InjuryTreatmentColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_InjuryTreatmentColor"), Order = 90 }));
            MedkitsColor = Config.Bind(colorsSectionTitle, "MedkitsColor", new Color(0.3f, 1.0f, 0.13f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MedkitsColor"), Order = 80 }));
            PillsColor = Config.Bind(colorsSectionTitle, "PillsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_PillsColor"), Order = 70 }));

            ElectronicKeysColor = Config.Bind(colorsSectionTitle, "ElectronicKeysColor", new Color(1.0f, 0.01f, 0.01f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_ElectronicKeysColor"), Order = 60 }));
            MechanicalKeysColor = Config.Bind(colorsSectionTitle, "MechanicalKeysColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MechanicalKeysColor"), Order = 50 }));

            InfoItemsColor = Config.Bind(colorsSectionTitle, "InfoItemsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_InfoItemsColor"), Order = 40 }));
            QuestItemsColor = Config.Bind(colorsSectionTitle, "QuestItemsColor", new Color(1.0f, 1.0f, 0.01f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_QuestItemsColor"), Order = 38 }));
            SpecialEquipmentColor = Config.Bind(colorsSectionTitle, "SpecialEquipmentColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_SpecialEquipmentColor"), Order = 30 }));
            MapsColor = Config.Bind(colorsSectionTitle, "MapsColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MapsColor"), Order = 20 }));
            MoneyColor = Config.Bind(colorsSectionTitle, "MoneyColor", new Color(0.84f, 0.88f, 0.95f, 0.8f), new ConfigDescription(Localization.T("Desc_Color"), null, new ConfigurationManagerAttributes { DispName = Localization.T("Name_MoneyColor"), Order = 10 }));
        }

        private static void ResetDefaults()
        {
            Size.Value = (float)Size.DefaultValue;
            IconSize.Value = (float)IconSize.DefaultValue;
            SizeClamp.Value = (float)SizeClamp.DefaultValue;
            VerticalOffset.Value = (float)VerticalOffset.DefaultValue;
            TextOffset.Value = (float)TextOffset.DefaultValue;
            ExfilVerticalOffset.Value = (float)ExfilVerticalOffset.DefaultValue;
        }
    }
}