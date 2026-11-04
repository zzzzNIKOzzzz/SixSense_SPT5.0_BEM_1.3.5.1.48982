using SixSense.Enums;
using SixSense.Helpers;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using System.Linq;
using UnityEngine;

namespace SixSense.Components
{
    public class SixSenseContainer : SixSenseConstructor
    {
        public LootableContainer lootableContainer;
        public bool emptyLootableContainer = false;
        public int itemCount = 0;
        public string ContainerId;
        public bool Drawer;

        public override void SetSense(LootableContainer LootableContainer)
        {
            lootableContainer = LootableContainer;
            if (lootableContainer != null && lootableContainer.gameObject.activeSelf)
            {
                Drawer = SixSenseWorld.SenseWorldType == SenseWorldType.Drawer;
                emptyLootableContainer = false;
                itemCount = 0;
                ContainerId = lootableContainer.Id;

                SenseItemColor senseItemColor = SenseItemColor.Default;
                
                if (lootableContainer.ItemOwner != null && lootableContainer.ItemOwner.RootItem != null)
                {
                    var rootItem = lootableContainer.ItemOwner.RootItem;
                    var allItems = rootItem.GetAllItems();
                    foreach (var item in allItems)
                    {
                        if (item == rootItem) continue;
                        itemCount++;
                        if (SixSenseClass.itemsJsonClass != null && SixSenseClass.Player?.Profile?.WishlistManager != null)
                        {
                            senseItemColor = GetItemColor(item, senseItemColor);
                        }
                    }
                }

                if (itemCount == 0)
                {
                    SixSenseWorld.CancelSense();
                    return;
                }

                if (SixSenseClass.LoadedSprites.ContainsKey("LootableContainer.png"))
                {
                    sprite = SixSenseClass.LoadedSprites["LootableContainer.png"];
                }
                switch (senseItemColor)
                {
                    case SenseItemColor.Default: color = Settings.ObservedLootItemColor.Value; break;
                    case SenseItemColor.Kappa: color = Settings.KappaItemsColor.Value; break;
                    case SenseItemColor.NonFlea:
                        color = Settings.NonFleaItemsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter.png")) sprite = SixSenseClass.LoadedSprites["icon_barter.png"];
                        break;
                    case SenseItemColor.WishList:
                        color = Settings.WishListItemsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_fav_checked.png")) sprite = SixSenseClass.LoadedSprites["icon_fav_checked.png"];
                        break;
                    case SenseItemColor.Rare: color = Settings.RareItemsColor.Value; break;
                }

                if (spriteRenderer != null) { spriteRenderer.sprite = sprite; spriteRenderer.color = new Color(color.r, color.g, color.b, 0f); }
                if (light != null) { light.color = new Color(color.r, color.g, color.b, 1f); light.intensity = 0f; light.range = Settings.LightRange.Value; }

                if (typeText != null) { typeText.fontSize = 0.5f; typeText.text = SixSenseHelper.Localized("container", EStringCase.None); typeText.color = new Color(color.r, color.g, color.b, 0f); }
                if (nameText != null) { nameText.fontSize = 1f; nameText.text = "<b>" + lootableContainer.ItemOwner.ContainerName + "</b>"; nameText.color = new Color(textColor.r, textColor.g, textColor.b, 0f); }
                
                if (descriptionText != null)
                {
                    descriptionText.fontSize = 0.75f;
                    descriptionText.text = Settings.ContainerLootcount.Value ? SixSenseHelper.Localized("loot", EStringCase.None) + " " + itemCount : "";
                    descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, 0f);
                }
            }
            else if (SixSenseWorld != null)
            {
                SixSenseWorld.CancelSense();
            }
        }

        public override void UpdateSense()
        {
            if (lootableContainer != null && lootableContainer.gameObject.activeSelf)
            {
                emptyLootableContainer = false;
                itemCount = 0;
                ContainerId = lootableContainer.Id;

                SenseItemColor senseItemColor = SenseItemColor.Default;
                if (lootableContainer.ItemOwner != null && lootableContainer.ItemOwner.RootItem != null)
                {
                    var rootItem = lootableContainer.ItemOwner.RootItem;
                    var allItems = rootItem.GetAllItems();
                    foreach (var item in allItems)
                    {
                        if (item == rootItem) continue;
                        itemCount++;
                        if (SixSenseClass.itemsJsonClass != null && SixSenseClass.Player?.Profile?.WishlistManager != null)
                        {
                            senseItemColor = GetItemColor(item, senseItemColor);
                        }
                    }
                }
                if (itemCount == 0)
                {
                    SixSenseWorld.CancelSense();
                    return;
                }

                if (SixSenseClass.LoadedSprites.ContainsKey("LootableContainer.png")) sprite = SixSenseClass.LoadedSprites["LootableContainer.png"];
                switch (senseItemColor)
                {
                    case SenseItemColor.Default: color = Settings.ObservedLootItemColor.Value; break;
                    case SenseItemColor.Kappa: color = Settings.KappaItemsColor.Value; break;
                    case SenseItemColor.NonFlea:
                        color = Settings.NonFleaItemsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_barter.png")) sprite = SixSenseClass.LoadedSprites["icon_barter.png"];
                        break;
                    case SenseItemColor.WishList:
                        color = Settings.WishListItemsColor.Value;
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_fav_checked.png")) sprite = SixSenseClass.LoadedSprites["icon_fav_checked.png"];
                        break;
                    case SenseItemColor.Rare: color = Settings.RareItemsColor.Value; break;
                }

                if (spriteRenderer != null) { spriteRenderer.sprite = sprite; spriteRenderer.color = new Color(color.r, color.g, color.b, spriteRenderer.color.a); }
                if (light != null) { light.color = new Color(color.r, color.g, color.b, 1f); light.range = Settings.LightRange.Value; }
                if (typeText != null) { typeText.fontSize = 0.5f; typeText.color = new Color(color.r, color.g, color.b, typeText.color.a); }
                if (nameText != null) { nameText.fontSize = 1f; nameText.color = new Color(textColor.r, textColor.g, textColor.b, nameText.color.a); }
                if (descriptionText != null)
                {
                    descriptionText.fontSize = 0.75f;
                    descriptionText.text = Settings.ContainerLootcount.Value ? SixSenseHelper.Localized("loot", EStringCase.None) + " " + itemCount : "";
                    descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, descriptionText.color.a);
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
            if (light != null) light.intensity = SixSenseWorld.DisableGlow ? 0 : Settings.LightIntensity.Value * Intensity * (Drawer ? 0.25f : 1f);
            if (typeText != null) typeText.color = new Color(color.r, color.g, color.b, Intensity);
            if (nameText != null) nameText.color = new Color(textColor.r, textColor.g, textColor.b, Intensity);
            if (descriptionText != null) descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, Intensity);
        }

        public override void RemoveSense() { }
    }
}