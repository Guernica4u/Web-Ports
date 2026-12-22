using UnityEngine.Pool;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Utility;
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
        public PlayerStatusEffects()
        {
            this.statusEffects = new Dictionary<EStatusEffect, StatusEffect>();
            this.bleedInterval = 0.5f;
            this.poisonInterval = 1f;
            Pickup.A_PickupTriggered += this.OnPickupTriggered;
            LevelupScreen.A_LevelUpClose += this.OnLevelupScreenDone;
        }
        // RVA: 0x448990 VA: 0x180448990
        public void OnDestroy()
        {
            Pickup.A_PickupTriggered -= this.OnPickupTriggered;
            LevelupScreen.A_LevelUpClose -= this.OnLevelupScreenDone;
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
            bool isNew = !this.statusEffects.TryGetValue(statusEffect.eStatusEffect, out StatusEffect old);
            if (isNew) this.statusEffects.Add(statusEffect.eStatusEffect, statusEffect);
            else old.expirationTime = statusLengthTime + MyTime.time;
            foreach (StatModifier m in statusEffect.modifiers) PlayerStatusEffects.A_StatusModifiedStat?.Invoke(m.stat);
            PlayerStatusEffects.A_StatusEffectAdded?.Invoke(statusEffect.eStatusEffect, isNew);
        }
        // RVA: 0x449700 VA: 0x180449700
        public void RemoveStatusEffect(EStatusEffect eStatusEffect)
        {
            if (this.statusEffects.TryGetValue(eStatusEffect, out StatusEffect s))
            {
                this.statusEffects.Remove(eStatusEffect);
                foreach (StatModifier m in s.modifiers) PlayerStatusEffects.A_StatusModifiedStat?.Invoke(m.stat);
            }
            PlayerStatusEffects.A_StatusEffectRemoved?.Invoke(eStatusEffect);
        }
        // RVA: 0x4495C0 VA: 0x1804495C0
        public void RemoveAllStatusEffects()
        {
            foreach (EStatusEffect eStatusEffect in this.statusEffects.Keys.ToList())
                this.RemoveStatusEffect(eStatusEffect);
        }
        // RVA: 0x448930 VA: 0x180448930
        public bool HasStatusEffect(EStatusEffect effect)
        {
            return this.statusEffects.ContainsKey(effect);
        }
        // RVA: 0x4499D0 VA: 0x1804499D0
        public void TestPickup(EPickup ePickup)
        {
            this.OnPickupTriggered(ePickup);
        }
        // RVA: 0x448D30 VA: 0x180448D30
        public void OnPickupTriggered(Pickup pickup) => this.OnPickupTriggered(pickup.ePickup);
        // RVA: 0x449850 VA: 0x180449850
        public void SlowPlayer(float time)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Slow, MyTime.time + time, new[]
            {
                new StatModifier { stat = EStat.MoveSpeedMultiplier, modification = 0.5f, modifyType = EStatModifyType.Multiplication },
            }), time);
        }
        // RVA: 0x4487B0 VA: 0x1804487B0
        public void FreezePlayer(float time)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Freeze, MyTime.time + time, new[]
            {
                new StatModifier { stat = EStat.MoveSpeedMultiplier, modification = 0.075f, modifyType = EStatModifyType.Multiplication },
            }), time);
        }
        // RVA: 0x4485D0 VA: 0x1804485D0
        public void BleedPlayer(float duration)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Bleed, MyTime.time + duration, new StatModifier[0]), duration);
        }
        // RVA: 0x449310 VA: 0x180449310
        public void PoisonPlayer(float duration)
        {
            // Athena with an active aegis is immune to poison (native compares character against 7).
            if (MyPlayer.Instance != null
                && MyPlayer.Instance.playerConstantAttacks != null
                && MyPlayer.Instance.playerConstantAttacks.aegisAttack != null
                && MyPlayer.Instance.playerConstantAttacks.aegisAttack.isActive
                && MyPlayer.Instance.character == ECharacter.Athena)
                return;
            this.AddNewEffect(new StatusEffect(EStatusEffect.Poison, MyTime.time + duration, new StatModifier[0]), duration);
        }
        // RVA: 0x4486C0 VA: 0x1804486C0
        public void BossPoisonPlayer(float duration)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.BossPoison, MyTime.time + duration, new StatModifier[0]), duration);
        }
        // RVA: 0x448D50 VA: 0x180448D50
        public void OnPickupTriggered(EPickup ePickup)
        {
            float boost = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            EStatusEffect e;
            float length;
            StatModifier[] mods = new StatModifier[0];
            switch (ePickup)
            {
                case EPickup.Time: e = EStatusEffect.TimeFreeze; length = 12f; break;
                case EPickup.Shield:
                    e = EStatusEffect.Shield; length = 15f;
                    mods = new[] { new StatModifier { stat = EStat.DamageReductionMultiplier, modification = 1f, modifyType = EStatModifyType.Flat } };
                    break;
                case EPickup.Rage:
                    e = EStatusEffect.Rage; length = 15f;
                    mods = new[]
                    {
                        new StatModifier { stat = EStat.DamageMultiplier, modification = boost * 1.5f, modifyType = EStatModifyType.Multiplication },
                        new StatModifier { stat = EStat.AttackSpeed, modification = boost * 2f, modifyType = EStatModifyType.Multiplication }
                    };
                    break;
                case EPickup.Haste:
                    e = EStatusEffect.Haste; length = 20f;
                    mods = new[] { new StatModifier { stat = EStat.MoveSpeedMultiplier, modification = boost * 1.75f, modifyType = EStatModifyType.Multiplication } };
                    break;
                case EPickup.Stonks: e = EStatusEffect.Stonks; length = 15f; break;
                default: return;
            }
            length *= boost;
            this.AddNewEffect(new StatusEffect(e, MyTime.time + length, mods), length);
        }
        // RVA: 0x448BB0 VA: 0x180448BB0
        public void OnLevelupScreenDone()
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Invulnerability, MyTime.time + 0.25f, new[]
            {
                new StatModifier { stat = EStat.DamageReductionMultiplier, modification = 1f, modifyType = EStatModifyType.Flat },
            }), 0.25f);
        }
        // RVA: 0x4499E0 VA: 0x1804499E0
        public void TickEffects()
        {
            if (this.statusEffects.ContainsKey(EStatusEffect.Bleed) && MyTime.time > this.nextBleedTime)
            {
                this.nextBleedTime = MyTime.time + this.bleedInterval;
                PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
                if (!playerHealth.WillDamageKill(5f, true))
                    playerHealth.DamagePlayerExternal(5f, 0f, Vector3.zero, true, "Bleed", DcFlags.BypassAll, EDamageEffect.None, null);
            }
            if (MyTime.time < this.nextPoisonTime)
                return;
            if (this.statusEffects.ContainsKey(EStatusEffect.Poison))
            {
                this.nextPoisonTime = MyTime.time + this.poisonInterval;
                PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
                int damage = Mathf.RoundToInt(Mathf.Max((float)playerHealth.maxHp * 0.01f, 1f));
                if (!playerHealth.WillDamageKill((float)damage, true))
                    playerHealth.DamagePlayerExternal((float)damage, 0f, Vector3.zero, true, "Poison", (DcFlags)21, EDamageEffect.Poison, null); // 21 = BypassEvade | BypassAegis | IgnoreArmor
            }
            if (!this.statusEffects.ContainsKey(EStatusEffect.BossPoison))
                return;
            this.nextPoisonTime = MyTime.time + this.poisonInterval;
            PlayerHealth bossPoisonHealth = MyPlayer.Instance.inventory.playerHealth;
            int bossPoisonDamage = Mathf.RoundToInt(Mathf.Max((float)bossPoisonHealth.maxHp * 0.03f, 1f));
            if (!bossPoisonHealth.WillDamageKill((float)bossPoisonDamage, true))
                bossPoisonHealth.DamagePlayerExternal((float)bossPoisonDamage, 0f, Vector3.zero, true, "Poison", (DcFlags)21, EDamageEffect.Poison, null);
        }
    }
}
