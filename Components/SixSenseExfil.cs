using SixSense.Helpers;
using EFT;
using EFT.Interactive;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SixSense.Components
{
    public class SixSenseExfil : MonoBehaviour
    {
        public ExfiltrationPoint exfiltrationPoint;
        public Color color = Color.green;
        public Color textColor = Settings.TextColor.Value;
        private Color outlineColor = Color.black;

        public UnityEngine.UI.Image image;
        public Sprite sprite;
        public Light light;
        public GameObject textGameObject;
        public TextMeshPro typeText;
        public TextMeshPro nameText;
        public TextMeshPro descriptionText;
        public TextMeshPro distanceText;

        public float Delay;
        public float LifeSpan;
        private bool disableGlow;
        private bool updateIntensity = false;
        private bool starting = true;
        private float lastDrawUpdateTime = 0f;
        public float Intensity = 0f;

        public void Start()
        {
            if (SixSenseClass.Player == null || SixSenseClass.Player.NightVisionObserver == null) return;
            disableGlow = SixSenseHelper.IsNightVisionActive(SixSenseClass.Player);
            SixSenseClass.Player.NightVisionObserver.Changed.Subscribe(new Action(NVGChanged));
        }

        public void SetSense(ExfiltrationPoint ExfiltrationPoint)
        {
            exfiltrationPoint = ExfiltrationPoint;
            gameObject.transform.position = exfiltrationPoint.transform.position + (Vector3.up * Settings.ExfilVerticalOffset.Value);
            gameObject.transform.localScale = new Vector3(-50, 50, 50);
        }

        public void Construct()
        {
            GameObject spriteGameObject = new GameObject("Sprite");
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

            spriteRectTransform.localScale = Vector3.one * 0.0015f;

            light = spriteGameObject.AddComponent<Light>();
            light.color = new Color(color.r, color.g, color.b, 1f);
            light.shadows = LightShadows.None;
            light.intensity = 0f;
            light.range = Settings.ExfilLightRange.Value;

            textGameObject = new GameObject("Text");
            textGameObject.transform.SetParent(gameObject.transform, false);
            textGameObject.transform.localScale = Vector3.one * 0.025f;
            RectTransform textRectTransform = textGameObject.AddComponent<RectTransform>();
            float iconWidth = spriteRectTransform.rect.width * spriteRectTransform.localScale.x;
            float offsetX = (iconWidth * 0.5f) + 0.025f;
            textRectTransform.localPosition = new Vector3(offsetX, 0, 0);
            textRectTransform.pivot = new Vector2(0, 0.5f);

            VerticalLayoutGroup verticalLayoutGroup = textGameObject.AddComponent<VerticalLayoutGroup>();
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
            typeText.autoSizeTextContainer = true;
            typeText.fontSize = 0.5f;
            typeText.text = "Type";
            typeText.color = new Color(color.r, color.g, color.b, 0f);
            SixSenseHelper.SetTextOutline(typeText, 0.08f, outlineColor);

            GameObject nameTextGameObject = new GameObject("Name");
            nameTextGameObject.transform.SetParent(textGameObject.transform, false);
            nameText = nameTextGameObject.AddComponent<TextMeshPro>();
            nameText.autoSizeTextContainer = true;
            nameText.fontSize = 1f;
            nameText.text = "Name";
            nameText.color = new Color(textColor.r, textColor.g, textColor.b, 0f);
            SixSenseHelper.SetTextOutline(nameText, 0.125f, outlineColor);

            GameObject descriptionTextGameObject = new GameObject("Description");
            descriptionTextGameObject.transform.SetParent(textGameObject.transform, false);
            descriptionText = descriptionTextGameObject.AddComponent<TextMeshPro>();
            descriptionText.autoSizeTextContainer = true;
            descriptionText.fontSize = 0.75f;
            descriptionText.text = "";
            descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, 0f);
            SixSenseHelper.SetTextOutline(descriptionText, 0.1f, outlineColor);

            GameObject distanceTextGameObject = new GameObject("Distance");
            distanceTextGameObject.transform.SetParent(gameObject.transform, false);
            distanceTextGameObject.transform.localPosition = new Vector3(0, -0.13f, 0);
            distanceText = distanceTextGameObject.AddComponent<TextMeshPro>();
            distanceText.alignment = TextAlignmentOptions.Center;
            distanceText.autoSizeTextContainer = true;
            distanceText.fontSize = 0.75f;
            distanceText.text = "Distance";
            distanceText.color = new Color(color.r, color.g, color.b, 0f);
            SixSenseHelper.SetTextOutline(distanceText, 0.1f, outlineColor);

            enabled = false;
            gameObject.SetActive(false);

            var defaultFont = TMP_Settings.defaultFontAsset;
            if (defaultFont == null)
            {
                defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            }
            typeText.font = defaultFont;
            nameText.font = defaultFont;
            descriptionText.font = defaultFont;
            distanceText.font = defaultFont;
        }

        public void ShowSense()
        {
            color = Color.green;
            textColor = Settings.TextColor.Value;

            if (exfiltrationPoint != null && exfiltrationPoint.gameObject.activeSelf && SixSenseClass.Player != null && exfiltrationPoint.InfiltrationMatch(SixSenseClass.Player))
            {
                sprite = SixSenseClass.LoadedSprites.ContainsKey("Exfil.png") ? SixSenseClass.LoadedSprites["Exfil.png"] : null;
                bool Unmet = false;
                foreach (var _ in exfiltrationPoint.UnmetRequirements(SixSenseClass.Player))
                {
                    Unmet = true;
                    break;
                }
                color = Unmet ? Settings.ExfilUnmetColor.Value : Settings.ExfilColor.Value;

                if (image != null) { image.sprite = sprite; image.color = new Color(color.r, color.g, color.b, 0f); }
                if (light != null) { light.color = new Color(color.r, color.g, color.b, 1f); light.intensity = 0f; light.range = Settings.ExfilLightRange.Value; }
                if (typeText != null) { typeText.fontSize = 0.5f; typeText.text = SixSenseHelper.Localized("exfil", EStringCase.None); typeText.color = new Color(color.r, color.g, color.b, 0f); }
                if (nameText != null) { nameText.fontSize = 1f; nameText.text = "<b>" + SixSenseHelper.Localized(exfiltrationPoint.Settings.Name, 0) + "</b><color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + "<size=50%><voffset=0.5em> " + exfiltrationPoint.Settings.ExfiltrationTime + "s"; nameText.color = new Color(textColor.r, textColor.g, textColor.b, 0f); }
                if (descriptionText != null) { descriptionText.fontSize = 0.75f; string tips = ""; if (Unmet) { foreach (string tip in exfiltrationPoint.GetTips(SixSenseClass.Player.ProfileId)) { tips = tips + tip + "\n"; } } descriptionText.overrideColorTags = true; descriptionText.text = tips; descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, 0f); }
                if (distanceText != null) { distanceText.fontSize = 0.5f; if (Camera.main != null) distanceText.text = (int)Vector3.Distance(transform.position, Camera.main.transform.position) + "m"; distanceText.color = new Color(color.r, color.g, color.b, 0f); }

                gameObject.SetActive(true);
                enabled = true;
                LifeSpan = 0f;
                starting = true;
                Intensity = 0f;
                updateIntensity = true;
            }
            if (exfiltrationPoint == null) { SixSenseClass.SenseExfils.Remove(this); Destroy(gameObject); }
        }

        public void UpdateSense()
        {
            if (exfiltrationPoint != null && exfiltrationPoint.gameObject.activeSelf && SixSenseClass.Player != null && exfiltrationPoint.InfiltrationMatch(SixSenseClass.Player))
            {
                sprite = SixSenseClass.LoadedSprites.ContainsKey("Exfil.png") ? SixSenseClass.LoadedSprites["Exfil.png"] : null;
                bool Unmet = false;
                foreach (var _ in exfiltrationPoint.UnmetRequirements(SixSenseClass.Player))
                {
                    Unmet = true;
                    break;
                }
                color = Unmet ? Settings.ExfilUnmetColor.Value : Settings.ExfilColor.Value;

                if (image != null) { image.sprite = sprite; image.color = new Color(color.r, color.g, color.b, color.a); }
                if (light != null) { light.color = new Color(color.r, color.g, color.b, 1f); light.range = Settings.ExfilLightRange.Value; }
                if (typeText != null) { typeText.fontSize = 0.5f; typeText.text = SixSenseHelper.Localized("exfil", EStringCase.None); typeText.color = new Color(color.r, color.g, color.b, color.a); }
                if (nameText != null) { nameText.fontSize = 1f; nameText.text = "<b>" + SixSenseHelper.Localized(exfiltrationPoint.Settings.Name, 0) + "</b><color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + "<size=50%><voffset=0.5em> " + exfiltrationPoint.Settings.ExfiltrationTime + "s"; nameText.color = new Color(textColor.r, textColor.g, textColor.b, textColor.a); }
                if (descriptionText != null) { descriptionText.fontSize = 0.75f; string tips = ""; if (Unmet) { foreach (string tip in exfiltrationPoint.GetTips(SixSenseClass.Player.ProfileId)) { tips = tips + tip + "\n"; } } descriptionText.overrideColorTags = true; descriptionText.text = tips; descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, textColor.a); }
                if (distanceText != null) { distanceText.fontSize = 0.5f; if (Camera.main != null) distanceText.text = (int)Vector3.Distance(transform.position, Camera.main.transform.position) + "m"; distanceText.color = new Color(color.r, color.g, color.b, color.a); }
            }
            if (exfiltrationPoint == null) { SixSenseClass.SenseExfils.Remove(this); Destroy(gameObject); }
        }

        public void Update()
        {
            if (updateIntensity)
            {
                if (starting)
                {
                    Intensity += Settings.IntensitySpeed.Value * Time.deltaTime;
                    if (Intensity >= 1f) { updateIntensity = false; starting = false; }
                }
                else
                {
                    Intensity -= Settings.IntensitySpeed.Value * Time.deltaTime;
                    if (Intensity <= 0f) { starting = true; updateIntensity = false; enabled = false; gameObject.SetActive(false); return; }
                }
                UpdateIntensity(Intensity);
            }
            else if (!starting)
            {
                LifeSpan += Time.deltaTime;
                if (LifeSpan > Settings.ExfilDuration.Value) updateIntensity = true;
            }

            lastDrawUpdateTime += Time.deltaTime;
            if (Camera.main != null)
            {
                transform.LookAt(new Vector3(Camera.main.transform.position.x, transform.position.y, Camera.main.transform.position.z));
                if (lastDrawUpdateTime >= 1.0f && distanceText != null) { lastDrawUpdateTime = 0f; distanceText.text = (int)Vector3.Distance(transform.position, Camera.main.transform.position) + "m"; }
            }
        }

        private void UpdateIntensity(float Intensity)
        {
            if (image != null) image.color = new Color(color.r, color.g, color.b, color.a * Intensity);
            if (light != null) light.intensity = disableGlow ? 0 : Intensity * Settings.ExfilLightIntensity.Value;
            if (typeText != null) typeText.color = new Color(color.r, color.g, color.b, Intensity);
            if (nameText != null) nameText.color = new Color(textColor.r, textColor.g, textColor.b, Intensity);
            if (descriptionText != null) descriptionText.color = new Color(textColor.r, textColor.g, textColor.b, Intensity);
            if (distanceText != null) distanceText.color = new Color(color.r, color.g, color.b, Intensity);
        }

        private void NVGChanged()
        {
            disableGlow = SixSenseHelper.IsNightVisionActive(SixSenseClass.Player);
            if (!starting) UpdateIntensity(Intensity);
        }
    }
}