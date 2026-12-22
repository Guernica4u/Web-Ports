using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts._Data.Tomes;
using Utility;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5577

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public partial class PlayerStatusEffects
    {
        public Dictionary<EStatusEffect, StatusEffect> statusEffects; // 0x10
        public static Action<EStat> A_StatusModifiedStat; // static @0x0
        public static Action<EStatusEffect, bool> A_StatusEffectAdded; // static @0x8
        public static Action<EStatusEffect> A_StatusEffectRemoved; // static @0x10
        public const string poisonEffectName = "Poison";
        public const string bleedEffectName = "Bleed";
        [global::System.NonSerialized] public float nextBleedTime; // 0x18
        [global::System.NonSerialized] public float bleedInterval; // 0x1c
        [global::System.NonSerialized] public float nextPoisonTime; // 0x20
        [global::System.NonSerialized] public float poisonInterval; // 0x24
        // RVA: 0x44A390 VA: 0x18044A390
        public PlayerStatusEffects() : base()
        {
            Dictionary<EStatusEffect, StatusEffect> dictionary21 = new Dictionary<EStatusEffect, StatusEffect>();
            this.statusEffects = dictionary21;
            this.bleedInterval = 0.5f;
            this.poisonInterval = 1.0f;
            Action<Pickup> action11 = Pickup.A_PickupTriggered;
            Action<Pickup> action12 = new Action<Pickup>(this.OnPickupTriggered);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<Pickup> action13 = delegate1 as Action<Pickup>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action13;
                Action<Pickup> action14 = delegate1 as Action<Pickup>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            Action action1 = LevelupScreen.A_LevelUpClose;
            Action action2 = new Action(this.OnLevelupScreenDone);
            Delegate delegate2 = Delegate.Combine(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                LevelupScreen.A_LevelUpClose = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                LevelupScreen.A_LevelUpClose = null;
            }
        }
        // RVA: 0x448990 VA: 0x180448990
        public void OnDestroy()
        {
            Action<Pickup> action11 = Pickup.A_PickupTriggered;
            Action<Pickup> action12 = new Action<Pickup>(this.OnPickupTriggered);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<Pickup> action13 = delegate1 as Action<Pickup>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action13;
                Action<Pickup> action14 = delegate1 as Action<Pickup>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            Action action1 = LevelupScreen.A_LevelUpClose;
            Action action2 = new Action(this.OnLevelupScreenDone);
            Delegate delegate2 = Delegate.Remove(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                LevelupScreen.A_LevelUpClose = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                LevelupScreen.A_LevelUpClose = null;
            }
        }
        // RVA: 0x44A060 VA: 0x18044A060
        public void Tick()
        {
            if (this.statusEffects.Count > 0)
                foreach (StatusEffect effect in this.statusEffects.Values.ToArray())
                    if (MyTime.time >= effect.expirationTime) this.RemoveStatusEffect(effect.eStatusEffect);
            this.TickEffects();
        }
        // RVA: 0x448420 VA: 0x180448420
        public void AddNewEffect(StatusEffect statusEffect, float statusLengthTime)
        {
            EStatusEffect key = statusEffect.eStatusEffect;
            bool isNew = !this.statusEffects.TryGetValue(key, out StatusEffect existing);
            if (isNew) this.statusEffects.Add(key, statusEffect);
            else existing.expirationTime = statusLengthTime + MyTime.time;
            if (statusEffect.modifiers != null)
                foreach (StatModifier m in statusEffect.modifiers) A_StatusModifiedStat?.Invoke(m.stat);
            A_StatusEffectAdded?.Invoke(key, isNew);
        }
        // RVA: 0x449700 VA: 0x180449700
        public void RemoveStatusEffect(EStatusEffect eStatusEffect)
        {
            if (!this.statusEffects.TryGetValue(eStatusEffect, out StatusEffect effect)) return;
            this.statusEffects.Remove(eStatusEffect);
            if (effect.modifiers != null)
                foreach (StatModifier m in effect.modifiers) A_StatusModifiedStat?.Invoke(m.stat);
            A_StatusEffectRemoved?.Invoke(eStatusEffect);
        }
        // RVA: 0x4495C0 VA: 0x1804495C0
        public void RemoveAllStatusEffects()
        {
            if (this.statusEffects == null)
            {
                Dictionary<EStatusEffect, StatusEffect> dictionary21 = this.statusEffects;
            }
            else
            {
                var enumerable11 = this.statusEffects.Keys;
                var list11 = Enumerable.ToList(enumerable11);
                if (list11 != null)
                {
                    long num1;
                    var __e8314_0 = list11.GetEnumerator();
                    ;
                    ;
                    num1 = 0;
                    object obj10 = null;
                    try
                    {
                        while (true)
                        {
                            if (!((bool)__e8314_0.MoveNext()))
                            {
                                break;
                            }
                            this.RemoveStatusEffect(__e8314_0.Current);
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        object obj11 = null;
                        throw;
                    }
                    object obj12 = null;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x448930 VA: 0x180448930
        public bool HasStatusEffect(EStatusEffect effect)
        {
            if (this.statusEffects == null)
            {
                throw new NullReferenceException();
            }
            return this.statusEffects.ContainsKey(effect);
        }
        // RVA: 0x4499D0 VA: 0x1804499D0
        public void TestPickup(EPickup ePickup)
        {
            this.OnPickupTriggered(ePickup); return;
        }
        // RVA: 0x448D30 VA: 0x180448D30
        public void OnPickupTriggered(Pickup pickup) => this.OnPickupTriggered(pickup.ePickup);
        // RVA: 0x449850 VA: 0x180449850
        public void SlowPlayer(float time)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            StatModifier[] statModifierArray1 = new StatModifier[1];
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.stat = EStat.MoveSpeedMultiplier;
                statModifier1.modification = 0.5f;
                statModifier1.modifyType = EStatModifyType.Multiplication;
                if (statModifierArray1 != null)
                {
                    if ((statModifier1 as StatModifier) == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                    if (unchecked((uint)(statModifierArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    statModifierArray1[0x0] = statModifier1;
                    StatusEffect statusEffect1 = new StatusEffect(EStatusEffect.Slow, real1 + time, statModifierArray1);
                    this.AddNewEffect(statusEffect1, time); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4487B0 VA: 0x1804487B0
        public void FreezePlayer(float time)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            StatModifier[] statModifierArray1 = new StatModifier[1];
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.stat = EStat.MoveSpeedMultiplier;
                statModifier1.modification = 0.075f;
                statModifier1.modifyType = EStatModifyType.Multiplication;
                if (statModifierArray1 != null)
                {
                    if ((statModifier1 as StatModifier) == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                    if (unchecked((uint)(statModifierArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    statModifierArray1[0x0] = statModifier1;
                    StatusEffect statusEffect1 = new StatusEffect(EStatusEffect.Freeze, real1 + time, statModifierArray1);
                    this.AddNewEffect(statusEffect1, time); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4485D0 VA: 0x1804485D0
        public void BleedPlayer(float duration)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            StatModifier[] statModifierArray1 = new StatModifier[0];
            StatusEffect statusEffect1 = new StatusEffect(EStatusEffect.Bleed, real1 + duration, statModifierArray1);
            this.AddNewEffect(statusEffect1, duration); return;
        }
        // RVA: 0x449310 VA: 0x180449310
        public void PoisonPlayer(float duration)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 != null)
            {
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    throw new NullReferenceException();
                }
                AuraAttacks auraAttacks1 = myPlayer2.playerConstantAttacks;
                if (auraAttacks1 != null)
                {
                    MyPlayer myPlayer3 = MyPlayer.Instance;
                    if (myPlayer3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    AuraAttacks auraAttacks2 = myPlayer3.playerConstantAttacks;
                    if (auraAttacks2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    AegisAttack aegisAttack1 = auraAttacks2.aegisAttack;
                    if (aegisAttack1 != null)
                    {
                        MyPlayer myPlayer4 = MyPlayer.Instance;
                        if (myPlayer4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        AuraAttacks auraAttacks3 = myPlayer4.playerConstantAttacks;
                        if (auraAttacks3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (auraAttacks3.aegisAttack == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (!auraAttacks3.aegisAttack.isActive)
                        {
                            var obj14 = auraAttacks3.aegisAttack;
                        }
                        else
                        {
                            if (1 != 0)
                            {
                                AegisAttack aegisAttack2 = auraAttacks3.aegisAttack;
                            }
                            MyPlayer myPlayer5 = MyPlayer.Instance;
                            if (myPlayer5 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (MyPlayer.Instance.character == ECharacter.Athena)
                            {
                                return;
                            }
                        }
                    }
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            StatModifier[] statModifierArray1 = new StatModifier[0];
            StatusEffect statusEffect1 = new StatusEffect(EStatusEffect.Poison, real1 + duration, statModifierArray1);
            this.AddNewEffect(statusEffect1, duration);
        }
        // RVA: 0x4486C0 VA: 0x1804486C0
        public void BossPoisonPlayer(float duration)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            StatModifier[] statModifierArray1 = new StatModifier[0];
            StatusEffect statusEffect1 = new StatusEffect(EStatusEffect.BossPoison, real1 + duration, statModifierArray1);
            this.AddNewEffect(statusEffect1, duration); return;
        }
        // RVA: 0x448D50 VA: 0x180448D50
        public void OnPickupTriggered(EPickup ePickup)
        {
            float b = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            StatModifier Mult(EStat stat, float v)
                => new StatModifier { stat = stat, modifyType = EStatModifyType.Multiplication, modification = v };
            switch (ePickup)
            {
                case EPickup.Time: Add(EStatusEffect.TimeFreeze, 12f); break;
                case EPickup.Shield:
                    Add(EStatusEffect.Shield, 15f, new StatModifier
                    {
                        stat = EStat.DamageReductionMultiplier, modifyType = EStatModifyType.Flat, modification = 1f,
                    });
                    break;
                case EPickup.Rage:
                    Add(EStatusEffect.Rage, 15f, Mult(EStat.DamageMultiplier, b * 1.5f), Mult(EStat.AttackSpeed, b * 2f));
                    break;
                case EPickup.Haste: Add(EStatusEffect.Haste, 20f, Mult(EStat.MoveSpeedMultiplier, b * 1.75f)); break;
                case EPickup.Stonks: Add(EStatusEffect.Stonks, 15f); break;
            }

            void Add(EStatusEffect type, float seconds, params StatModifier[] modifiers)
                => this.AddNewEffect(new StatusEffect(type, MyTime.time + b * seconds, modifiers), b * seconds);
        }
        // RVA: 0x448BB0 VA: 0x180448BB0
        public void OnLevelupScreenDone()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            StatModifier[] statModifierArray1 = new StatModifier[1];
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.stat = EStat.DamageReductionMultiplier;
                statModifier1.modification = 1.0f;
                statModifier1.modifyType = EStatModifyType.Flat;
                if (statModifierArray1 != null)
                {
                    if ((statModifier1 as StatModifier) == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                    if (unchecked((uint)(statModifierArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    statModifierArray1[0x0] = statModifier1;
                    StatusEffect statusEffect1 = new StatusEffect(EStatusEffect.Invulnerability, real1 + 0.25f, statModifierArray1);
                    this.AddNewEffect(statusEffect1, 0.25f); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4499E0 VA: 0x1804499E0
        public void TickEffects()
        {
            object obj9;
            float real3;
            if (this.statusEffects != null)
            {
                goto L_18044a05b;
            }
            var obj7 = this.statusEffects;
            L_18044a05a:
            throw new NullReferenceException();
            L_18044a05b:
            if (this.statusEffects.ContainsKey(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatusEffect)((int)(8)))))
            {
                goto L_18044a05d;
            }
            L_180449c14:
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) >= (this.nextPoisonTime)) == false)
            {
                return;
            }
            if (this.statusEffects == null)
            {
                throw new NullReferenceException();
            }
            if (this.statusEffects.ContainsKey(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatusEffect)((int)(9)))))
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real2 = MyTime.time + this.poisonInterval;
                this.nextPoisonTime = real2;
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
                int num1 = Mathf.RoundToInt(((float)(playerHealth1.maxHp) * 0.01f > 1.0f ? (float)(playerHealth1.maxHp) * 0.01f : 1.0f));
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
                if (!(playerHealth2.WillDamageKill((float)(num1), true)))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer3 = MyPlayer.Instance;
                    if (myPlayer3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer3.inventory == null)
                    {
                        throw new NullReferenceException();
                    }
                    PlayerHealth playerHealth3 = myPlayer3.inventory.playerHealth;
                    if (playerHealth3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector31 = Vector3.zero;
                    real3 = vector31.z;
                    float real4 = Vector3.zero.x;
                    float real5 = Vector3.zero.y;
                    Vector3 vector32 = Vector3.zero;
                    (playerHealth3).DamagePlayerExternal((float)(num1), 0f, new Vector3 { x = real4, y = real5, z = real3 }, true, "Poison", (DcFlags)(21), EDamageEffect.Poison, null);
                }
            }
            if (this.statusEffects == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.statusEffects.ContainsKey(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatusEffect)((int)(10))))))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real6 = MyTime.time + this.poisonInterval;
            this.nextPoisonTime = real6;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth4 = myPlayer4.inventory.playerHealth;
            if (playerHealth4 == null)
            {
                throw new NullReferenceException();
            }
            int num7 = Mathf.RoundToInt(((float)(playerHealth4.maxHp) * 0.03f > 1.0f ? (float)(playerHealth4.maxHp) * 0.03f : 1.0f));
            MyPlayer myPlayer5 = MyPlayer.Instance;
            if (myPlayer5 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer5.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth5 = myPlayer5.inventory.playerHealth;
            if (playerHealth5 == null)
            {
                throw new NullReferenceException();
            }
            if (playerHealth5.WillDamageKill((float)(num7), true))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer6 = MyPlayer.Instance;
            if (myPlayer6 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth6 = myPlayer6.inventory.playerHealth;
            if (playerHealth6 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector33 = Vector3.zero;
            real3 = vector33.z;
            float real7 = Vector3.zero.x;
            float real8 = Vector3.zero.y;
            Vector3 vector34 = Vector3.zero;
            (playerHealth6).DamagePlayerExternal((float)(num7), 0f, new Vector3 { x = real7, y = real8, z = real3 }, true, "Poison", (DcFlags)(21), EDamageEffect.Poison, null);
            return;
            goto L_18044a05e;
            L_18044a05d:
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real9 = MyTime.time;
            if (((real9) > (this.nextBleedTime)) == false)
            {
                goto L_180449c14;
            }
            float real10 = MyTime.time + this.bleedInterval;
            this.nextBleedTime = real10;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer7 = MyPlayer.Instance;
            if (myPlayer7 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer7.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth7 = myPlayer7.inventory.playerHealth;
            if (playerHealth7 == null)
            {
                throw new NullReferenceException();
            }
            if (playerHealth7.WillDamageKill(5.0f, true))
            {
                goto L_180449c14;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer8 = MyPlayer.Instance;
            if (myPlayer8 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer8.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth8 = myPlayer8.inventory.playerHealth;
            if (playerHealth8 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector35 = Vector3.zero;
            real3 = vector35.z;
            float real11 = Vector3.zero.x;
            float real12 = Vector3.zero.y;
            Vector3 vector36 = Vector3.zero;
            (playerHealth8).DamagePlayerExternal(5.0f, 0f, new Vector3 { x = real11, y = real12, z = real3 }, true, "Bleed", DcFlags.BypassAll, EDamageEffect.None, null);
            goto L_180449c14;
            L_18044a05e: ;
        }
    }
}
