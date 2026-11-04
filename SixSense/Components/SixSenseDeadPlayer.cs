using SixSense.Enums;
using SixSense.Helpers;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace SixSense.Components
{
    public class SixSenseDeadPlayer : SixSenseConstructor
    {
        public Player DeadPlayer;
        public Corpse corpse;

        public bool emptyDeadPlayer = true;
        public string Name;
        public string RoleName;

        public override void SetSense(Player LocalPlayer)
        {
            DeadPlayer = LocalPlayer;
            if (DeadPlayer != null && DeadPlayer.gameObject.activeSelf)
            {
                try { corpse = DeadPlayer.gameObject.transform.GetComponent<Corpse>(); } catch { corpse = null; }

                emptyDeadPlayer = false;
                SenseItemColor senseItemColor = SenseItemColor.Default;

                if (SixSenseClass.itemsJsonClass != null && SixSenseClass.itemsJsonClass.RareItems != null && SixSenseClass.itemsJsonClass.KappaItems != null && SixSenseClass.itemsJsonClass.NonFleaExclude != null && SixSenseClass.Player != null && SixSenseClass.Player.Profile != null && SixSenseClass.Player.Profile.WishlistManager != null)
                {
                    if (DeadPlayer.Profile != null)
                    {
                        switch (DeadPlayer.Side)
                        {
                            case EPlayerSide.Usec:
                                RoleName = "USEC";
                                Name = DeadPlayer.Profile.Nickname;
                                break;
                            case EPlayerSide.Bear:
                                RoleName = "BEAR";
                                Name = DeadPlayer.Profile.Nickname;
                                break;
                            case EPlayerSide.Savage:
                                RoleName = SixSenseHelper.Localized(DeadPlayer.Profile.Info.Settings.Role.GetScavRoleKey(), EStringCase.Upper);
                                Name = SixSenseHelper.Transliterate(DeadPlayer.Profile.Nickname);
                                break;
                        }
                        foreach (Item item in DeadPlayer.Profile.Inventory.AllRealPlayerItems)
                        {
                            if (item.CurrentAddress != null)
                            {
                                if (item.Parent.Container != null && item.Parent.Container.ParentItem != null && JsonTypes.TypeTable["5448bf274bdc2dfc2f8b456a"].IsAssignableFrom(Il2CppType.From(item.Parent.Container.ParentItem.GetType())))
                                    continue;
                                Slot slot = item.Parent.Container as Slot;
                                if (slot != null)
                                {
                                    if (slot.Name == "Dogtag" || slot.Name == "SecuredContainer" || slot.Name == "Scabbard" || slot.Name == "ArmBand")
                                        continue;
                                }
                            }
                            if (emptyDeadPlayer) emptyDeadPlayer = false;
                            senseItemColor = GetItemColor(item, senseItemColor);
                        }
                    }
                }

                switch (DeadPlayer.Side)
                {
                    case EPlayerSide.Usec:
                        if (SixSenseClass.LoadedSprites.ContainsKey("Usec.png")) sprite = SixSenseClass.LoadedSprites["Usec.png"];
                        break;
                    case EPlayerSide.Bear:
                        if (SixSenseClass.LoadedSprites.ContainsKey("Bear.png")) sprite = SixSenseClass.LoadedSprites["Bear.png"];
                        break;
                    case EPlayerSide.Savage:
                        if (SixSenseClass.LoadedSprites.ContainsKey("icon_kills_big.png")) sprite = SixSenseClass.LoadedSprites["icon_kills_big.png"];
                        break;
                }

                switch (senseItemColor)
                {
                    case SenseItemColor.Default: color = Settings.ObservedLootItemColor.Value; break;
                    case SenseItemColor.Kappa: color = Settings.KappaItemsColor.Value; break;
                    case SenseItemColor.NonFlea: color = Settings.NonFleaItemsColor.Value; break;
                    case SenseItemColor.WishList: color = Settings.WishListItemsColor.Value; break;
                    case SenseItemColor.Rare: color = Settings.RareItemsColor.Value; break;
                }

                if (spriteRenderer != null) { spriteRenderer.sprite = sprite; spriteRenderer.color = new Color(color.r, color.g, color.b, 0f); }
                if (light != null) { light.color = new Color(color.r, color.g, color.b, 1f); light.intensity = 0f; light.range = Settings.LightRange.Value; }
                if (typeText != null) { typeText.fontSize = 0.5f; typeText.text = RoleName; typeText.color = new Color(color.r, color.g, color.b, 0f); }
                if (nameText != null) { nameText.fontSize = 1f; nameText.text = "<b>" + Name + "</b>"; nameText.color = new Color(textColor.r, textColor.g, textColor.b, 0f); }
                if (descriptionText != null) { descriptionText.fontSize = 0.75f; descriptionText.text = ""; descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, 0f); }
            }
            else if (SixSenseWorld != null)
            {
                SixSenseWorld.CancelSense();
            }
        }

        public override void UpdateSense()
        {
            if (DeadPlayer != null && DeadPlayer.gameObject.activeSelf)
            {
                // пусто
            }
            else if (SixSenseWorld != null)
            {
                SixSenseWorld.CancelSense();
            }
        }

        public override void UpdateIntensity(float Intensity)
        {
            if (spriteRenderer != null) spriteRenderer.color = new Color(color.r, color.g, color.b, color.a * Intensity);
            if (light != null)
            {
                if (SixSenseWorld != null && SixSenseWorld.DisableGlow) light.intensity = 0;
                else light.intensity = Settings.LightIntensity.Value * Intensity;
            }
            if (typeText != null) typeText.color = new Color(color.r, color.g, color.b, Intensity);
            if (nameText != null) nameText.color = new Color(textColor.r, textColor.g, textColor.b, Intensity);
            if (descriptionText != null) descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, Intensity);
        }

        public override void UpdateSenseLocation()
        {
            if (corpse != null && corpse.TrackableTransform != null && gameObject.transform.parent != null)
            {
                gameObject.transform.parent.position = corpse.TrackableTransform.position + (Vector3.up * 3f * Settings.VerticalOffset.Value);
            }
        }

        public override void RemoveSense() { }
    }
}