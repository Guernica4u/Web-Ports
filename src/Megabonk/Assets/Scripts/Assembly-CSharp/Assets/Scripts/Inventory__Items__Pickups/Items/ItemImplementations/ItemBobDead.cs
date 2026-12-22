// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5609

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemBobDead : ItemBase
    {
        [global::System.NonSerialized] public string damageSource; // 0x30
        public const int maxGhosts = 80;
        [global::System.NonSerialized] public float unitsPerProjectile; // 0x38
        [global::System.NonSerialized] public float minSpawnTime; // 0x3c
        [global::System.NonSerialized] public float nextCheckTime; // 0x40
        [global::System.NonSerialized] public float accumulatedDistance; // 0x44
        [global::System.NonSerialized] public Vector3 lastPos; // 0x48
        // RVA: 0x43A440 VA: 0x18043A440 Slot: 6
        public override void OnInitOrAmountChanged()
        {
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
                    this.lastPos.x = real2;
                    this.lastPos.y = real4;
                    float real5 = vector31.z;
                    this.lastPos.z = real5;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43A5D0 VA: 0x18043A5D0 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextCheckTime > MyTime.time) == true)
            {
                float real1 = this.nextCheckTime;
                return;
            }
            this.nextCheckTime = MyTime.time + this.minSpawnTime;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real2 = vector31.z;
                    float real3 = vector31.y;
                    float real4 = vector31.x;
                    float real5 = vector31.y - this.lastPos.y;
                    float real6 = vector31.x - this.lastPos.x;
                    float real7 = vector31.z - this.lastPos.z;
                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                    double real8 = (double)(real5 * real5 + real6 * real6 + real7 * real7);
                    double real9 = (0f > real8) == true ? Math.Sqrt(real8) : Math.Sqrt(real8);
                    float real10 = (float)(real9) + this.accumulatedDistance;
                    this.accumulatedDistance = real10;
                    if ((real10 >= this.unitsPerProjectile) != false)
                    {
                        goto L_18043a87d;
                    }
                    L_18043a87c:
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        Transform transform2 = myPlayer2.transform;
                        if (transform2 != null)
                        {
                            Vector3 vector32 = transform2.position;
                            float real11 = vector32.x;
                            float real12 = vector32.x;
                            float real13 = vector32.y;
                            float real14 = vector32.y;
                            this.lastPos.x = real12;
                            this.lastPos.y = real14;
                            float real15 = vector32.z;
                            this.lastPos.z = real15;
                            return;
                        }
                    }
                    goto L_18043a87e;
                    L_18043a87d:
                    this.accumulatedDistance = 0.0f;
                    if (this.amount <= 0)
                    {
                        goto L_18043a87c;
                    }
                    int num1 = 0;
                    float real16 = 1.5f;
                    float real17 = 10.0f;
                    do
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                        EffectManager obj19;
                        if (1 != 0)
                        {
                            obj19 = EffectManager.Instance;
                        }
                        else
                        {
                            EffectManager effectManager1 = EffectManager.Instance;
                            obj19 = effectManager1;
                        }
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 == null)
                        {
                            break;
                        }
                        float real18 = myPlayer3.baseDamage * real16;
                        float real19 = PlayerStats.GetStat(EStat.DurationMultiplier);
                        if (obj19 == null)
                        {
                            break;
                        }
                        obj19.SpawnGhostProjectile(real18, real19 * real17, this.damageSource);
                        if (!(num1 + 1 < this.amount))
                        {
                            goto L_18043a87c;
                        }
                        num1 += 1;
                    }
                    while (true);
                    L_18043a87e: ;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43A2D0 VA: 0x18043A2D0
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return myPlayer1.baseDamage * 1.5f;
        }
        // RVA: 0x43A4D0 VA: 0x18043A4D0
        public void SpawnGhost()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            EffectManager effectManager1 = EffectManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                float real1 = myPlayer1.baseDamage * 1.5f;
                float real2 = PlayerStats.GetStat(EStat.DurationMultiplier);
                if (effectManager1 != null)
                {
                    effectManager1.SpawnGhostProjectile(real1, real2 * 10.0f, this.damageSource);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43A340 VA: 0x18043A340
        public float GetDuration()
        {
            float real1 = PlayerStats.GetStat(EStat.DurationMultiplier);
            return real1 * 10.0f;
        }
        // RVA: 0x43A900 VA: 0x18043A900
        public ItemBobDead(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.BobDead).ToString();
            this.damageSource = text1;
            this.unitsPerProjectile = 14.0f;
            this.minSpawnTime = 0.05f;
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
        // RVA: 0x43A360 VA: 0x18043A360 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.unitsPerProjectile;
            object obj4 = (object)(real1);
            string text1 = string.Format("{0}", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("value1", text1);
            return dictionary21;
        }
    }
}
