using EFT;
using EFT.InventoryLogic;
using JsonType;
using TMPro;
using UnityEngine;

namespace SixSense.Helpers
{
    public class SixSenseHelper
    {
        public static void Init() { }

        public static string Localized(string id, EStringCase @case)
            => LocalizationExtensions.Localized(id, @case);

        public static string Transliterate(string text)
            => Transliteration.Transliterate(text);

        public static Color ToColor(TaxonomyColor taxonomyColor)
            => TaxonomyColorExtension.ToColor(taxonomyColor);

        public static bool IsNightVisionActive(Player player)
        {
            if (player == null) return false;
            NightVisionComponent nvComponent = player.NightVisionObserver?.Component;
            if (nvComponent != null && nvComponent.Togglable.On)
            {
                return true;
            }
            return false;
        }

        public static void SetTextOutline(TextMeshPro textMeshPro, float outlineWidth, Color outlineColor)
        {
            if (textMeshPro == null) return;
            if (textMeshPro.font == null) return;

            Material fontMaterial = textMeshPro.fontMaterial;
            if (fontMaterial == null) return;

            fontMaterial.EnableKeyword("OUTLINE_ON");
            fontMaterial.SetFloat("_OutlineWidth", outlineWidth);
            fontMaterial.SetColor("_OutlineColor", outlineColor);
            textMeshPro.UpdateMeshPadding();
        }
    }
}