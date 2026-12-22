// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5616

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemCampfire : ItemBase
    {
        [global::System.NonSerialized] public float healthRegenPerMinutePerAmount; // 0x30
        [global::System.NonSerialized] public float healthRegen; // 0x34
        public Campfire campfire; // 0x38
        [global::System.NonSerialized] public Vector3 campfirePos; // 0x40
        [global::System.NonSerialized] public float setupTime; // 0x4c
        [global::System.NonSerialized] public float distThreshold; // 0x50
        [global::System.NonSerialized] public float startCampfireTime; // 0x54
        [global::System.NonSerialized] public bool isCampActive; // 0x58
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.healthRegenPerMinutePerAmount;
            this.healthRegen = real1;
        }
        // RVA: 0x43DA70 VA: 0x18043DA70
        public ItemCampfire(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.healthRegenPerMinutePerAmount = 1100.0f;
            this.setupTime = 0.6f;
            this.distThreshold = 1.75f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x43D370 VA: 0x18043D370 Slot: 5
        public override void Cleanup()
        {
            this.RemoveCamp(); return;
        }
        // RVA: 0x43D800 VA: 0x18043D800 Slot: 7
        public override void Tick()
        {
            float real1 = this.campfirePos.y;
            float real2 = this.campfirePos.x;
            float real3 = this.campfirePos.z;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    float real7;
                    float real8;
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
                        goto L_18043da1b;
                    }
                    float real18 = (float)(real17);
                    L_18043da04:
                    if (this.isCampActive)
                    {
                        goto L_18043da1d;
                    }
                    L_18043da1a:
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real19 = MyTime.time;
                    if (((real19) > (this.startCampfireTime)) != false)
                    {
                        this.CreateCamp();
                    }
                    L_18043da1d:
                    return;
                    L_18043da1b:
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        Transform transform2 = myPlayer2.transform;
                        if (transform2 != null)
                        {
                            vector31 = transform2.position;
                            float real20 = vector31.x;
                            float real21 = vector31.x;
                            float real22 = vector31.y;
                            float real23 = vector31.y;
                            this.campfirePos.x = real21;
                            this.campfirePos.y = real23;
                            float real24 = vector31.z;
                            this.campfirePos.z = real24;
                            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                            bool flag1 = this.isCampActive;
                            float real25 = MyTime.time + this.setupTime;
                            this.startCampfireTime = real25;
                            if (!flag1)
                            {
                                goto L_18043da1a;
                            }
                            this.RemoveCamp();
                            goto L_18043da04;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43D380 VA: 0x18043D380
        public void CreateCamp()
        {
            object obj12;
            float real7;
            float real8;
            float real1 = this.campfirePos.x;
            float real2 = this.campfirePos.y;
            float real3 = this.campfirePos.z;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_18043d76a;
            }
            L_18043d769:
            throw new NullReferenceException();
            L_18043d76a:
            if (myPlayer1.playerRenderer == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = myPlayer1.playerRenderer.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.forward;
            float real9;
            if (1 != 0)
            {
                float real4 = vector31.y;
                float real5 = vector31.x;
                float real6 = vector31.z;
                real7 = vector31.x * 4.0f + real1;
                real8 = vector31.y * 4.0f + real2;
                real9 = vector31.z * 4.0f + real3;
            }
            else
            {
                float real10 = vector31.y;
                float real11 = vector31.x;
                float real12 = vector31.z;
                float real13 = vector31.x * 4.0f + real1;
                float real14 = vector31.y * 4.0f + real2;
                float real15 = vector31.z * 4.0f + real3;
                RuntimeHelpers.RunClassConstructor(typeof(RaycastUtility).TypeHandle);
                real7 = real13;
                real8 = real14;
                real9 = real15;
            }
            Vector3 vector32 = RaycastUtility.RayToGround(new Vector3 { x = real7, y = real8, z = real9 }, 5.0f);
            float real17 = vector32.y;
            float real18 = vector32.x;
            float real19 = vector32.z;
            float real20 = vector32.x;
            float real21 = vector32.y;
            RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
            float real22 = (real17 - SpawnPositions.INVALID_POS.y) * (real17 - SpawnPositions.INVALID_POS.y) + (real20 - SpawnPositions.INVALID_POS.x) * (real20 - SpawnPositions.INVALID_POS.x);
            if ((9.9999994e-11f > real22 + (real19 - SpawnPositions.INVALID_POS.z) * (real19 - SpawnPositions.INVALID_POS.z)) == true)
            {
                float real23 = (real19 - SpawnPositions.INVALID_POS.z) * (real19 - SpawnPositions.INVALID_POS.z);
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
                vector32 = transform2.position;
                float real24 = vector32.x;
                float real25 = vector32.x;
                float real26 = vector32.y;
                float real27 = vector32.y;
                this.campfirePos.x = real25;
                this.campfirePos.y = real27;
                float real28 = vector32.z;
                this.campfirePos.z = real28;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real29 = MyTime.time + this.setupTime;
                this.startCampfireTime = real29;
                return;
            }
            this.isCampActive = true;
            Campfire campfire1 = this.campfire;
            float real30 = (real19 - SpawnPositions.INVALID_POS.z) * (real19 - SpawnPositions.INVALID_POS.z);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (campfire1 == null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = EffectManager.Instance.campfire;
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                Campfire campfire2 = gameObject2.GetComponent<Campfire>();
                this.campfire = campfire2;
            }
            if (this.campfire == null)
            {
                throw new NullReferenceException();
            }
            this.campfire.StartFire(new Vector3 { x = real20, y = real21, z = real19 });
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modification = this.healthRegen;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.HealthRegen;
            this.SetStat(statModifier1);
        }
        // RVA: 0x43D770 VA: 0x18043D770
        public void RemoveCamp()
        {
            unsafe
            {
                if (!this.isCampActive)
                {
                    return;
                }
                this.isCampActive = false;
                if (this.campfire == null)
                {
                    Campfire campfire1 = this.campfire;
                }
                else
                {
                    this.campfire.EndFire();
                    StatModifier statModifier1 = new StatModifier();
                    if (statModifier1 != null)
                    {
                        { statModifier1.modifyType = (global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatModifyType)2; statModifier1.modification = default; }
                        statModifier1.stat = EStat.HealthRegen;
                        this.SetStat(statModifier1);
                        return;
                    }
                }
                throw new NullReferenceException();
            }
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
    }
}
