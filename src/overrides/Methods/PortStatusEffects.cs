using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; every branch and constant below was checked against the
// native x64 (tools/disasm.py). Members already hand-ported elsewhere are not repeated here:
// PlayerStatusEffects.Tick/AddNewEffect/RemoveStatusEffect/OnPickupTriggered are in Core4.cs and
// RunInventory.cs, EnemyDebuff.GetTicks and DebuffFactory.CreateDebuff/GetDebuff in
// PortCombatMisc.cs, StatusEffectPickup.Set in RunPickups.cs.
namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class PlayerStatusEffects
    {
        public PlayerStatusEffects()
        {
            this.statusEffects = new Dictionary<EStatusEffect, StatusEffect>();
            this.bleedInterval = 0.5f;
            this.poisonInterval = 1f;
            Pickup.A_PickupTriggered += this.OnPickupTriggered;
            LevelupScreen.A_LevelUpClose += this.OnLevelupScreenDone;
        }

        public void OnDestroy()
        {
            Pickup.A_PickupTriggered -= this.OnPickupTriggered;
            LevelupScreen.A_LevelUpClose -= this.OnLevelupScreenDone;
        }

        public bool HasStatusEffect(EStatusEffect effect)
        {
            return this.statusEffects.ContainsKey(effect);
        }

        public void TestPickup(EPickup ePickup)
        {
            this.OnPickupTriggered(ePickup);
        }

        public void SlowPlayer(float time)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Slow, MyTime.time + time, new[]
            {
                new StatModifier { stat = EStat.MoveSpeedMultiplier, modification = 0.5f, modifyType = EStatModifyType.Multiplication },
            }), time);
        }

        public void FreezePlayer(float time)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Freeze, MyTime.time + time, new[]
            {
                new StatModifier { stat = EStat.MoveSpeedMultiplier, modification = 0.075f, modifyType = EStatModifyType.Multiplication },
            }), time);
        }

        public void BleedPlayer(float duration)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Bleed, MyTime.time + duration, new StatModifier[0]), duration);
        }

        public void BossPoisonPlayer(float duration)
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.BossPoison, MyTime.time + duration, new StatModifier[0]), duration);
        }

        public void OnLevelupScreenDone()
        {
            this.AddNewEffect(new StatusEffect(EStatusEffect.Invulnerability, MyTime.time + 0.25f, new[]
            {
                new StatModifier { stat = EStat.DamageReductionMultiplier, modification = 1f, modifyType = EStatModifyType.Flat },
            }), 0.25f);
        }

        public void RemoveAllStatusEffects()
        {
            foreach (EStatusEffect eStatusEffect in this.statusEffects.Keys.ToList())
                this.RemoveStatusEffect(eStatusEffect);
        }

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

public partial class StatusEffectPickup
{
    public void Update()
    {
        this.timeLeft -= MyTime.deltaTime;
        if (this.timeLeft <= 0f)
        {
            Destroy(this.gameObject);
            return;
        }
        if (GameManager.Instance.GetPlayer() == null)
            return;
        if (!this.rotateToPlayerVelocity)
            return;
        Vector3 velocity = VectorExtensions.XZVector(GameManager.Instance.GetPlayerMovement().GetVelocity());
        if (velocity.sqrMagnitude < 1e-10f)
            return;
        this.transform.rotation = Quaternion.LookRotation(velocity);
    }

    public bool HasStatusEffect()
    {
        // Faithful to the native body: no GameManager means "true", and an already expired effect
        // is reported as present while a still running one is not. Weird, but that is the shipped code.
        if (GameManager.Instance == null)
            return true;
        if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(this.statusEffect)
            && GameManager.Instance.GetPlayerInventory().statusEffects.statusEffects[this.statusEffect].addedTime >= MyTime.time)
            return false;
        return GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(this.statusEffect);
    }

    public void OnDestroy()
    {
        Pickup.A_PickupTriggered -= this.OnPickupTriggered;
        if (this.sparksEffect != null)
            Destroy(this.sparksEffect);
    }
}

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{
    public static partial class DebuffFactory
    {
        public static void Init()
        {
            GameManager.A_StageStarted += Reset;
        }

        public static void Cleanup()
        {
            GameManager.A_StageStarted -= Reset;
        }

        public static void Reset()
        {
            foreach (ObjectPool<EnemyDebuff> pool in debuffPools.Values)
                pool.Clear();
            debuffPools.Clear();
        }
    }
}
