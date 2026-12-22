// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5639

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGlovesCursed : ItemBase
    {
        public float procChancePerAmount; // 0x30
        [global::System.NonSerialized] public float procChance; // 0x34
        [global::System.NonSerialized] public float difficultyPerAmount; // 0x38
        [global::System.NonSerialized] public float maxHpMultiplierPerAmount; // 0x3c
        [global::System.NonSerialized] public float baseDamageMultiplier; // 0x40
        [global::System.NonSerialized] public float baseRadius; // 0x44
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x48
        [global::System.NonSerialized] public EffectPlayer fx; // 0x50
        [global::System.NonSerialized] public int maxProcsPerTick; // 0x58
        [global::System.NonSerialized] public int numProcsThisTick; // 0x5c
        // RVA: 0x459750 VA: 0x180459750
        public ItemGlovesCursed(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.procChancePerAmount = 0.05f;
            this.difficultyPerAmount = 0.1f;
            this.maxHpMultiplierPerAmount = 0.8f;
            this.baseDamageMultiplier = 0.85f;
            this.baseRadius = 4.0f;
            string text1 = ItemGlovesCursed.damageSource;
            DamageContainer damageContainer1 = new DamageContainer(0f, text1);
            this.reuseDc = damageContainer1;
            this.maxProcsPerTick = 250;
        }
        // RVA: 0x459090 VA: 0x180459090 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 0.5f, 0.8f);
            this.procChance = real1;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                float real2 = Mathf.Pow(this.maxHpMultiplierPerAmount, (float)(this.amount));
                statModifier1.modification = real2;
                statModifier1.stat = EStat.MaxHealth;
                statModifier1.modifyType = EStatModifyType.Multiplication;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    float real3 = (float)(this.amount) * this.difficultyPerAmount;
                    statModifier2.stat = EStat.Difficulty;
                    statModifier2.modifyType = EStatModifyType.Flat;
                    statModifier2.modification = real3;
                    this.SetStat(statModifier2); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4591A0 VA: 0x1804591A0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            unsafe
            {
                object obj11;
                float real12;
                Enemy enemy1;
                string text1;
                object obj30;
                int num1 = this.maxProcsPerTick;
                UnityEngine.Collider[] num2 = default;
                Assets.Scripts.Actors.Enemies.Enemy num3 = default;
                if (this.numProcsThisTick >= num1)
                {
                    return;
                }
                if (dc != null)
                {
                    goto L_1804596ab;
                }
                L_1804596a4:
                throw new NullReferenceException();
                L_1804596ab:
                if (!(ItemUtility.TryProc(dc.procCoefficient, this.procChance)))
                {
                    return;
                }
                this.numProcsThisTick += 1;
                if (dc.enemy == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform1 = dc.enemy.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                float real4 = vector31.x;
                float real5 = vector31.y;
                float real6 = this.baseRadius;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                float real7 = real1;
                int num5 = EnemyTargeting.GetEnemiesInRadiusSafe(this, new Vector3 { x = real4, y = real5, z = real1 }, real6, out num2);
                if (num5 <= 0)
                {
                    return;
                }
                int num6 = this.amount;
                float real8;
                DamageContainer obj15;
                if (1 != 0)
                {
                    obj15 = this.reuseDc;
                    real8 = this.baseDamageMultiplier;
                }
                else
                {
                    DamageContainer damageContainer1 = this.reuseDc;
                    float real9 = this.baseDamageMultiplier;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    obj15 = damageContainer1;
                    real8 = real9;
                }
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                float real10;
                if (1 != 0)
                {
                    real10 = (float)(num6) * real8 * myPlayer1.baseDamage;
                }
                else
                {
                    float real11 = (float)(num6) * real8 * myPlayer1.baseDamage;
                    RuntimeHelpers.RunClassConstructor(typeof(ItemGlovesCursed).TypeHandle);
                    real10 = real11;
                }
                Vector3 obj24;
                if (1 != 0)
                {
                    real12 = Vector3.zero.z;
                    enemy1 = dc.enemy;
                    text1 = ItemGlovesCursed.damageSource;
                    obj24 = Vector3.zero;
                }
                else
                {
                    float real13 = Vector3.zero.z;
                    Enemy enemy2 = dc.enemy;
                    string text2 = ItemGlovesCursed.damageSource;
                    Vector3 vector32 = Vector3.zero;
                    RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                    real12 = real13;
                    enemy1 = enemy2;
                    text1 = text2;
                    obj24 = vector32;
                }
                real7 = real12;
                float real14 = obj24.x;
                float real15 = obj24.y;
                DamageContainer damageContainer2 = WeaponUtility.GetDamageContainer(obj15, real10, 0f, text1, new Vector3 { x = real14, y = real15, z = real12 }, enemy1);
                this.reuseDc = damageContainer2;
                if (this.reuseDc == null)
                {
                    throw new NullReferenceException();
                }
                DamageContainer damageContainer3 = this.reuseDc;
                int num8 = 0;
                int num9 = num5;
                float real16 = this.reuseDc.damage;
                while (true)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                    if (num2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num10 = num2.Length;
                    if (unchecked((uint)(num8)) >= unchecked((uint)(num10)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    EnemyManager enemyManager1 = EnemyManager.Instance;
                    if (enemyManager1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (enemyManager1.GetEnemy(num2[num8], out num3))
                    {
                        if (this.reuseDc == null)
                        {
                            throw new NullReferenceException();
                        }
                        this.reuseDc.damage = real16;
                        if (this.reuseDc == null)
                        {
                            throw new NullReferenceException();
                        }
                        this.reuseDc.enemy = num3;
                        if (num3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        num3.DamageFromPlayerOther(this.reuseDc);
                    }
                    if (!(num8 + 1 < num9))
                    {
                        break;
                    }
                    num8 += 1;
                }
                EffectPlayer obj33;
                if (1 != 0)
                {
                    obj33 = this.fx;
                }
                else
                {
                    EffectPlayer effectPlayer1 = this.fx;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    obj33 = effectPlayer1;
                }
                if (obj33 == null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                    if (EffectManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    GameObject obj35;
                    if (1 != 0)
                    {
                        obj35 = EffectManager.Instance.gloveCurse;
                    }
                    else
                    {
                        GameObject gameObject1 = EffectManager.Instance.gloveCurse;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        obj35 = gameObject1;
                    }
                    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(obj35);
                    if (gameObject2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    EffectPlayer effectPlayer2 = gameObject2.GetComponent<EffectPlayer>();
                    this.fx = effectPlayer2;
                }
                if (this.fx == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject3 = this.fx.gameObject;
                if (gameObject3 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject3.SetActive(true);
                if (this.fx == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform2 = this.fx.transform;
                if (dc.enemy == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform3 = dc.enemy.transform;
                if (transform3 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector33 = transform3.position;
                if (transform2 == null)
                {
                    throw new NullReferenceException();
                }
                real7 = vector33.z;
                float real20 = vector33.y;
                float real21 = vector33.x;
                float real22 = vector33.z;
                float real23 = vector33.x;
                float real24 = vector33.y;
                transform2.position = new Vector3 { x = real21, y = real20, z = real22 };
                if (this.fx == null)
                {
                    throw new NullReferenceException();
                }
                this.fx.Play();
                return;
                L_1804596aa:
                throw new IndexOutOfRangeException();
            }
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x458DD0 VA: 0x180458DD0
        public float GetDamage()
        {
            int num1 = this.amount;
            float real1 = this.baseDamageMultiplier;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return (float)(num1) * real1 * myPlayer1.baseDamage;
        }
        // RVA: 0x4596B0 VA: 0x1804596B0 Slot: 7
        public override void Tick()
        {
            this.numProcsThisTick = 0;
        }
        // RVA: 0x458E60 VA: 0x180458E60 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.procChancePerAmount * 100.0f;
            object obj4 = (object)(real1);
            string text1 = string.Format("{0}%", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("chance", text1);
            string text2 = EnumUtility.EnumToReadable(EStat.Difficulty);
            string text3 = text2 ?? "";
            dictionary21.Add("stat1", text3);
            float real3 = this.difficultyPerAmount * 100.0f;
            object obj8 = (object)(real3);
            string text4 = string.Format("+{0}%", obj8);
            dictionary21.Add("value1", text4);
            string text5 = EnumUtility.EnumToReadable(EStat.MaxHealth);
            string text6 = text5 ?? "";
            dictionary21.Add("stat2", text6);
            float real5 = this.maxHpMultiplierPerAmount;
            object obj12 = (object)(real5);
            string text7 = string.Format("{0}x", obj12);
            dictionary21.Add("value2", text7);
            return dictionary21;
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
        // RVA: 0x4596C0 VA: 0x1804596C0
        static ItemGlovesCursed()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.GloveCurse).ToString();
            ItemGlovesCursed.damageSource = text1;
        }
    }
}
