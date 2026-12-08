using SixSense.Enums;
using SixSense.Helpers;
using EFT;
using EFT.Interactive;
using System;
using UnityEngine;

namespace SixSense.Components
{
    public class SixSenseWorld : MonoBehaviour
    {
        public bool Lazy = true;
        public SenseWorldType SenseWorldType = SenseWorldType.Item;
        public GameObject OwnerGameObject;
        public Collider OwnerCollider;
        public Player SenseDeadPlayer;
        public int Id;
        public float Delay;
        public float LifeSpan;
        public bool Waiting = false;
        public bool UpdateIntensity = false;
        public bool Starting = true;
        public float Intensity = 0f;
        public bool DisableGlow = false;

        private GameObject SixSenseConstructorGameObject;
        private SixSenseConstructor SixSenseConstructor;
        private float _waitTimer;
        private bool _waitInProgress;

        public void Start()
        {
            try
            {
                if (SixSenseClass.Player == null || SixSenseClass.Player.Pointer == IntPtr.Zero)
                {
                    RemoveSense();
                    return;
                }

                try { DisableGlow = SixSenseHelper.IsNightVisionActive(SixSenseClass.Player); }
                catch { DisableGlow = false; }

                try { SixSenseClass.Player.NightVisionObserver.Changed.Subscribe(new Action(NVGChanged)); }
                catch { }

                BeginWaitAndStart();
            }
            catch (Exception ex)
            {
                SixSensePlugin.LogSource.LogError($"[SixSense] W.Start CRASHED id={Id}: {ex}");
                RemoveSense();
            }
        }

        private void BeginWaitAndStart()
        {
            try
            {
                _waitTimer = Delay;
                if (float.IsNaN(_waitTimer) || float.IsInfinity(_waitTimer) || _waitTimer < 0f) _waitTimer = 0f;
                _waitInProgress = true;
                Waiting = true;
                enabled = true;
            }
            catch (Exception ex)
            {
                SixSensePlugin.LogSource.LogError($"[SixSense] W.BeginWaitAndStart CRASHED id={Id}: {ex}");
            }
        }

        private void DoStartOrUpdate()
        {
            if (OwnerGameObject == null || OwnerGameObject.Pointer == IntPtr.Zero)
            {
                RemoveSense();
                return;
            }

            bool isActive = false;
            try { isActive = OwnerGameObject.activeSelf; } catch { isActive = false; }
            if (!isActive)
            {
                RemoveSense();
                return;
            }

            if (Starting)
            {
                try { transform.position = OwnerGameObject.transform.position; }
                catch { RemoveSense(); return; }

                if (HeightCheck()) { RemoveSense(); return; }

                enabled = true;
                UpdateIntensity = true;

                SixSenseConstructorGameObject = new GameObject("Constructor");
                SixSenseConstructorGameObject.transform.SetParent(gameObject.transform, false);
                SixSenseConstructorGameObject.transform.localScale = Vector3.one * Settings.Size.Value;

                if (Lazy)
                {
                    ObservedLootItem observedLootItem = OwnerGameObject.GetComponent<ObservedLootItem>()
                        ?? OwnerGameObject.GetComponentInChildren<ObservedLootItem>()
                        ?? OwnerGameObject.GetComponentInParent<ObservedLootItem>();

                    if (observedLootItem != null)
                    {
                        if (!Settings.EnableLooseLoot.Value) { RemoveSense(); return; }
                        SenseWorldType = SenseWorldType.Item;
                        SixSenseConstructor = SixSenseConstructorGameObject.AddComponent<SixSenseItem>();
                        SixSenseConstructor.SixSenseWorld = this;
                        SixSenseConstructor.Construct();
                        SixSensePlugin.LogSource.LogDebug($"[SixSense] Construct вызван для {SenseWorldType}");
                        SixSenseConstructor.SetSense(observedLootItem);
                    }
                    else
                    {
                        LootableContainer lootableContainer = OwnerGameObject.GetComponent<LootableContainer>()
                            ?? OwnerGameObject.GetComponentInChildren<LootableContainer>()
                            ?? OwnerGameObject.GetComponentInParent<LootableContainer>();

                        if (lootableContainer != null)
                        {
                            if (!Settings.EnableContainers.Value) { RemoveSense(); return; }

                            if (lootableContainer.Template == "578f87b7245977356274f2cd")
                            {
                                SenseWorldType = SenseWorldType.Drawer;
                                SixSenseConstructorGameObject.transform.localPosition = new Vector3(-0.08f, 0.05f, 0);
                                SixSenseConstructorGameObject.transform.localRotation = Quaternion.Euler(90, 0, 0);
                            }
                            else SenseWorldType = SenseWorldType.Container;

                            SixSenseConstructor = SixSenseConstructorGameObject.AddComponent<SixSenseContainer>();
                            SixSenseConstructor.SixSenseWorld = this;
                            SixSenseConstructor.Construct();
                            SixSensePlugin.LogSource.LogDebug($"[SixSense] Construct вызван для {SenseWorldType}");
                            SixSenseConstructor.SetSense(lootableContainer);
                        }
                        else
                        {
                            RemoveSense();
                            return;
                        }
                    }
                }
                else if (SenseWorldType == SenseWorldType.Deadbody)
                {
                    if (!Settings.EnableBodies.Value) { RemoveSense(); return; }
                    if (SenseDeadPlayer == null || SenseDeadPlayer.Pointer == IntPtr.Zero)
                    {
                        RemoveSense();
                        return;
                    }
                    SixSenseConstructor = SixSenseConstructorGameObject.AddComponent<SixSenseDeadPlayer>();
                    SixSenseConstructor.SixSenseWorld = this;
                    SixSenseConstructor.Construct();
                    SixSenseConstructor.SetSense(SenseDeadPlayer);
                }
                else
                {
                    RemoveSense();
                    return;
                }

                try
                {
                    if (OwnerCollider != null && OwnerCollider.Pointer != IntPtr.Zero)
                    {
                        switch (SenseWorldType)
                        {
                            case SenseWorldType.Item:
                            case SenseWorldType.Container:
                                gameObject.transform.position = OwnerGameObject.transform.position + Vector3.up * Settings.VerticalOffset.Value;
                                break;
                            case SenseWorldType.Drawer:
                                BoxCollider box = OwnerCollider.TryCast<BoxCollider>();
                                if (box != null)
                                {
                                    gameObject.transform.position = OwnerCollider.transform.TransformPoint(box.center);
                                    gameObject.transform.rotation = OwnerCollider.transform.rotation;
                                }
                                break;
                            case SenseWorldType.Deadbody:
                                if (SixSenseConstructor != null) SixSenseConstructor.UpdateSenseLocation();
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    SixSensePlugin.LogSource.LogError($"[SixSense] Positioning error: {ex}");
                    RemoveSense();
                    return;
                }
            }
            else
            {
                LifeSpan = 0f;
                if (HeightCheck()) { RemoveSense(); return; }
                if (SixSenseConstructor != null) SixSenseConstructor.UpdateSense();
            }
        }

        public void RestartSense()
        {
            LifeSpan = 0f;
            if (_waitInProgress) return;
            if (!Starting && UpdateIntensity) Starting = true;
        }

        public bool HeightCheck()
        {
            if (SixSenseClass.Player == null || SixSenseClass.Player.Pointer == IntPtr.Zero || SixSenseClass.Player.Transform == null) return true;
            float playerY; try { playerY = SixSenseClass.Player.Transform.position.y; } catch { return true; }

            float objectY;
            try
            {
                if (OwnerGameObject != null && OwnerGameObject.Pointer != IntPtr.Zero) objectY = OwnerGameObject.transform.position.y;
                else objectY = transform.position.y;
            }
            catch { return true; }

            bool failed = false;
            switch (SenseWorldType)
            {
                case SenseWorldType.Deadbody:
                    failed = (objectY > playerY + Settings.MaxHeight.Value);
                    break;
                case SenseWorldType.Item:
                case SenseWorldType.Container:
                case SenseWorldType.Drawer:
                    float min = SenseWorldType == SenseWorldType.Item ? Settings.MinHeight.Value : -3.0f;
                    failed = (objectY < playerY + min || objectY > playerY + Settings.MaxHeight.Value);
                    break;
            }
            return failed;
        }

        public void RemoveSense()
        {
            _waitInProgress = false;
            Waiting = false;
            if (SixSenseConstructor != null) SixSenseConstructor.RemoveSense();
            SixSenseClass.SenseWorlds.Remove(Id);
            if (gameObject != null && gameObject.Pointer != IntPtr.Zero) Destroy(gameObject);
        }

        public void CancelSense()
        {
            _waitInProgress = false;
            Waiting = false;
            UpdateIntensity = true;
            Starting = false;
            enabled = true;
        }

        public void Update()
        {
            if (_waitInProgress)
            {
                _waitTimer -= Time.deltaTime;
                if (_waitTimer <= 0f)
                {
                    _waitInProgress = false;
                    Waiting = false;
                    try { DoStartOrUpdate(); }
                    catch (Exception ex)
                    {
                        SixSensePlugin.LogSource.LogError($"[SixSense] DoStartOrUpdate Error: {ex}");
                        RemoveSense();
                    }
                }
                return;
            }

            if (SixSenseConstructorGameObject != null && SixSenseConstructorGameObject.Pointer != IntPtr.Zero)
            {
                SixSenseConstructorGameObject.transform.localScale = Vector3.one * Settings.Size.Value;
            }
            if (SixSenseConstructor != null)
            {
                SixSenseConstructor.UpdateVisuals();

                if (!Starting && !Waiting)
                {
                    SixSenseConstructor.UpdateSense();
                }
            }

            if (OwnerGameObject == null || OwnerGameObject.Pointer == IntPtr.Zero)
            {
                if (!Starting)
                {
                    CancelSense();
                }
            }
            else
            {
                try
                {
                    if (SenseWorldType == SenseWorldType.Item || SenseWorldType == SenseWorldType.Container)
                    {
                        gameObject.transform.position = OwnerGameObject.transform.position + Vector3.up * Settings.VerticalOffset.Value;
                    }
                    else if (SenseWorldType == SenseWorldType.Deadbody && SixSenseConstructor != null)
                    {
                        SixSenseConstructor.UpdateSenseLocation();
                    }
                }
                catch
                {
                    if (!Starting)
                    {
                        CancelSense();
                    }
                }
            }

            if (UpdateIntensity)
            {
                if (Starting)
                {
                    Intensity += Settings.IntensitySpeed.Value * Time.deltaTime;
                    if (Intensity >= 1f) { UpdateIntensity = false; Starting = false; }
                }
                else
                {
                    Intensity -= Settings.IntensitySpeed.Value * Time.deltaTime;
                    if (Intensity <= 0f) { RemoveSense(); return; }
                }
                if (SixSenseConstructor != null) SixSenseConstructor.UpdateIntensity(Intensity);
            }
            else if (!Starting && !Waiting)
            {
                LifeSpan += Time.deltaTime;
                if (LifeSpan > Settings.Duration.Value) UpdateIntensity = true;
            }

            if (Camera.main != null)
            {
                switch (SenseWorldType)
                {
                    case SenseWorldType.Item:
                    case SenseWorldType.Container:
                    case SenseWorldType.Deadbody:
                        transform.rotation = Camera.main.transform.rotation;
                        transform.localScale = Vector3.one * Mathf.Min(Settings.SizeClamp.Value, Vector3.Distance(Camera.main.transform.position, transform.position));
                        break;
                }
            }
        }

        private void NVGChanged()
        {
            DisableGlow = SixSenseHelper.IsNightVisionActive(SixSenseClass.Player);
            if (SixSenseConstructor != null && !Starting) SixSenseConstructor.UpdateIntensity(Intensity);
        }
    }
}