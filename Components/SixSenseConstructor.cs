using SixSense.Enums;
using SixSense.Helpers;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SixSense.Components
{
    public class SixSenseConstructor : MonoBehaviour
    {
        public SixSenseWorld SixSenseWorld;
        public Color color = Settings.ObservedLootItemColor.Value;
        public Color textColor = Settings.TextColor.Value;
        private Color outlineColor = Color.black;

        public UnityEngine.UI.Image image;
        public Sprite sprite;
        public Light light;
        public GameObject textGameObject;
        public TextMeshPro typeText;
        public TextMeshPro nameText;
        public TextMeshPro descriptionText;

        public GameObject spriteGameObject;

        virtual public void Construct()
        {
            SixSensePlugin.LogSource.LogDebug($"[SixSense] Construct() для {gameObject.name}");
            spriteGameObject = new GameObject("Sprite");
            spriteGameObject.transform.SetParent(gameObject.transform, false);
            RectTransform spriteRectTransform = spriteGameObject.AddComponent<RectTransform>();

            var canvas = spriteGameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;

            spriteGameObject.AddComponent<CanvasRenderer>();

            image = spriteGameObject.AddComponent<UnityEngine.UI.Image>();
            image.sprite = sprite;
            image.color = new Color(color.r, color.g, color.b, 0f);

            if (sprite != null)
                spriteRectTransform.sizeDelta = new Vector2(sprite.rect.width, sprite.rect.height);
            else
                spriteRectTransform.sizeDelta = new Vector2(100, 100);

            spriteRectTransform.localScale = Vector3.one * 0.002f;

            SixSensePlugin.LogSource.LogDebug($"[SixSense] Спрайт: {(sprite == null ? "NULL" : sprite.name)}");

            light = spriteGameObject.AddComponent<Light>();
            light.color = new Color(color.r, color.g, color.b, 1f);
            light.shadows = Settings.LightShadows.Value ? LightShadows.Hard : LightShadows.None;
            light.intensity = 0f;
            light.range = Settings.LightRange.Value;

            if (Settings.Enabled.Value != EnableSense.OnText) return;

            TMP_FontAsset defaultFont = TMP_Settings.defaultFontAsset;
            if (defaultFont == null) defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (defaultFont == null)
            {
                try
                {
                    var fallbacks = TMP_Settings.fallbackFontAssets;
                    if (fallbacks != null && fallbacks.Count > 0) defaultFont = fallbacks[0];
                }
                catch { }
            }

            textGameObject = new GameObject("Text");
            textGameObject.transform.SetParent(gameObject.transform, false);
            textGameObject.transform.localScale = Vector3.one * 0.5f;
            RectTransform textRectTransform = textGameObject.AddComponent<RectTransform>();
            textRectTransform.pivot = new Vector2(0, 0.5f);

            VerticalLayoutGroup verticalLayoutGroup = textGameObject.AddComponent<VerticalLayoutGroup>();
            verticalLayoutGroup.childAlignment = TextAnchor.MiddleLeft;
            verticalLayoutGroup.spacing = -0.02f;
            verticalLayoutGroup.childForceExpandHeight = false;
            verticalLayoutGroup.childForceExpandWidth = false;
            verticalLayoutGroup.childControlHeight = true;
            verticalLayoutGroup.childControlWidth = true;

            ContentSizeFitter contentSizeFitter = textGameObject.AddComponent<ContentSizeFitter>();
            contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            GameObject typeTextGameObject = new GameObject("Type");
            typeTextGameObject.transform.SetParent(textGameObject.transform, false);
            typeText = typeTextGameObject.AddComponent<TextMeshPro>();
            if (defaultFont != null) typeText.font = defaultFont;
            typeText.alignment = TextAlignmentOptions.Left;
            typeText.autoSizeTextContainer = true;
            typeText.fontSize = 0.5f;
            typeText.text = "Type";
            typeText.color = new Color(color.r, color.g, color.b, 0f);
            SixSenseHelper.SetTextOutline(typeText, 0.08f, outlineColor);

            GameObject nameTextGameObject = new GameObject("Name");
            nameTextGameObject.transform.SetParent(textGameObject.transform, false);
            nameText = nameTextGameObject.AddComponent<TextMeshPro>();
            if (defaultFont != null) nameText.font = defaultFont;
            nameText.alignment = TextAlignmentOptions.Left;
            nameText.autoSizeTextContainer = true;
            nameText.fontSize = 1f;
            nameText.text = "Name";
            nameText.color = new Color(textColor.r, textColor.g, textColor.b, 0f);
            SixSenseHelper.SetTextOutline(nameText, 0.125f, outlineColor);

            GameObject descriptionTextGameObject = new GameObject("Description");
            descriptionTextGameObject.transform.SetParent(textGameObject.transform, false);
            descriptionText = descriptionTextGameObject.AddComponent<TextMeshPro>();
            if (defaultFont != null) descriptionText.font = defaultFont;
            descriptionText.alignment = TextAlignmentOptions.Left;
            descriptionText.autoSizeTextContainer = true;
            descriptionText.fontSize = 0.75f;
            descriptionText.text = "";
            descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, 0f);
            SixSenseHelper.SetTextOutline(descriptionText, 0.1f, outlineColor);
        }

        public void UpdateVisuals()
        {
            if (spriteGameObject != null)
                spriteGameObject.transform.localScale = Vector3.one * 0.002f;

            if (textGameObject != null && textGameObject.Pointer != IntPtr.Zero)
            {
                var textRect = textGameObject.transform.TryCast<RectTransform>();
                var spriteRect = spriteGameObject.transform.TryCast<RectTransform>();

                if (textRect != null && spriteRect != null)
                {
                    float iconWidth = spriteRect.rect.width * spriteRect.localScale.x;
                    float offsetX = (iconWidth * 0.5f) + 0.025f;
                    textRect.localPosition = new Vector3(offsetX, 0, 0);
                }
            }

            Color tc = Settings.TextColor.Value;
            if (nameText != null) nameText.color = new Color(tc.r, tc.g, tc.b, nameText.color.a);
            if (descriptionText != null) descriptionText.color = new Color(tc.r, tc.g, tc.b, descriptionText.color.a);
        }

        protected SenseItemColor GetItemColor(Item item, SenseItemColor currentColor)
        {
            SenseItemColor senseItemColor = currentColor;
            if (senseItemColor == SenseItemColor.Rare || (SixSenseClass.itemsJsonClass?.RareItems != null && SixSenseClass.itemsJsonClass.RareItems.Contains(item.TemplateId))) return SenseItemColor.Rare;
            else if (senseItemColor == SenseItemColor.WishList || (SixSenseClass.Player?.Profile?.WishlistManager != null && SixSenseClass.Player.Profile.WishlistManager.IsInWishlist(item.TemplateId, true, out var _))) return SenseItemColor.WishList;
            else if (senseItemColor == SenseItemColor.NonFlea || (item.Template != null && !item.Template.CanSellOnRagfair && SixSenseClass.itemsJsonClass?.NonFleaExclude != null && !SixSenseClass.itemsJsonClass.NonFleaExclude.Contains(item.TemplateId)))
            {
                if (!Settings.FleaIncludeAmmo.Value && JsonTypes.TypeTable["5485a8684bdc2da71d8b4567"].IsAssignableFrom(Il2CppType.From(item.GetType()))) return senseItemColor;
                else if (Settings.EnableFlea.Value) return SenseItemColor.NonFlea;
            }
            else if (senseItemColor == SenseItemColor.Kappa || (SixSenseClass.itemsJsonClass?.KappaItems != null && SixSenseClass.itemsJsonClass.KappaItems.Contains(item.TemplateId) && senseItemColor == SenseItemColor.Default)) return SenseItemColor.Kappa;
            return senseItemColor;
        }

        virtual public void SetSense(ObservedLootItem observedLootItem) { }
        virtual public void SetSense(LootableContainer lootableContainer) { }
        virtual public void SetSense(Player DeadPlayer) { }
        virtual public void SetSense(ExfiltrationPoint ExfiltrationPoint) { }
        virtual public void UpdateSense() { }
        virtual public void UpdateSenseLocation() { }
        virtual public void UpdateIntensity(float Intensity) { }
        virtual public void RemoveSense() { }
    }
}