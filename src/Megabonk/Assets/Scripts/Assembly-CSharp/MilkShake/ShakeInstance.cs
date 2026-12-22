using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5359

using System;
using UnityEngine;

namespace MilkShake
{

    [Serializable]
    public partial class ShakeInstance
    {
        public ShakeParameters ShakeParameters; // 0x10
        public float StrengthScale; // 0x18
        public float RoughnessScale; // 0x1c
        public bool RemoveWhenStopped; // 0x20
        [global::System.NonSerialized] public ShakeState __field_State; // 0x24
        [global::System.NonSerialized] public bool __field_IsPaused; // 0x28
        [global::System.NonSerialized] public int baseSeed; // 0x2c
        [global::System.NonSerialized] public float seed1; // 0x30
        [global::System.NonSerialized] public float seed2; // 0x34
        [global::System.NonSerialized] public float seed3; // 0x38
        [global::System.NonSerialized] public float noiseTimer; // 0x3c
        [global::System.NonSerialized] public float fadeTimer; // 0x40
        [global::System.NonSerialized] public float fadeInTime; // 0x44
        [global::System.NonSerialized] public float fadeOutTime; // 0x48
        [global::System.NonSerialized] public float pauseTimer; // 0x4c
        [global::System.NonSerialized] public float pauseFadeTime; // 0x50
        [global::System.NonSerialized] public int lastUpdatedFrame; // 0x54
        public ShakeState State
        {
            // RVA: 0x3C71F0 VA: 0x1803C71F0
            get
            {
                return this.__field_State;
            }
            // RVA: 0x3C7210 VA: 0x1803C7210
            set
            {
                this.__field_State = value;
            }
        }
        public bool IsPaused
        {
            // RVA: 0x3C71E0 VA: 0x1803C71E0
            get
            {
                return this.__field_IsPaused;
            }
            // RVA: 0x3C7200 VA: 0x1803C7200
            set
            {
                this.__field_IsPaused = value;
            }
        }
        public bool IsFinished
        {
            // RVA: 0x3C71D0 VA: 0x1803C71D0
            get
            {
                if (this.__field_State == ShakeState.Stopped)
                {
                    return this.RemoveWhenStopped;
                }
                return false;
            }
        }
        public float CurrentStrength
        {
            // RVA: 0x3C71A0 VA: 0x1803C71A0
            get
            {
                if (this.ShakeParameters == null)
                {
                    throw new NullReferenceException();
                }
                return this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale;
            }
        }
        public float CurrentRoughness
        {
            // RVA: 0x3C7170 VA: 0x1803C7170
            get
            {
                if (this.ShakeParameters == null)
                {
                    throw new NullReferenceException();
                }
                return this.ShakeParameters.roughness * this.fadeTimer * this.RoughnessScale;
            }
        }
        // RVA: 0x3C6E10 VA: 0x1803C6E10
        public ShakeInstance(Nullable<int> seed = default) : base()
        {
            int s = seed ?? UnityEngine.Random.Range(-10000, 10000);
            this.baseSeed = s;
            this.StrengthScale = 1f;
            this.RoughnessScale = 1f;
            this.seed1 = s * 0.5f;
            this.seed2 = s / 3f;
            this.seed3 = s * 0.25f;
            this.fadeTimer = 0f;
            this.pauseTimer = 0f;
            this.noiseTimer = s;
        }
        // RVA: 0x3C6C60 VA: 0x1803C6C60
        public ShakeInstance(IShakeParameters shakeData, Nullable<int> seed = default) : this(seed)
        {
            this.ShakeParameters = new ShakeParameters(shakeData);
            this.fadeInTime = shakeData.FadeIn;
            this.fadeOutTime = shakeData.FadeOut;
            this.__field_State = ShakeState.FadingIn;
        }
        // RVA: 0x3C68E0 VA: 0x1803C68E0
        public ShakeResult UpdateShake(float deltaTime)
        {
            ShakeResult __ret = default;
            float real24;
            __ret = default;
            float real1 = Mathf.PerlinNoise(this.noiseTimer + this.seed1, (float)(this.baseSeed));
            float real2 = Mathf.PerlinNoise((float)(this.baseSeed), this.noiseTimer);
            float real3 = Mathf.PerlinNoise(this.noiseTimer + this.seed3, (float)(this.baseSeed) + this.noiseTimer);
            if (this.ShakeParameters != null)
            {
                goto L_1803c6c4d;
            }
            ShakeParameters shakeParameters1 = this.ShakeParameters;
            L_1803c6c4c:
            throw new NullReferenceException();
            L_1803c6c4d:
            float real4 = this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale;
            __ret.PositionShake.x = ((real1 - 0.5f + (real1 - 0.5f)) * (this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale) * this.ShakeParameters.positionInfluence).x;
            float real5 = (real2 - 0.5f + (real2 - 0.5f)) * real4 * this.ShakeParameters.positionInfluence.y;
            __ret.PositionShake.y = real5;
            float real6 = (real3 - 0.5f + (real3 - 0.5f)) * real4 * this.ShakeParameters.positionInfluence.z;
            __ret.PositionShake.z = real6;
            float real7 = ((real1 - 0.5f + (real1 - 0.5f)) * (this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale) * this.ShakeParameters.positionInfluence).x;
            float real8 = Mathf.PerlinNoise(this.noiseTimer - (float)(this.baseSeed), this.seed3);
            float real9 = Mathf.PerlinNoise((float)(this.baseSeed), this.noiseTimer + this.seed2);
            float real10 = Mathf.PerlinNoise((float)(this.baseSeed) + this.noiseTimer, this.noiseTimer + this.seed1);
            if (this.ShakeParameters == null)
            {
                throw new NullReferenceException();
            }
            float real11 = this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale;
            float real12 = (real9 - 0.5f + (real9 - 0.5f)) * real11 * this.ShakeParameters.rotationInfluence.y;
            __ret.RotationShake.x = ((real8 - 0.5f + (real8 - 0.5f)) * (this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale) * this.ShakeParameters.rotationInfluence).x;
            __ret.RotationShake.y = real12;
            float real13 = (real10 - 0.5f + (real10 - 0.5f)) * real11 * this.ShakeParameters.rotationInfluence.z;
            __ret.RotationShake.z = real13;
            float real14 = ((real8 - 0.5f + (real8 - 0.5f)) * (this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale) * this.ShakeParameters.rotationInfluence).x;
            int num1 = Time.frameCount;
            int num2 = this.lastUpdatedFrame;
            if (num1 == num2)
            {
                return __ret;
            }
            if (((this.pauseFadeTime) > (0f)) == false)
            {
                float real15 = this.pauseFadeTime;
            }
            else
            {
                bool flag1 = this.__field_IsPaused;
                float real16 = deltaTime / this.pauseFadeTime;
                if (flag1)
                {
                    float real17 = real16 + this.pauseTimer;
                    float real18 = this.pauseTimer;
                    this.pauseTimer = real17;
                }
                else
                {
                    float real19 = this.pauseTimer - real16;
                    this.pauseTimer = real19;
                }
            }
            float real20 = (0f > this.pauseTimer) == true ? 0f : ((this.pauseTimer) > (1.0f)) == false ? this.pauseTimer : 1.0f;
            this.pauseTimer = real20;
            if (this.ShakeParameters == null)
            {
                throw new NullReferenceException();
            }
            float real21 = (1.0f - real20) * deltaTime;
            float real22 = this.ShakeParameters.roughness * this.fadeTimer * this.RoughnessScale * (real21) + this.noiseTimer;
            this.noiseTimer = real22;
            if (this.__field_State == ShakeState.FadingIn)
            {
                if ((this.fadeInTime > 0f) == true)
                {
                    float real23 = deltaTime / this.fadeInTime + this.fadeTimer;
                    this.fadeTimer = real23;
                    real24 = this.fadeInTime;
                }
                else
                {
                    this.fadeTimer = 1.0f;
                    real24 = this.fadeInTime;
                }
            }
            else
            {
                if (this.__field_State == ShakeState.FadingOut)
                {
                    if ((this.fadeOutTime > 0f) == true)
                    {
                        float real25 = deltaTime / this.fadeOutTime;
                        float real26 = this.fadeTimer - real25;
                        this.fadeTimer = real26;
                    }
                    else
                    {
                        this.fadeTimer = 0.0f;
                        real24 = this.fadeOutTime;
                    }
                }
            }
            float real27 = (0f > this.fadeTimer) == true ? 0f : ((this.fadeTimer) > (1.0f)) == false ? this.fadeTimer : 1.0f;
            this.fadeTimer = real27;
            if (!(float.IsNaN(real27)))
            {
                if (real27 == 1.0f || float.IsNaN(real27))
                {
                    if (this.ShakeParameters == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (this.ShakeParameters.shakeType == ShakeType.Sustained)
                    {
                        this.__field_State = ShakeState.Sustained;
                    }
                    else if (this.ShakeParameters.shakeType != ShakeType.OneShot)
                    {
                    }
                    else
                    {
                        float real28 = this.ShakeParameters.fadeOut;
                        this.fadeOutTime = real28;
                        this.RemoveWhenStopped = true;
                        this.__field_State = ShakeState.FadingOut;
                    }
                }
                else if (!(float.IsNaN(real27)))
                {
                    if (real27 == 0f || float.IsNaN(real27))
                    {
                        this.__field_State = ShakeState.Stopped;
                    }
                }
            }
            else if (!(float.IsNaN(real27)))
            {
                if (real27 == 0f || float.IsNaN(real27))
                {
                    this.__field_State = ShakeState.Stopped;
                }
            }
            int num3 = Time.frameCount;
            this.lastUpdatedFrame = num3;
            return __ret;
        }
        // RVA: 0x3C6880 VA: 0x1803C6880
        public void Start(float fadeTime)
        {
            this.fadeInTime = fadeTime;
            this.__field_State = ShakeState.FadingIn;
        }
        // RVA: 0x3C6890 VA: 0x1803C6890
        public void Stop(float fadeTime, bool removeWhenStopped)
        {
            this.fadeOutTime = fadeTime;
            this.RemoveWhenStopped = removeWhenStopped;
            this.__field_State = ShakeState.FadingOut;
        }
        // RVA: 0x3C6840 VA: 0x1803C6840
        public void Pause(float fadeTime)
        {
            this.pauseFadeTime = fadeTime;
            this.__field_IsPaused = true;
            if ((0f >= fadeTime) != false)
            {
                this.pauseTimer = 1.0f;
            }
        }
        // RVA: 0x3C6860 VA: 0x1803C6860
        public void Resume(float fadeTime)
        {
            this.pauseFadeTime = fadeTime;
            this.__field_IsPaused = false;
            if ((0f >= fadeTime) != false)
            {
                this.pauseTimer = 0.0f;
            }
        }
        // RVA: 0x3C68B0 VA: 0x1803C68B0
        public void TogglePaused(float fadeTime)
        {
            this.pauseFadeTime = fadeTime;
            if (this.__field_IsPaused)
            {
                this.__field_IsPaused = false;
                if ((0f >= fadeTime) != false)
                {
                    this.pauseTimer = 0.0f;
                }
                return;
            }
            this.__field_IsPaused = true;
            if ((0f >= fadeTime) == false)
            {
                return;
            }
            this.pauseTimer = 1.0f;
        }
        // RVA: 0x3C6F30 VA: 0x1803C6F30
        public Vector3 getPositionShake()
        {
            Vector3 __ret = default;
            float real1 = Mathf.PerlinNoise(this.noiseTimer + this.seed1, (float)(this.baseSeed));
            float real2 = Mathf.PerlinNoise((float)(this.baseSeed), this.noiseTimer);
            float real3 = Mathf.PerlinNoise(this.noiseTimer + this.seed3, (float)(this.baseSeed) + this.noiseTimer);
            if (this.ShakeParameters == null)
            {
                throw new NullReferenceException();
            }
            float real4 = this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale;
            __ret.x = ((real1 - 0.5f + (real1 - 0.5f)) * (this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale) * this.ShakeParameters.positionInfluence).x;
            float real5 = (real2 - 0.5f + (real2 - 0.5f)) * real4 * this.ShakeParameters.positionInfluence.y;
            __ret.y = real5;
            float real6 = (real3 - 0.5f + (real3 - 0.5f)) * real4 * this.ShakeParameters.positionInfluence.z;
            __ret.z = real6;
            return __ret;
        }
        // RVA: 0x3C7050 VA: 0x1803C7050
        public Vector3 getRotationShake()
        {
            Vector3 __ret = default;
            float real1 = Mathf.PerlinNoise(this.noiseTimer - (float)(this.baseSeed), this.seed3);
            float real2 = Mathf.PerlinNoise((float)(this.baseSeed), this.noiseTimer + this.seed2);
            float real3 = Mathf.PerlinNoise((float)(this.baseSeed) + this.noiseTimer, this.noiseTimer + this.seed1);
            if (this.ShakeParameters == null)
            {
                throw new NullReferenceException();
            }
            float real4 = this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale;
            __ret.x = ((real1 - 0.5f + (real1 - 0.5f)) * (this.ShakeParameters.strength * this.fadeTimer * this.StrengthScale) * this.ShakeParameters.rotationInfluence).x;
            float real5 = (real2 - 0.5f + (real2 - 0.5f)) * real4 * this.ShakeParameters.rotationInfluence.y;
            __ret.y = real5;
            float real6 = (real3 - 0.5f + (real3 - 0.5f)) * real4 * this.ShakeParameters.rotationInfluence.z;
            __ret.z = real6;
            return __ret;
        }
        // RVA: 0x3C6F00 VA: 0x1803C6F00
        public float getNoise(float x, float y)
        {
            float real1 = Mathf.PerlinNoise(x, y);
            return real1 - 0.5f + (real1 - 0.5f);
        }
    }
}
