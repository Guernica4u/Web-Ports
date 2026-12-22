// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5638

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGlovesBlood : ItemBase
    {
        public float readyAtTime; // 0x30
        [global::System.NonSerialized] public float cooldown; // 0x34
        [global::System.NonSerialized] public float baseDamageMultiplier; // 0x38
        [global::System.NonSerialized] public float baseRadius; // 0x3c
        [global::System.NonSerialized] public float healPercentage; // 0x40
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x48
        [global::System.NonSerialized] public EffectPlayer fx; // 0x50
        // RVA: 0x458D00 VA: 0x180458D00
        public ItemGlovesBlood(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.cooldown = 9.0f;
            this.baseDamageMultiplier = 3.15f;
            this.baseRadius = 10.0f;
            this.healPercentage = 0.075f;
            string text1 = ItemGlovesBlood.damageSource;
            DamageContainer damageContainer1 = new DamageContainer(0f, text1);
            this.reuseDc = damageContainer1;
        }
        // RVA: 0x458670 VA: 0x180458670 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            unsafe
            {
                object obj17;
                float real4;
                float real7;
                UnityEngine.Collider[] num1 = default;
                Assets.Scripts.Actors.Enemies.Enemy num2 = default;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if ((this.readyAtTime > MyTime.time) == true)
                {
                    float real1 = this.readyAtTime;
                    return;
                }
                if (1 != 0)
                {
                    float real2 = this.readyAtTime;
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                }
                float real3 = MyTime.time + 0.02f;
                this.readyAtTime = real3;
                if (dc != null)
                {
                    goto L_180458c63;
                }
                L_180458c5c:
                throw new NullReferenceException();
                L_180458c63:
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
                float real8;
                if (1 != 0)
                {
                    real4 = vector31.z;
                    float real5 = vector31.y;
                    float real6 = vector31.x;
                    real7 = vector31.x;
                    real8 = this.baseRadius;
                }
                else
                {
                    float real9 = vector31.z;
                    float real10 = vector31.y;
                    float real11 = vector31.x;
                    float real12 = vector31.x;
                    float real13 = vector31.y;
                    float real14 = this.baseRadius;
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                    real4 = real9;
                    real7 = real12;
                    real8 = real14;
                }
                Vector3 vector32 = vector31;
                float real15 = real4;
                long num3 = 0;
                int num4 = EnemyTargeting.GetEnemiesInRadiusSafe(this, vector32, real8, out num1);
                if (num4 <= 0)
                {
                    return;
                }
                int num5 = num4;
                int num6 = 0;
                float real16 = 5.0f;
                do
                {
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                    if (num1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num7 = num1.Length;
                    if (unchecked((uint)(num6)) >= unchecked((uint)(num7)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    EnemyManager enemyManager1 = EnemyManager.Instance;
                    if (enemyManager1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (enemyManager1.GetEnemy(num1[num6], out num2))
                    {
                        object obj27;
                        DamageContainer damageContainer1 = this.reuseDc;
                        float real17 = this.GetDamage();
                        RuntimeHelpers.RunClassConstructor(typeof(ItemGlovesBlood).TypeHandle);
                        float real18 = Vector3.zero.z;
                        string text1 = ItemGlovesBlood.damageSource;
                        Vector3 vector33 = Vector3.zero;
                        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                        real15 = real18;
                        vector32 = vector33;
                        num3 = ((long)(&vector32));
                        float real19 = vector33.x;
                        float real20 = vector33.y;
                        DamageContainer damageContainer2 = WeaponUtility.GetDamageContainer(damageContainer1, real17, 0f, text1, new Vector3 { x = real19, y = real20, z = real18 }, num2);
                        this.reuseDc = damageContainer2;
                        if (num2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        num2.DamageFromPlayerOther(this.reuseDc);
                        if (num2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num10 = this.amount;
                        num3 = unchecked((long)(((ulong)num3 & 0xffffffff00000000) | (ulong)(uint)(num10)));
                        num2.AddDebuff(EDebuff.Bloodmark, this.reuseDc, real16, unchecked((int)(num3)));
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer1.inventory == null)
                        {
                            throw new NullReferenceException();
                        }
                        PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                        if (playerHealth1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num11 = Mathf.RoundToInt((float)(playerHealth1.maxHp) * this.healPercentage);
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer2.inventory == null)
                        {
                            throw new NullReferenceException();
                        }
                        PlayerHealth playerHealth2 = myPlayer2.inventory.playerHealth;
                        if (playerHealth2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num12 = playerHealth2.Heal((float)(num11), true);
                    }
                    if (!(num6 + 1 < num5))
                    {
                        break;
                    }
                    num6 += 1;
                }
                while (true);
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                this.readyAtTime = MyTime.time + this.cooldown;
                EffectPlayer effectPlayer1 = this.fx;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (effectPlayer1 == null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                    if (EffectManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    GameObject gameObject1 = EffectManager.Instance.gloveBlood;
                    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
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
                Vector3 vector34 = transform3.position;
                if (transform2 == null)
                {
                    throw new NullReferenceException();
                }
                vector32 = vector34;
                real15 = vector34.z;
                float real24 = vector34.z;
                float real25 = vector34.y;
                float real26 = vector34.x;
                float real27 = vector34.x;
                float real28 = vector34.y;
                transform2.position = new Vector3 { x = real26, y = real25, z = real24 };
                if (this.fx == null)
                {
                    throw new NullReferenceException();
                }
                this.fx.Play();
                return;
                L_180458c62:
                throw new IndexOutOfRangeException();
            }
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x4584A0 VA: 0x1804584A0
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
        // RVA: 0x458530 VA: 0x180458530 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.healPercentage * 100.0f;
            object obj4 = (object)(real1);
            string text1 = string.Format("{0}%", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("value", text1);
            float real3 = this.cooldown;
            object obj6 = (object)(real3);
            string text2 = string.Format("{0}s", obj6);
            dictionary21.Add("time_seconds", text2);
            return dictionary21;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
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
        // RVA: 0x458C70 VA: 0x180458C70
        static ItemGlovesBlood()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.GloveBlood).ToString();
            ItemGlovesBlood.damageSource = text1;
        }
    }
}
