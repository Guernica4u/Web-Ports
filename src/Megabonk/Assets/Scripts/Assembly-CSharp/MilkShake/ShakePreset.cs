// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5361

using UnityEngine;

namespace MilkShake
{

    public partial class ShakePreset : ScriptableObject, IShakeParameters
    {
        public ShakeType shakeType; // 0x18
        public float strength; // 0x1c
        public float roughness; // 0x20
        public float fadeIn; // 0x24
        public float fadeOut; // 0x28
        public Vector3 positionInfluence; // 0x2c
        public Vector3 rotationInfluence; // 0x38
        public ShakeType ShakeType
        {
            // RVA: 0x3C7540 VA: 0x1803C7540
            get
            {
                return this.shakeType;
            }
            // RVA: 0x3C7590 VA: 0x1803C7590
            set
            {
                this.shakeType = value;
            }
        }
        public float Strength
        {
            // RVA: 0x3C7410 VA: 0x1803C7410
            get
            {
                return this.strength;
            }
            // RVA: 0x3C7490 VA: 0x1803C7490
            set
            {
                this.strength = value;
            }
        }
        public float Roughness
        {
            // RVA: 0x3C7420 VA: 0x1803C7420
            get
            {
                return this.roughness;
            }
            // RVA: 0x3C74A0 VA: 0x1803C74A0
            set
            {
                this.roughness = value;
            }
        }
        public float FadeIn
        {
            // RVA: 0x3C74F0 VA: 0x1803C74F0
            get
            {
                return this.fadeIn;
            }
            // RVA: 0x3C7550 VA: 0x1803C7550
            set
            {
                this.fadeIn = value;
            }
        }
        public float FadeOut
        {
            // RVA: 0x392D60 VA: 0x180392D60
            get
            {
                return this.fadeOut;
            }
            // RVA: 0x3C7560 VA: 0x1803C7560
            set
            {
                this.fadeOut = value;
            }
        }
        public Vector3 PositionInfluence
        {
            // RVA: 0x3C7500 VA: 0x1803C7500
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
            // RVA: 0x3C7570 VA: 0x1803C7570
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
            // RVA: 0x3C7520 VA: 0x1803C7520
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
            // RVA: 0x3C7580 VA: 0x1803C7580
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
        // RVA: 0x3804B0 VA: 0x1803804B0
        public ShakePreset() : base()
        {
        }
    }
}
