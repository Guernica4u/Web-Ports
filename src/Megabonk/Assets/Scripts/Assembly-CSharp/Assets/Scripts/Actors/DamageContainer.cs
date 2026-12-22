// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5791

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Actors
{

    public partial class DamageContainer
    {
        public const string unknownDamageSource = "Unkown";
        public Vector3 direction; // 0x10
        public float damage; // 0x1c
        public bool crit; // 0x20
        public bool isExecute; // 0x21
        public float knockback; // 0x24
        public Enemy enemy; // 0x28
        public EDamageEffect damageEffect; // 0x30
        public EElement element; // 0x34
        public float procCoefficient; // 0x38
        public string damageSource; // 0x40
        public int damageBlockedByArmor; // 0x48
        public DcFlags flags; // 0x4c
        public bool canProcJoe; // 0x50
        // RVA: 0x4A6570 VA: 0x1804A6570
        public DamageContainer(float procCoefficient, string damageSource) : base()
        {
            unsafe
            {
                this.procCoefficient = procCoefficient;
                this.damageSource = damageSource;
                this.direction.x = default;
                this.direction.y = default;
                { this.direction.z = default; this.damage = default; }
                this.crit = false;
                this.knockback = 0.0f;
                this.enemy = null;
                this.damageEffect = EDamageEffect.None;
                this.element = EElement.Neutral;
                this.damageBlockedByArmor = 0;
                this.isExecute = false;
                this.canProcJoe = false;
                return;
            }
        }
        // RVA: 0x4A64D0 VA: 0x1804A64D0
        public void Reuse(float procCoefficient, string damageSource)
        {
            this.procCoefficient = procCoefficient;
            this.damageSource = damageSource;
            this.direction.x = Vector3.zero.x;
            this.direction.y = Vector3.zero.y;
            float real1 = Vector3.zero.z;
            Vector3 vector31 = Vector3.zero;
            this.direction.z = real1;
            this.damage = 0.0f;
            this.crit = false;
            this.knockback = 0.0f;
            this.enemy = null;
            this.damageEffect = EDamageEffect.None;
            this.element = EElement.Neutral;
            this.damageBlockedByArmor = 0;
            this.flags = DcFlags.None;
            this.isExecute = false;
            this.canProcJoe = false;
        }
        // RVA: 0x4A6370 VA: 0x1804A6370
        public void Copy(DamageContainer dcOther)
        {
            if (dcOther == null)
            {
                throw new NullReferenceException();
            }
            float real1 = dcOther.direction.x;
            float real2 = dcOther.direction.y;
            this.direction.x = real1;
            this.direction.y = real2;
            float real3 = dcOther.direction.z;
            this.direction.z = real3;
            float real4 = dcOther.damage;
            this.damage = real4;
            bool flag1 = dcOther.crit;
            this.crit = flag1;
            float real5 = dcOther.knockback;
            this.knockback = real5;
            Enemy enemy1 = dcOther.enemy;
            this.enemy = enemy1;
            EDamageEffect eDamageEffect1 = dcOther.damageEffect;
            this.damageEffect = eDamageEffect1;
            EElement eElement1 = dcOther.element;
            this.element = eElement1;
            float real6 = dcOther.procCoefficient;
            this.procCoefficient = real6;
            string text1 = dcOther.damageSource;
            this.damageSource = text1;
            int num1 = dcOther.damageBlockedByArmor;
            this.damageBlockedByArmor = num1;
            DcFlags dcFlags1 = dcOther.flags;
            this.flags = dcFlags1;
            bool flag2 = dcOther.isExecute;
            this.isExecute = flag2;
            bool flag3 = dcOther.canProcJoe;
            this.canProcJoe = flag3;
        }
        // RVA: 0x4A6410 VA: 0x1804A6410
        public Color GetColor()
        {
            Color __ret = default;
            if (this.damageEffect != EDamageEffect.None)
            {
                EDamageEffect eDamageEffect1 = this.damageEffect;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                Color color1 = MyColorUtility.GetDamageEffectColor(eDamageEffect1);
                __ret = color1;
                return __ret;
            }
            bool flag1 = this.crit;
            __ret.r = 1.0f;
            __ret.a = 1.0f;
            if (flag1)
            {
                __ret.g = 0.92156863f;
                __ret.b = 0.015686275f;
                return __ret;
            }
            __ret.g = 1.0f;
            __ret.b = 1.0f;
            return __ret;
        }
    }
}
