// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5651

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemIdleJuice : ItemBase
    {
        [global::System.NonSerialized] public float damagePerAmount; // 0x30
        [global::System.NonSerialized] public float maxDamage; // 0x34
        [global::System.NonSerialized] public float damagePerSecond; // 0x38
        [global::System.NonSerialized] public Vector3 campfirePos; // 0x3c
        [global::System.NonSerialized] public float setupTime; // 0x48
        [global::System.NonSerialized] public float distThreshold; // 0x4c
        [global::System.NonSerialized] public float startCampfireTime; // 0x50
        [global::System.NonSerialized] public bool isCampActive; // 0x54
        [global::System.NonSerialized] public float currentDamage; // 0x58
        [global::System.NonSerialized] public float nextUpdateDamageTime; // 0x5c
        [global::System.NonSerialized] public float updateDamageInterval; // 0x60
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.maxDamage = (float)(this.amount) * this.damagePerAmount;
        }
        // RVA: 0x45E400 VA: 0x18045E400 Slot: 7
        public override void Tick()
        {
            unsafe
            {
                float real7;
                float real8;
                float real1 = this.campfirePos.y;
                float real2 = this.campfirePos.x;
                float real3 = this.campfirePos.z;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    goto L_18045e870;
                }
                L_18045e86f:
                throw new NullReferenceException();
                L_18045e870:
                Transform transform1 = myPlayer1.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                float real9;
                if (1 != 0)
                {
                    float real4 = vector31.z;
                    float real5 = vector31.y;
                    float real6 = vector31.x;
                    real7 = real1 - vector31.y;
                    real8 = real2 - vector31.x;
                    real9 = real3 - vector31.z;
                }
                else
                {
                    float real10 = vector31.z;
                    float real11 = vector31.y;
                    float real12 = vector31.x;
                    float real13 = real1 - vector31.y;
                    float real14 = real2 - vector31.x;
                    float real15 = real3 - vector31.z;
                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                    real7 = real13;
                    real8 = real14;
                    real9 = real15;
                }
                double real16 = (double)(real7 * real7 + real8 * real8 + real9 * real9);
                double real17 = (0f > real16) == true ? Math.Sqrt(real16) : Math.Sqrt(real16);
                if ((((float)(real17)) > (this.distThreshold)) != false)
                {
                    goto L_18045e872;
                }
                float real18 = (float)(real17);
                L_18045e674:
                if (!(this.isCampActive))
                {
                    goto L_18045e874;
                }
                goto L_18045e875;
                L_18045e874:
                L_18045e68e:
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real19 = MyTime.time;
                if (((real19) > (this.startCampfireTime)) != false)
                {
                    this.currentDamage = 0.0f;
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Transform transform2 = myPlayer2.transform;
                    if (transform2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    vector31 = transform2.position;
                    float real20 = vector31.x;
                    float real21 = vector31.x;
                    float real22 = vector31.y;
                    float real23 = vector31.y;
                    this.campfirePos.x = real21;
                    this.campfirePos.y = real23;
                    float real24 = vector31.z;
                    this.campfirePos.z = real24;
                    float real25 = MyTime.time + this.setupTime;
                    this.isCampActive = true;
                    this.startCampfireTime = real25;
                }
                L_18045e875:
                if (!(this.isCampActive))
                {
                    return;
                }
                if (((this.maxDamage) > (this.currentDamage)) == false)
                {
                    float real26 = this.maxDamage;
                    return;
                }
                if (1 != 0)
                {
                    float real27 = this.maxDamage;
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                }
                float real28 = MyTime.time;
                if (((real28) > (this.nextUpdateDamageTime)) == false)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real29 = MyTime.time + this.updateDamageInterval;
                this.nextUpdateDamageTime = real29;
                float real30 = this.currentDamage + this.damagePerSecond;
                this.currentDamage = real30;
                if ((real30 > this.maxDamage) != false)
                {
                    this.currentDamage = this.maxDamage;
                    var obj20 = this.maxDamage;
                }
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier1.modification = this.currentDamage;
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.DamageMultiplier;
                this.SetStat(statModifier1);
                return;
                goto L_18045e873;
                L_18045e872:
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform3 = myPlayer3.transform;
                if (transform3 == null)
                {
                    throw new NullReferenceException();
                }
                vector31 = transform3.position;
                float real31 = vector31.x;
                float real32 = vector31.x;
                float real33 = vector31.y;
                float real34 = vector31.y;
                this.campfirePos.x = real32;
                this.campfirePos.y = real34;
                float real35 = vector31.z;
                this.campfirePos.z = real35;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                bool flag2 = this.isCampActive;
                float real36 = MyTime.time + this.setupTime;
                this.startCampfireTime = real36;
                if (!flag2)
                {
                    goto L_18045e68e;
                }
                this.isCampActive = false;
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 == null)
                {
                    throw new NullReferenceException();
                }
                { statModifier2.modifyType = (global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatModifyType)2; statModifier2.modification = default; }
                statModifier2.stat = EStat.DamageMultiplier;
                this.SetStat(statModifier2);
                this.currentDamage = 0.0f;
                goto L_18045e674;
                L_18045e873: ;
            }
        }
        // RVA: 0x45E130 VA: 0x18045E130
        public void CreateCamp()
        {
            this.currentDamage = 0.0f;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.x;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.y;
                    this.campfirePos.x = real2;
                    this.campfirePos.y = real4;
                    float real5 = vector31.z;
                    this.campfirePos.z = real5;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    this.isCampActive = true;
                    this.startCampfireTime = MyTime.time + this.setupTime;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x45E380 VA: 0x18045E380
        public void RemoveCamp()
        {
            unsafe
            {
                this.isCampActive = false;
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                { statModifier1.modifyType = (global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatModifyType)2; statModifier1.modification = default; }
                statModifier1.stat = EStat.DamageMultiplier;
                this.SetStat(statModifier1);
                this.currentDamage = 0.0f;
                return;
            }
        }
        // RVA: 0x45E880 VA: 0x18045E880
        public ItemIdleJuice(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damagePerAmount = 1.0f;
            this.damagePerSecond = 0.04f;
            this.setupTime = 0.6f;
            this.distThreshold = 1.75f;
            this.updateDamageInterval = 1.0f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x45E210 VA: 0x18045E210 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.damagePerAmount * 100.0f;
                object obj6 = (object)(real1);
                string text1 = string.Format("+{0}%", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj9 = dictionary21;
                        if (obj9 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary21;
                        if (localizedString != null)
                        {
                            string text2 = localizedString.GetLocalizedString(objectArray1);
                            return text2;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
