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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5360

using System;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace MilkShake
{

    [Serializable]
    public partial class ShakeParameters : IShakeParameters
    {
        public ShakeType shakeType; // 0x10
        public float strength; // 0x14
        public float roughness; // 0x18
        public float fadeIn; // 0x1c
        public float fadeOut; // 0x20
        public Vector3 positionInfluence; // 0x24
        public Vector3 rotationInfluence; // 0x30
        public ShakeType ShakeType
        {
            // RVA: 0x363740 VA: 0x180363740
            get
            {
                return this.shakeType;
            }
            // RVA: 0x39F380 VA: 0x18039F380
            set
            {
                this.shakeType = value;
            }
        }
        public float Strength
        {
            // RVA: 0x3C7480 VA: 0x1803C7480
            get
            {
                return this.strength;
            }
            // RVA: 0x3C74E0 VA: 0x1803C74E0
            set
            {
                this.strength = value;
            }
        }
        public float Roughness
        {
            // RVA: 0x3C7470 VA: 0x1803C7470
            get
            {
                return this.roughness;
            }
            // RVA: 0x3C74D0 VA: 0x1803C74D0
            set
            {
                this.roughness = value;
            }
        }
        public float FadeIn
        {
            // RVA: 0x3C7410 VA: 0x1803C7410
            get
            {
                return this.fadeIn;
            }
            // RVA: 0x3C7490 VA: 0x1803C7490
            set
            {
                this.fadeIn = value;
            }
        }
        public float FadeOut
        {
            // RVA: 0x3C7420 VA: 0x1803C7420
            get
            {
                return this.fadeOut;
            }
            // RVA: 0x3C74A0 VA: 0x1803C74A0
            set
            {
                this.fadeOut = value;
            }
        }
        public Vector3 PositionInfluence
        {
            // RVA: 0x3C7430 VA: 0x1803C7430
            get
            {
                Vector3 __ret = default;
                float real1 = this.positionInfluence.x;
                float real2 = this.positionInfluence.y;
                __ret.x = real1;
                __ret.y = real2;
                float real3 = this.positionInfluence.z;
                __ret.z = real3;
                return __ret;
            }
            // RVA: 0x3C74B0 VA: 0x1803C74B0
            set
            {
                float real1 = value.x;
                float real2 = value.y;
                this.positionInfluence.x = real1;
                this.positionInfluence.y = real2;
                float real3 = value.z;
                this.positionInfluence.z = real3;
            }
        }
        public Vector3 RotationInfluence
        {
            // RVA: 0x3C7450 VA: 0x1803C7450
            get
            {
                Vector3 __ret = default;
                float real1 = this.rotationInfluence.x;
                float real2 = this.rotationInfluence.y;
                __ret.x = real1;
                __ret.y = real2;
                float real3 = this.rotationInfluence.z;
                __ret.z = real3;
                return __ret;
            }
            // RVA: 0x3C74C0 VA: 0x1803C74C0
            set
            {
                float real1 = value.x;
                float real2 = value.y;
                this.rotationInfluence.x = real1;
                this.rotationInfluence.y = real2;
                float real3 = value.z;
                this.rotationInfluence.z = real3;
            }
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public ShakeParameters() : base()
        {
        }
        // RVA: 0x3C7220 VA: 0x1803C7220
        public ShakeParameters(IShakeParameters original) : base()
        {
            this.shakeType = original.ShakeType;
            this.strength = original.Strength;
            this.roughness = original.Roughness;
            this.fadeIn = original.FadeIn;
            this.fadeOut = original.FadeOut;
            this.positionInfluence = original.PositionInfluence;
            this.rotationInfluence = original.RotationInfluence;
        }
    }
}
