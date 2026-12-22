using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5514

using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Objects.Particles___Effects.ParticleOpacity
{

    public partial class ParticleOpacity : MonoBehaviour
    {
        public ParticleSystem[] particleSystems; // 0x20
        public float[] defaultOpacitiesParticles; // 0x28
        public TrailRenderer[] trails; // 0x30
        public float[] defaultOpacitiesTrailsStart; // 0x38
        public float[] defaultOpacitiesTrailsEnd; // 0x40
        public LineRenderer[] lines; // 0x48
        public float[] defaultOpacitiesLinesStart; // 0x50
        public float[] defaultOpacitiesLinesEnd; // 0x58
        public MeshRenderer[] meshRenderer; // 0x60
        public EffectPlayer effectPlayer; // 0x68
        public bool subscribeToOpacityChange; // 0x70
        [global::System.NonSerialized] public bool queueRefreshForce; // 0x71
        [global::System.NonSerialized] public bool queueRefresh; // 0x72
        [global::System.NonSerialized] public float readyAtTime; // 0x74
        [global::System.NonSerialized] public float cooldown; // 0x78
        [global::System.NonSerialized] public float lastSetOpacity; // 0x7c
        [global::System.NonSerialized] public bool isHidden; // 0x80
        public Assets.Scripts.Objects.Particles___Effects.ParticleOpacity.ParticleOpacity.EOpacityCurve opacityCurve; // 0x84
        public AnimationCurve customCurve; // 0x88
        public bool useProjectileAutoOpacity; // 0x90
        public ProjectileBase projectileBase; // 0x98
        public ConstantAttack constantAttack; // 0xa0
        public float autoMinSize; // 0xa8
        public float autoMaxSize; // 0xac
        public float minOpacity; // 0xb0
        public bool useScaleWithoutProjectileData; // 0xb4
        [global::System.NonSerialized] public string particleOpacitySettingName; // 0xb8
        // RVA: 0x426060 VA: 0x180426060
        public void Awake()
        {
            EffectPlayer effectPlayer1 = this.effectPlayer;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (effectPlayer1 != null)
            {
                if (this.effectPlayer == null)
                {
                    throw new NullReferenceException();
                }
                Action action1 = this.effectPlayer.A_Played;
                EffectPlayer effectPlayer2 = this.effectPlayer;
                Action action2 = new Action(this.Refresh);
                Delegate delegate1 = Delegate.Combine(action1, action2);
                if (delegate1 != null)
                {
                    Action action = delegate1 as Action;
                    if (action == null)
                    {
                        throw new InvalidCastException();
                    }
                    effectPlayer2.A_Played = action;
                    Action action3 = delegate1 as Action;
                    if (action3 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    effectPlayer2.A_Played = null;
                }
            }
            if (!this.subscribeToOpacityChange)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate2 = Delegate.Combine(action31, action32);
            if (delegate2 != null)
            {
                Action<string, object, object> action33 = delegate2 as Action<string, object, object>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_SettingUpdated = action33;
                Action<string, object, object> action34 = delegate2 as Action<string, object, object>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_SettingUpdated = null;
            }
        }
        // RVA: 0x4264C0 VA: 0x1804264C0
        public void OnDestroy()
        {
            EffectPlayer effectPlayer1 = this.effectPlayer;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (effectPlayer1 != null)
            {
                if (this.effectPlayer == null)
                {
                    throw new NullReferenceException();
                }
                Action action1 = this.effectPlayer.A_Played;
                EffectPlayer effectPlayer2 = this.effectPlayer;
                Action action2 = new Action(this.Refresh);
                Delegate delegate1 = Delegate.Remove(action1, action2);
                if (delegate1 != null)
                {
                    Action action = delegate1 as Action;
                    if (action == null)
                    {
                        throw new InvalidCastException();
                    }
                    effectPlayer2.A_Played = action;
                    Action action3 = delegate1 as Action;
                    if (action3 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    effectPlayer2.A_Played = null;
                }
            }
            if (!this.subscribeToOpacityChange)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate2 = Delegate.Remove(action31, action32);
            if (delegate2 != null)
            {
                Action<string, object, object> action33 = delegate2 as Action<string, object, object>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_SettingUpdated = action33;
                Action<string, object, object> action34 = delegate2 as Action<string, object, object>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_SettingUpdated = null;
            }
        }
        // RVA: 0x426720 VA: 0x180426720
        public void OnEnable()
        {
            this.queueRefresh = true;
        }
        // RVA: 0x427170 VA: 0x180427170
        public void Refresh()
        {
            this.Refresh(false); return;
        }
        // RVA: 0x426760 VA: 0x180426760
        public void Refresh(bool force = false)
        {
            if (this.readyAtTime > Time.time && !force) return;
            this.readyAtTime = Time.time + this.cooldown;
            float particleOpacity = SaveManager.__field_Instance.config.cfVisualsSettings.particle_opacity;
            float opacity = this.GetAutoOpacity() * particleOpacity;
            if (this.opacityCurve == ParticleOpacity.EOpacityCurve.OutCirc)
            {
                opacity = Easing.OutCubic(opacity);
            }
            else if (this.opacityCurve == ParticleOpacity.EOpacityCurve.Custom)
            {
                opacity = this.customCurve.Evaluate(opacity);
            }
            if (Mathf.Abs(opacity - this.lastSetOpacity) < 0.01f && opacity > 0f && this.lastSetOpacity > 0f) return;
            this.lastSetOpacity = opacity;
            if (opacity <= 0f)
            {
                this.isHidden = true;
                foreach (ParticleSystem particleSystem in this.particleSystems)
                {
                    ParticleSystem.EmissionModule emission = particleSystem.emission;
                    emission.enabled = false;
                    particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
                foreach (TrailRenderer trail in this.trails) trail.enabled = false;
                foreach (LineRenderer line in this.lines) line.enabled = false;
                foreach (MeshRenderer mesh in this.meshRenderer) mesh.enabled = false;
                return;
            }
            if (this.isHidden)
            {
                this.isHidden = false;
                foreach (ParticleSystem particleSystem2 in this.particleSystems)
                {
                    ParticleSystem.EmissionModule emission2 = particleSystem2.emission;
                    emission2.enabled = true;
                }
                foreach (TrailRenderer trail2 in this.trails) trail2.enabled = true;
                foreach (LineRenderer line2 in this.lines) line2.enabled = true;
                foreach (MeshRenderer mesh2 in this.meshRenderer) mesh2.enabled = true;
            }
            for (int i = 0; i < this.particleSystems.Length; i++)
            {
                ParticleSystem.MainModule main3 = this.particleSystems[i].main;
                ParticleSystem.MinMaxGradient startColor = main3.startColor;
                Color color = startColor.color;
                color.a = (this.defaultOpacitiesParticles != null && i < this.defaultOpacitiesParticles.Length)
                    ? opacity * this.defaultOpacitiesParticles[i]
                    : color.a * opacity;
                startColor.color = color;
                main3.startColor = startColor;
            }
            for (int j = 0; j < this.trails.Length; j++)
            {
                Color startColor2 = this.trails[j].startColor;
                Color endColor = this.trails[j].endColor;
                float a = (this.defaultOpacitiesTrailsStart != null && j < this.defaultOpacitiesTrailsStart.Length)
                    ? opacity * this.defaultOpacitiesTrailsStart[j]
                    : startColor2.a * opacity;
                float a2 = (this.defaultOpacitiesTrailsEnd != null && j < this.defaultOpacitiesTrailsEnd.Length)
                    ? opacity * this.defaultOpacitiesTrailsEnd[j]
                    : endColor.a * opacity;
                this.trails[j].startColor = new Color(startColor2.r, startColor2.g, startColor2.b, a);
                this.trails[j].endColor = new Color(endColor.r, endColor.g, endColor.b, a2);
            }
            for (int k = 0; k < this.lines.Length; k++)
            {
                Color startColor3 = this.lines[k].startColor;
                Color endColor2 = this.lines[k].endColor;
                float a3 = (this.defaultOpacitiesLinesStart != null && k < this.defaultOpacitiesLinesStart.Length)
                    ? opacity * this.defaultOpacitiesLinesStart[k]
                    : startColor3.a * opacity;
                float a4 = (this.defaultOpacitiesLinesEnd != null && k < this.defaultOpacitiesLinesEnd.Length)
                    ? opacity * this.defaultOpacitiesLinesEnd[k]
                    : endColor2.a * opacity;
                this.lines[k].startColor = new Color(startColor3.r, startColor3.g, startColor3.b, a3);
                this.lines[k].endColor = new Color(endColor2.r, endColor2.g, endColor2.b, a4);
            }
            for (int l = 0; l < this.meshRenderer.Length; l++)
            {
                Material material = this.meshRenderer[l].sharedMaterial;
                Color color2 = material.color;
                material.color = new Color(color2.r, color2.g, color2.b, opacity);
            }
        }
        // RVA: 0x4262C0 VA: 0x1804262C0
        public float GetAutoOpacity()
        {
            if (!this.useProjectileAutoOpacity) return 1f;
            if (!this.useScaleWithoutProjectileData)
            {
                if (this.projectileBase == null) return 1f;
                if (this.projectileBase.weaponBase == null) return 1f;
            }
            if (SaveManager.__field_Instance.config.cfVisualsSettings.particle_auto_opacity == 0) return 1f;
            float size = WeaponUtility.GetAttackSizeMultiplier(this.useScaleWithoutProjectileData ? this.constantAttack.weaponBase : this.projectileBase.weaponBase);
            if (size < this.autoMinSize) return 1f;
            float t = Mathf.Clamp01((size - this.autoMinSize) / (this.autoMaxSize - this.autoMinSize));
            return Mathf.Lerp(1f, this.minOpacity, t);
        }
        // RVA: 0x427180 VA: 0x180427180
        public void TryValidate()
        {
            this.particleSystems = this.GetComponentsInChildren<ParticleSystem>();
            this.defaultOpacitiesParticles = new float[this.particleSystems.Length];
            for (int i = 0; i < this.particleSystems.Length; i++)
            {
                ParticleSystem.MainModule main = this.particleSystems[i].main;
                this.defaultOpacitiesParticles[i] = main.startColor.color.a;
            }
            this.trails = this.GetComponentsInChildren<TrailRenderer>();
            this.defaultOpacitiesTrailsStart = new float[this.trails.Length];
            this.defaultOpacitiesTrailsEnd = new float[this.trails.Length];
            for (int j = 0; j < this.trails.Length; j++)
            {
                this.defaultOpacitiesTrailsStart[j] = this.trails[j].startColor.a;
                this.defaultOpacitiesTrailsEnd[j] = this.trails[j].endColor.a;
            }
            this.lines = this.GetComponentsInChildren<LineRenderer>();
            this.defaultOpacitiesLinesStart = new float[this.lines.Length];
            this.defaultOpacitiesLinesEnd = new float[this.lines.Length];
            for (int k = 0; k < this.lines.Length; k++)
            {
                this.defaultOpacitiesLinesStart[k] = this.lines[k].startColor.a;
                this.defaultOpacitiesLinesEnd[k] = this.lines[k].endColor.a;
            }
            this.effectPlayer = this.GetComponentInChildren<EffectPlayer>();
            if (this.useProjectileAutoOpacity)
            {
                this.projectileBase = this.GetComponent<ProjectileBase>();
            }
        }
        // RVA: 0x426730 VA: 0x180426730
        public void OnSettingUpdated(string name, object oldValue, object newValue)
        {
            if (name == this.particleOpacitySettingName)
            {
                this.queueRefreshForce = true;
            }
        }
        // RVA: 0x427650 VA: 0x180427650
        public void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (MyTime.paused)
            {
                return;
            }
            if (this.queueRefreshForce)
            {
                this.queueRefreshForce = false;
                this.Refresh(true);
                if (this.particleSystems != null)
                {
                    goto L_180427741;
                }
                ParticleSystem[] particleSystemArray1 = this.particleSystems;
                L_180427740:
                throw new NullReferenceException();
                L_180427741:
                int num1 = 0;
                ParticleSystem[] particleSystemArray2 = this.particleSystems;
                while (!(num1 >= particleSystemArray2.Length))
                {
                    if (unchecked((uint)(num1)) >= unchecked((uint)(particleSystemArray2.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    ParticleSystem particleSystem1 = particleSystemArray2[unchecked((long)(int)(num1))];
                    if (particleSystem1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    particleSystem1.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    particleSystem1.Play();
                    num1 += 1;
                }
            }
            if (!this.queueRefresh)
            {
                return;
            }
            this.queueRefresh = false;
            this.Refresh(false);
            return;
            L_18042773a:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x427750 VA: 0x180427750
        public ParticleOpacity() : base()
        {
            this.cooldown = 1.0f;
            this.lastSetOpacity = 0.5f;
            this.autoMinSize = 4.0f;
            this.autoMaxSize = 8.0f;
            this.minOpacity = 0.1f;
            this.particleOpacitySettingName = "particle_opacity";
            {} return;
        }

        public enum EOpacityCurve
        {
            Linear = 0,
            OutCirc = 1,
            Custom = 2,
        }
    }
}
