// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5610

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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

    public partial class ItemBobLantern : ItemBase
    {
        [global::System.NonSerialized] public float cooldownMin; // 0x30
        [global::System.NonSerialized] public float cooldownMax; // 0x34
        [global::System.NonSerialized] public float cooldownReductionPerAmount; // 0x38
        [global::System.NonSerialized] public float cooldown; // 0x3c
        [global::System.NonSerialized] public float nextExplodeTime; // 0x40
        [global::System.NonSerialized] public float radius; // 0x44
        [global::System.NonSerialized] public float radiusMin; // 0x48
        [global::System.NonSerialized] public float radiusMax; // 0x4c
        [global::System.NonSerialized] public float radiusPerAmount; // 0x50
        [global::System.NonSerialized] public GameObject explosionPrefab; // 0x58
        // RVA: 0x43AE10 VA: 0x18043AE10 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = this.cooldownMax - (float)(this.amount) * this.cooldownReductionPerAmount;
            float real2 = (this.cooldownMin > real1) == true ? this.cooldownMin : (real1 > this.cooldownMax) == true ? this.cooldownMax : real1;
            float real3 = (float)(this.amount) * this.cooldownReductionPerAmount;
            this.cooldown = real2;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real4 = (float)(this.amount) * this.radiusPerAmount + this.radiusMin;
            this.nextExplodeTime = MyTime.time + 2.0f;
            float real5 = (this.radiusMin > real4) == true ? this.radiusMin : (real4 > this.radiusMax) == true ? this.radiusMax : real4;
            float real6 = (float)(this.amount) * this.radiusPerAmount + this.radiusMin;
            this.radius = real5;
            this.RefreshExplosionSize(); return;
        }
        // RVA: 0x43AF80 VA: 0x18043AF80 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextExplodeTime > MyTime.time) == true)
            {
                return;
            }
            this.Explode(); return;
        }
        // RVA: 0x43AEE0 VA: 0x18043AEE0
        public void RefreshExplosionSize()
        {
            GameObject gameObject1 = this.explosionPrefab;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameObject1 != null))
            {
                return;
            }
            GameObject gameObject2 = this.explosionPrefab;
            if (gameObject2 != null)
            {
                LanternExplosion lanternExplosion1 = gameObject2.GetComponent<LanternExplosion>();
                if (lanternExplosion1 != null)
                {
                    lanternExplosion1.SetRadius(this.radius);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43A990 VA: 0x18043A990
        public void Explode()
        {
            object obj11;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.nextExplodeTime = MyTime.time + this.cooldown;
            GameObject gameObject1 = this.explosionPrefab;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameObject1 == null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = EffectManager.Instance.lanternExplosion;
                GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2);
                this.explosionPrefab = gameObject3;
                GameObject gameObject4 = this.explosionPrefab;
                if (gameObject4 == null)
                {
                    throw new NullReferenceException();
                }
                KillEnemyTrigger killEnemyTrigger1 = gameObject4.GetComponent<KillEnemyTrigger>();
                Type type1 = typeof(EItem);
                string text1 = (EItem.BobsLantern).ToString();
                if (killEnemyTrigger1 == null)
                {
                    throw new NullReferenceException();
                }
                killEnemyTrigger1.customDamageSource = text1;
                this.RefreshExplosionSize();
            }
            if (this.explosionPrefab == null)
            {
                obj11 = this.explosionPrefab;
            }
            else
            {
                Transform transform1 = this.explosionPrefab.transform;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    Transform transform2 = myPlayer1.transform;
                    if (transform2 != null)
                    {
                        Vector3 vector31 = transform2.position;
                        if (transform1 == null)
                        {
                            float real1 = vector31.z;
                            float real2 = vector31.y;
                            float real3 = vector31.x;
                        }
                        else
                        {
                            float real4 = vector31.z;
                            float real5 = vector31.z;
                            float real6 = vector31.y;
                            float real7 = vector31.x;
                            float real8 = vector31.x;
                            float real9 = vector31.y;
                            transform1.position = new Vector3 { x = real7, y = real6, z = real5 };
                            if (this.explosionPrefab == null)
                            {
                                obj11 = this.explosionPrefab;
                            }
                            else
                            {
                                GameObject gameObject5 = this.explosionPrefab.gameObject;
                                if (gameObject5 != null)
                                {
                                    gameObject5.SetActive(true); return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43AFF0 VA: 0x18043AFF0
        public ItemBobLantern(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.cooldownMin = 5.0f;
            this.cooldownMax = 45.0f;
            this.cooldownReductionPerAmount = 3.0f;
            this.radiusMin = 50.0f;
            this.radiusMax = 250.0f;
            this.radiusPerAmount = 10.0f;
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
        // RVA: 0x43AC00 VA: 0x18043AC00 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.cooldownMax;
                object obj6 = (object)(real1);
                string text1 = string.Format("{0}", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    float real2 = this.cooldownReductionPerAmount;
                    object obj8 = (object)(real2);
                    string text2 = string.Format("{0}", obj8);
                    dictionary21.Add("value2", text2);
                    float real4 = this.radiusPerAmount;
                    object obj10 = (object)(real4);
                    string text3 = string.Format("{0}", obj10);
                    dictionary21.Add("value3", text3);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj13 = dictionary21;
                        if (obj13 == null)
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
                            string text4 = localizedString.GetLocalizedString(objectArray1);
                            return text4;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
