using SixSense.Enums;
using SixSense.Helpers;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.HealthSystem;
using EFT.UI;
using EFT.UI.DragAndDrop;
using Il2CppInterop.Runtime;
using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace SixSense.Components
{
    public class SixSenseItem : SixSenseConstructor
    {
        private ObservedLootItem observedLootItem;
        private string type;

        public SenseItemType senseItemType = SenseItemType.All;

        private static readonly BepInEx.Logging.ManualLogSource DebugLog =
            BepInEx.Logging.Logger.CreateLogSource("SixSense.Debug");

        public override void SetSense(ObservedLootItem ObservedLootItem)
        {
            senseItemType = SenseItemType.All;
            color = Settings.ObservedLootItemColor.Value;

            observedLootItem = ObservedLootItem;
            if (observedLootItem != null && observedLootItem.gameObject.activeSelf && observedLootItem.Item != null)
            {
                if (observedLootItem.Item.TryCast<Weapon>() != null || observedLootItem.Item.TryCast<ArmoredEquipment>() != null)
                {
                    if (observedLootItem.Item.TryGetItemComponent(out RepairableComponent repairableComponentCheck))
                    {
                        if ((int)repairableComponentCheck.Durability == 0)
                        {
                            SixSenseWorld.CancelSense();
                            return;
                        }
                    }
                }

                observedLootItem.ItemOwner.RemoveItemEvent += new Action<RemoveItemEventArgs>(RemoveLootItem);

                var item = observedLootItem.Item;
                var weapon = item.TryCast<Weapon>();

                if (weapon != null)
                {
                    switch (weapon.WeapClass)
                    {
                        case "assaultCarbine": senseItemType = SenseItemType.AssaultCarbines; color = Settings.AssaultCarbinesColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_carbines.png"); type = SixSenseHelper.Localized("5b5f78e986f77447ed5636b1", EStringCase.None); break;
                        case "assaultRifle": senseItemType = SenseItemType.AssaultRifles; color = Settings.AssaultRiflesColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_assaultrifles.png"); type = SixSenseHelper.Localized("5b5f78fc86f77409407a7f90", EStringCase.None); break;
                        case "sniperRifle": senseItemType = SenseItemType.BoltActionRifles; color = Settings.BoltActionRiflesColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_botaction.png"); type = SixSenseHelper.Localized("5b5f798886f77447ed5636b5", EStringCase.None); break;
                        case "grenadeLauncher": senseItemType = SenseItemType.GrenadeLaunchers; color = Settings.GrenadeLaunchersColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_gl.png"); type = SixSenseHelper.Localized("5b5f79d186f774093f2ed3c2", EStringCase.None); break;
                        case "machinegun": senseItemType = SenseItemType.MachineGuns; color = Settings.MachineGunsColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_mg.png"); type = SixSenseHelper.Localized("5b5f79a486f77409407a7f94", EStringCase.None); break;
                        case "marksmanRifle": senseItemType = SenseItemType.MarksmanRifles; color = Settings.MarksmanRiflesColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_dmr.png"); type = SixSenseHelper.Localized("5b5f791486f774093f2ed3be", EStringCase.None); break;
                        case "pistol": senseItemType = SenseItemType.Pistols; color = Settings.PistolsColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_pistols.png"); type = SixSenseHelper.Localized("5b5f792486f77447ed5636b3", EStringCase.None); break;
                        case "smg": senseItemType = SenseItemType.SMGs; color = Settings.SMGsColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_smg.png"); type = SixSenseHelper.Localized("5b5f796a86f774093f2ed3c0", EStringCase.None); break;
                        case "shotgun": senseItemType = SenseItemType.Shotguns; color = Settings.ShotgunsColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_shotguns.png"); type = SixSenseHelper.Localized("5b5f794b86f77409407a7f92", EStringCase.None); break;
                        case "specialWeapon": senseItemType = SenseItemType.SpecialWeapons; color = Settings.SpecialWeaponsColor.Value; sprite = SixSenseClass.LoadedSprites.GetValueOrDefault("icon_weapons_special.png"); type = SixSenseHelper.Localized("5b5f79eb86f77447ed5636b7", EStringCase.None); break;
                        default: 
                            senseItemType = ItemsDatabase.GetCategory(item.StringTemplateId); 
                            break;
                    }
                }
                else
                {
                    if (ItemViewFactory.IsSecureContainer(item))
                    {
                        senseItemType = SenseItemType.SecureContainers;
                    }
                    else
                    {
                        string itemId = item.StringTemplateId;
                        senseItemType = ItemsDatabase.GetCategory(itemId);

                        if (senseItemType == SenseItemType.All)
                        {
                            if (item.TryCast<Headwear>() != null) senseItemType = SenseItemType.Headgear;
                            else if (item.TryCast<FaceCover>() != null) senseItemType = SenseItemType.Facecovers;
                            else if (item.TryCast<ArmoredEquipment>() != null) senseItemType = SenseItemType.BodyArmor;
                            else if (item.TryCast<Vest>() != null) senseItemType = SenseItemType.TacticalRigs;
                            else if (item.TryCast<Backpack>() != null) senseItemType = SenseItemType.Backpacks;
                            else if (item.TryCast<MedKit>() != null) senseItemType = SenseItemType.Medkits;
                            else if (item.TryCast<Stimulator>() != null) senseItemType = SenseItemType.Injectors;
                            else if (item.TryCast<Meds>() != null) senseItemType = SenseItemType.InjuryTreatment;
                            else if (item.TryCast<FoodDrink>() != null) senseItemType = SenseItemType.Food;
                            else if (item.TryCast<Keycard>() != null) senseItemType = SenseItemType.ElectronicKeys;
                            else if (item.TryCast<Key>() != null) senseItemType = SenseItemType.MechanicalKeys;
                            else if (item.TryCast<AmmoBox>() != null) senseItemType = SenseItemType.AmmoPacks;
                            else if (item.TryCast<Ammo>() != null) senseItemType = SenseItemType.Rounds;
                            else if (item.TryCast<Knife>() != null) senseItemType = SenseItemType.MeleeWeapons;
                            else if (item.TryCast<ThrowWeap>() != null) senseItemType = SenseItemType.Throwables;
                            else if (item.TryCast<Mod>() != null) senseItemType = SenseItemType.FunctionalMods;
                            else if (item.TryCast<Money>() != null) senseItemType = SenseItemType.Money;
                            else if (item.TryCast<BarterItem>() != null) senseItemType = SenseItemType.Others;
                        }

                        if (senseItemType == SenseItemType.All)
                        {
                            DebugLog.LogDebug($"[SixSense] Предмет не найден в базе и TryCast: Name='{item.Name}', ID='{itemId}'");
                        }
                    }
                }

                switch (senseItemType)
                {
                    case SenseItemType.All:
                        color = Settings.ObservedLootItemColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("ObservedLootItem.png")) sprite = SixSenseClass.LoadedSprites["ObservedLootItem.png"];
                        type = "Предмет";
                        break;
                    case SenseItemType.Others:
                        color = Settings.OthersColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_others.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_others.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2f4", EStringCase.None);
                        break;
                    case SenseItemType.BuildingMaterials:
                        color = Settings.BuildingMaterialsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_building.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_building.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2ee", EStringCase.None);
                        break;
                    case SenseItemType.Electronics:
                        color = Settings.ElectronicsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_electronics.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_electronics.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2ef", EStringCase.None);
                        break;
                    case SenseItemType.EnergyElements:
                        color = Settings.EnergyElementsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_energy.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_energy.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2ed", EStringCase.None);
                        break;
                    case SenseItemType.FlammableMaterials:
                        color = Settings.FlammableMaterialsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_flammable.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_flammable.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2f2", EStringCase.None);
                        break;
                    case SenseItemType.HouseholdMaterials:
                        color = Settings.HouseholdMaterialsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_household.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_household.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2f0", EStringCase.None);
                        break;
                    case SenseItemType.MedicalSupplies:
                        color = Settings.MedicalSuppliesColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_medical.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_medical.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2f3", EStringCase.None);
                        break;
                    case SenseItemType.Tools:
                        color = Settings.ToolsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_tools.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_tools.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2f6", EStringCase.None);
                        break;
                    case SenseItemType.Valuables:
                        color = Settings.ValuablesColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter_valuables.png")) sprite = SixSenseClass.LoadedSprites["icon_barter_valuables.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b2f1", EStringCase.None);
                        break;
                    case SenseItemType.Backpacks:
                        color = Settings.BackpacksColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_backpacks.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_backpacks.png"];
                        type = SixSenseHelper.Localized("5b5f6f6c86f774093f2ecf0b", EStringCase.None);
                        break;
                    case SenseItemType.BodyArmor:
                        color = Settings.BodyArmorColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_armor.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_armor.png"];
                        type = SixSenseHelper.Localized("5b5f701386f774093f2ecf0f", EStringCase.None);
                        break;
                    case SenseItemType.Eyewear:
                        color = Settings.EyewearColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_visors.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_visors.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b331", EStringCase.None);
                        break;
                    case SenseItemType.Facecovers:
                        color = Settings.FacecoversColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_facecovers.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_facecovers.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b32f", EStringCase.None);
                        break;
                    case SenseItemType.GearComponents:
                        color = Settings.GearComponentsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_components.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_components.png"];
                        type = SixSenseHelper.Localized("5b5f704686f77447ec5d76d7", EStringCase.None);
                        break;
                    case SenseItemType.Headgear:
                        color = Settings.HeadgearColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_headwear.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_headwear.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b330", EStringCase.None);
                        break;
                    case SenseItemType.Headsets:
                        color = Settings.HeadsetsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_headsets.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_headsets.png"];
                        type = SixSenseHelper.Localized("5b5f6f3c86f774094242ef87", EStringCase.None);
                        break;
                    case SenseItemType.SecureContainers:
                        color = Settings.SecureContainersColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_secured.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_secured.png"];
                        type = SixSenseHelper.Localized("5b5f6fd286f774093f2ecf0d", EStringCase.None);
                        break;
                    case SenseItemType.StorageContainers:
                        color = Settings.StorageContainersColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_cases.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_cases.png"];
                        type = SixSenseHelper.Localized("5b5f6fa186f77409407a7eb7", EStringCase.None);
                        break;
                    case SenseItemType.TacticalRigs:
                        color = Settings.TacticalRigsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_gear_rigs.png")) sprite = SixSenseClass.LoadedSprites["icon_gear_rigs.png"];
                        type = SixSenseHelper.Localized("5b5f6f8786f77447ed563642", EStringCase.None);
                        break;
                    case SenseItemType.FunctionalMods:
                        color = Settings.FunctionalModsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_mods_functional.png")) sprite = SixSenseClass.LoadedSprites["icon_mods_functional.png"];
                        type = SixSenseHelper.Localized("5b5f71b386f774093f2ecf11", EStringCase.None);
                        break;
                    case SenseItemType.GearMods:
                        color = Settings.GearModsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_mods_gear.png")) sprite = SixSenseClass.LoadedSprites["icon_mods_gear.png"];
                        type = SixSenseHelper.Localized("5b5f750686f774093e6cb503", EStringCase.None);
                        break;
                    case SenseItemType.VitalParts:
                        color = Settings.VitalPartsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_mods_vital.png")) sprite = SixSenseClass.LoadedSprites["icon_mods_vital.png"];
                        type = SixSenseHelper.Localized("5b5f75b986f77447ec5d7710", EStringCase.None);
                        break;
                    case SenseItemType.MeleeWeapons:
                        color = Settings.MeleeWeaponsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_weapons_melee.png")) sprite = SixSenseClass.LoadedSprites["icon_weapons_melee.png"];
                        type = SixSenseHelper.Localized("5b5f7a0886f77409407a7f96", EStringCase.None);
                        break;
                    case SenseItemType.Throwables:
                        color = Settings.ThrowablesColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_weapons_throw.png")) sprite = SixSenseClass.LoadedSprites["icon_weapons_throw.png"];
                        type = SixSenseHelper.Localized("5b5f7a2386f774093f2ed3c4", EStringCase.None);
                        break;
                    case SenseItemType.AmmoPacks:
                        color = Settings.AmmoPacksColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_ammo_boxes.png")) sprite = SixSenseClass.LoadedSprites["icon_ammo_boxes.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b33c", EStringCase.None);
                        break;
                    case SenseItemType.Rounds:
                        color = Settings.RoundsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_ammo_rounds.png")) sprite = SixSenseClass.LoadedSprites["icon_ammo_rounds.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b33b", EStringCase.None);
                        break;
                    case SenseItemType.Drinks:
                        color = Settings.DrinksColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_provisions_drinks.png")) sprite = SixSenseClass.LoadedSprites["icon_provisions_drinks.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b335", EStringCase.None);
                        break;
                    case SenseItemType.Food:
                        color = Settings.FoodColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_provisions_food.png")) sprite = SixSenseClass.LoadedSprites["icon_provisions_food.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b336", EStringCase.None);
                        break;
                    case SenseItemType.Injectors:
                        color = Settings.InjectorsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_medical_injectors.png")) sprite = SixSenseClass.LoadedSprites["icon_medical_injectors.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b33a", EStringCase.None);
                        break;
                    case SenseItemType.InjuryTreatment:
                        color = Settings.InjuryTreatmentColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_medical_injury.png")) sprite = SixSenseClass.LoadedSprites["icon_medical_injury.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b339", EStringCase.None);
                        break;
                    case SenseItemType.Medkits:
                        color = Settings.MedkitsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_medical_medkits.png")) sprite = SixSenseClass.LoadedSprites["icon_medical_medkits.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b338", EStringCase.None);
                        break;
                    case SenseItemType.Pills:
                        color = Settings.PillsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_medical_pills.png")) sprite = SixSenseClass.LoadedSprites["icon_medical_pills.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b337", EStringCase.None);
                        break;
                    case SenseItemType.ElectronicKeys:
                        color = Settings.ElectronicKeysColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_keys_electronic.png")) sprite = SixSenseClass.LoadedSprites["icon_keys_electronic.png"];
                        type = SixSenseHelper.Localized("5c518ed586f774119a772aee", EStringCase.None);
                        break;
                    case SenseItemType.MechanicalKeys:
                        color = Settings.MechanicalKeysColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_keys_mechanic.png")) sprite = SixSenseClass.LoadedSprites["icon_keys_mechanic.png"];
                        type = SixSenseHelper.Localized("5c518ec986f7743b68682ce2", EStringCase.None);
                        break;
                    case SenseItemType.InfoItems:
                        color = Settings.InfoItemsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_info.png")) sprite = SixSenseClass.LoadedSprites["icon_info.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b341", EStringCase.None);
                        break;
                    case SenseItemType.SpecialEquipment:
                        color = Settings.SpecialEquipmentColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_spec.png")) sprite = SixSenseClass.LoadedSprites["icon_spec.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b345", EStringCase.None);
                        break;
                    case SenseItemType.Maps:
                        color = Settings.MapsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_maps.png")) sprite = SixSenseClass.LoadedSprites["icon_maps.png"];
                        type = SixSenseHelper.Localized("5b47574386f77428ca22b343", EStringCase.None);
                        break;
                    case SenseItemType.Money:
                        color = Settings.MoneyColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_money.png")) sprite = SixSenseClass.LoadedSprites["icon_money.png"];
                        type = SixSenseHelper.Localized("5b5f78b786f77447ed5636af", EStringCase.None);
                        break;
                }

                if (observedLootItem.Item.QuestItem) color = Settings.QuestItemsColor.Value;

                if (SixSenseClass.itemsJsonClass != null)
                {
                    if (SixSenseClass.itemsJsonClass.KappaItems != null && SixSenseClass.itemsJsonClass.KappaItems.Contains(observedLootItem.Item.TemplateId)) color = Settings.KappaItemsColor.Value;
                    if (Settings.EnableFlea.Value && !observedLootItem.Item.CanSellOnRagfair && SixSenseClass.itemsJsonClass.NonFleaExclude != null && !SixSenseClass.itemsJsonClass.NonFleaExclude.Contains(observedLootItem.Item.TemplateId)) color = Settings.NonFleaItemsColor.Value;
                    if (SixSenseClass.Player != null && SixSenseClass.Player.Profile != null && SixSenseClass.Player.Profile.WishlistManager != null && SixSenseClass.Player.Profile.WishlistManager.IsInWishlist(observedLootItem.Item.TemplateId, true, out var _)) color = Settings.WishListItemsColor.Value;
                    if (SixSenseClass.itemsJsonClass.RareItems != null && SixSenseClass.itemsJsonClass.RareItems.Contains(observedLootItem.Item.TemplateId)) color = Settings.RareItemsColor.Value;
                }

                if (Settings.UseBackgroundColor.Value) color = SixSenseHelper.ToColor(observedLootItem.Item.BackgroundColor);

                if (spriteRenderer != null)
                {
                    spriteRenderer.sprite = sprite;
                    spriteRenderer.color = new Color(color.r, color.g, color.b, 0f);
                }

                if (light != null)
                {
                    light.color = new Color(color.r, color.g, color.b, 1f);
                    light.intensity = 0f;
                    light.range = Settings.LightRange.Value;
                }

                if (typeText != null)
                {
                    typeText.fontSize = 0.5f;
                    typeText.text = type;
                    typeText.color = new Color(color.r, color.g, color.b, 0f);
                }

                string localizedName = "";
                try { localizedName = SixSenseHelper.Localized(observedLootItem.Item.Name, 0); } catch { }

                bool examined = SixSenseClass.Player != null
                    && SixSenseClass.Player.InventoryController != null
                    && SixSenseClass.Player.InventoryController.Examined(observedLootItem.Item);

                if (!examined || string.IsNullOrEmpty(localizedName))
                {
                    if (nameText != null)
                    {
                        nameText.fontSize = 1f;
                        nameText.text = "<b>???</b>";
                        nameText.color = new Color(Settings.TextColor.Value.r, Settings.TextColor.Value.g, Settings.TextColor.Value.b, 0f);
                    }
                    if (descriptionText != null)
                    {
                        descriptionText.text = "";
                        descriptionText.fontSize = 0.75f;
                        descriptionText.color = new Color(Settings.TextColor.Value.r, Settings.TextColor.Value.g, Settings.TextColor.Value.b, 0f);
                    }
                }
                else
                {
                    if (nameText != null)
                    {
                        nameText.fontSize = 1f;
                        string Name = "<b>" + localizedName + "</b>";
                        if (Name.Count() > 16)
                        {
                            string shortName = "";
                            try { shortName = SixSenseHelper.Localized(observedLootItem.Item.ShortName, 0); } catch { }
                            if (!string.IsNullOrEmpty(shortName)) Name = "<b>" + shortName + "</b>";
                        }
                        if (observedLootItem.Item.StackObjectsCount > 1) Name = Name + " (" + observedLootItem.Item.StackObjectsCount + ")";
                        nameText.text = Name + "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + "<size=50%><voffset=0.5em> " + observedLootItem.Item.Weight + "kg";
                        nameText.color = new Color(Settings.TextColor.Value.r, Settings.TextColor.Value.g, Settings.TextColor.Value.b, 0f);
                    }

                    if (descriptionText != null)
                    {
                        if (observedLootItem.Item.TryGetItemComponent(out FoodDrinkComponent foodDrinkComponent) && ((int)foodDrinkComponent.MaxResource) > 1) descriptionText.text = ((int)foodDrinkComponent.HpPercent) + "/" + ((int)foodDrinkComponent.MaxResource);
                        if (observedLootItem.Item.TryGetItemComponent(out KeyComponent keyComponent))
                        {
                            int maximumNumberOfUsages = keyComponent.Template.MaximumNumberOfUsage;
                            descriptionText.text = (maximumNumberOfUsages - keyComponent.NumberOfUsages) + "/" + maximumNumberOfUsages;
                        }
                        if (observedLootItem.Item.TryGetItemComponent(out MedKitComponent medKitComponent) && medKitComponent.MaxHpResource > 1) descriptionText.text = ((int)medKitComponent.HpResource) + "/" + medKitComponent.MaxHpResource;
                        if (observedLootItem.Item.TryGetItemComponent(out RepairableComponent repairableComponent)) descriptionText.text = ((int)repairableComponent.Durability) + "/" + ((int)repairableComponent.MaxDurability);
                        Magazine magazineClass = observedLootItem.Item as Magazine;
                        if (magazineClass != null) descriptionText.text = magazineClass.Count + "/" + magazineClass.MaxCount;
                        descriptionText.fontSize = 0.75f;
                        descriptionText.color = new Color(Settings.TextColor.Value.r, Settings.TextColor.Value.g, Settings.TextColor.Value.b, 0f);
                    }
                }

                if (Settings.SenseRareSound.Value && SixSenseClass.LoadedAudioClips.ContainsKey("SenseRare.wav") && !Settings.SenseAlwaysOn.Value)
                {
                    var options = new PlayOptions();
                    Singleton<BetterAudio>.Instance.PlayAtPoint(transform.position, SixSenseClass.LoadedAudioClips["SenseRare.wav"], BetterAudio.AudioSourceGroupType.Environment, Settings.AudioRolloff.Value, ref options);
                }
            }
            else if (SixSenseWorld != null)
            {
                SixSenseWorld.CancelSense();
            }
        }

        public override void UpdateIntensity(float Intensity)
        {
            if (spriteRenderer != null) spriteRenderer.color = new Color(color.r, color.g, color.b, color.a * Intensity);
            if (light != null) light.intensity = SixSenseWorld.DisableGlow ? 0 : Settings.LightIntensity.Value * Intensity;
            if (typeText != null) typeText.color = new Color(color.r, color.g, color.b, Intensity);
            if (nameText != null) nameText.color = new Color(Settings.TextColor.Value.r, Settings.TextColor.Value.g, Settings.TextColor.Value.b, Intensity);
            if (descriptionText != null) descriptionText.color = new Color(Settings.TextColor.Value.r, Settings.TextColor.Value.g, Settings.TextColor.Value.b, Intensity);
        }

        public override void RemoveSense()
        {
            if (observedLootItem != null && observedLootItem.ItemOwner != null)
            {
                observedLootItem.ItemOwner.RemoveItemEvent -= new Action<RemoveItemEventArgs>(RemoveLootItem);
            }
        }

        private void RemoveLootItem(RemoveItemEventArgs args)
        {
            if (args.Status != CommandStatus.Succeed) return;
            if (SixSenseWorld != null && SixSenseWorld.Pointer != IntPtr.Zero)
            {
                SixSenseWorld.RemoveSense();
            }
        }
        private void OnDestroy()
        {
            RemoveSense();
        }
    }
}