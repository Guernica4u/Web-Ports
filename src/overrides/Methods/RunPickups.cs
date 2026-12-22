using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Pickups;
using Utility;

// Hand-ported: pickups, pickup spawning/stacking, pickup orbs/status pickups and Borgar.
public partial class Pickup
{
    public void AddValue(int addValue)
    {
        this.value += addValue;
        this.A_ValueUpdated?.Invoke(this.value);
    }

    public void AddValue(Pickup other)
    {
        this.value += other.value;
        this.A_ValueUpdated?.Invoke(this.value);
    }

    public void Update()
    {
        if (this.animateRotation)
        {
            float y = (this.transform.eulerAngles.y + Time.deltaTime * this.floatRotationSpeed) * 0.017453292f;
            this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(0f, y, 0f));
        }
        if (this.animatePosition)
        {
            float length = this.floatOffset + this.floatOffset;
            float t = (Time.time + this.floatRandomOffset) * this.floatSpeed;
            float wrapped = Mathf.Clamp(t - Mathf.Floor(t / length) * length, 0f, length);
            float offset = this.floatOffset - Mathf.Abs(wrapped - this.floatOffset) - this.floatOffset * 0.5f;
            this.transform.position = this.startPosition + Vector3.up * offset;
        }
        if (!this.pickedUp) return;
        if (this.target != null)
        {
            Vector3 dir = (this.target.position - this.transform.position).normalized;
            this.transform.position += dir * (this.speed * MyTime.deltaTime);
            float maxSpeed;
            float accel;
            if (MyTime.finalSwarmTimer > 10f) { maxSpeed = 150f; accel = 4f; }
            else { maxSpeed = 50f; accel = 2.5f; }
            if (maxSpeed - 1f > this.speed)
            {
                float t = Mathf.Clamp01(accel * MyTime.deltaTime);
                this.speed = (maxSpeed - this.speed) * t + this.speed;
            }
        }
    }
}

public partial class PickupManager
{
    public PickupManager()
    {
        this.stackRadius = 0.5f;
        this.stackRadiusMin = 0.5f;
        this.stackRadiusMax = 8f;
        this.stackRadiusMaxTime = 900f;
        this.hoverHeight = Vector3.up * 2f;
        this.powerups = new EPickup[]
        {
            EPickup.Health, EPickup.Nuke, EPickup.Time, EPickup.Shield,
            EPickup.Rage, EPickup.Haste, EPickup.Stonks, EPickup.Magnet
        };
    }

    public bool CheckOverlap(EPickup ePickup, Vector3 pos, out Pickup overlappingPickup)
    {
        overlappingPickup = null;
        int count = Physics.OverlapSphereNonAlloc(pos, this.stackRadius, PickupManager.overlapResults, this.whatIsPickups);
        if (count <= 0) return false;
        for (int i = 0; i < count; i++)
        {
            Collider col = PickupManager.overlapResults[i];
            if (col == null) continue;
            Pickup pickup = col.GetComponent<Pickup>();
            overlappingPickup = pickup;
            if (pickup != null && pickup.ePickup == ePickup) return true;
        }
        return false;
    }

    public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
    {
        Vector3 pos = enemy.transform.position;
        int xpCount = 1;
        ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;
        if (itemInventory.items.TryGetValue(EItem.EchoShard, out ItemBase echoItem) && echoItem is ItemEchoShard echoShard)
            xpCount = echoShard.GetExtraShards() + 1;

        for (int i = 0; i < xpCount; i++)
        {
            if (ChallengesTracker.HasChallengeModifier("no_xp")) break;
            int xp = enemy.GetXp();
            Pickup xpPickup = this.SpawnPickup(EPickup.Xp, pos, i != 0 ? 1 : xp, true, 0f);
            if (xpPickup != null && i != 0)
            {
                XpVisuals visuals = xpPickup.GetComponent<XpVisuals>();
                if (visuals == null) break;
                visuals.SetEchoXp();
            }
        }

        if (!EnemyManager.Instance.IsFinalSwarm() && this.numPowerupsOnMap < PickupManager.maxPowerupsOnMap)
        {
            if (this.GetPowerupDropChance(enemy) > MyRandom.random.NextDouble())
            {
                EPickup ePickup = this.powerups[MyRandom.random.Next(0, this.powerups.Length)];
                EffectManager.Instance.SpawnPickupOrb(ePickup, enemy.GetCenterPosition());
                this.lastPowerupAtTime = MyTime.time;
            }
        }

        if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(EStatusEffect.Stonks))
            EffectManager.Instance.GoldBurstEffect(enemy.transform.position);
    }

    public Pickup SpawnPickup(EPickup ePickup, Vector3 pos, int value, bool useRandomOffsetPosition = true, float pickupDelay = 0f)
    {
        pos = RaycastUtility.RayToGround(pos, 9999f);
        pos += this.hoverHeight;
        if (useRandomOffsetPosition)
            pos += VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere.normalized);

        Pickup pickup;
        switch (ePickup)
        {
            case EPickup.Xp:
                if (this.CheckOverlap(EPickup.Xp, pos, out Pickup overlappingXp))
                {
                    overlappingXp.AddValue(value);
                    return overlappingXp;
                }
                pickup = this.xpList != null ? this.xpList.AddPickup(pos) : null;
                break;
            case EPickup.Gold:
                if (this.CheckOverlap(EPickup.Gold, pos, out Pickup overlappingGold))
                {
                    overlappingGold.AddValue(value);
                    return null;
                }
                pickup = this.goldList != null ? this.goldList.AddPickup(pos) : null;
                break;
            default:
                GameObject go = PoolManager.Instance.powerupPool.Get();
                if (go == null)
                    throw new Exception("Pickup is null? Need to fix this, shouldn't try to spawn a new powerup if max limit is already reached");
                go.GetComponent<GenericPowerupPrefab>().Set(ePickup);
                pickup = go.GetComponent<Pickup>();
                break;
        }
        if (pickup != null) pickup.Set(pos, value, pickupDelay);
        return pickup;
    }

    public Pickup SpawnPooledPickup(EPickup ePickup)
    {
        if (PoolManager.Instance != null && PoolManager.Instance.powerupPool != null)
        {
            GameObject go = PoolManager.Instance.powerupPool.Get();
            if (go == null)
                throw new Exception("Pickup is null? Need to fix this, shouldn't try to spawn a new powerup if max limit is already reached");
            GenericPowerupPrefab prefab = go.GetComponent<GenericPowerupPrefab>();
            if (prefab != null)
            {
                prefab.Set(ePickup);
                return go.GetComponent<Pickup>();
            }
        }
        return null;
    }
}

public partial class PickupOrb
{
    public void Set(EPickup ePickup)
    {
        this.ePickup = ePickup;
        if (this.particleSystems != null)
        {
            foreach (ParticleSystem ps in this.particleSystems)
                if (ps != null) ps.startColor = MyColorUtility.PickupToColor(ePickup);
        }
        if (this.trail != null)
        {
            this.trail.startColor = MyColorUtility.PickupToColor(ePickup);
            this.trail.endColor = this.trail.startColor;
        }
        Vector3 dir = (Vector3.up + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.2f).normalized;
        if (this.rb != null) this.rb.AddForce(dir * 15f, ForceMode.Impulse);
    }
}

public partial class StatusEffectPickup
{
    public void Set()
    {
        if (GameManager.Instance == null)
        {
            if (this.pickupImpactEffect != null) this.pickupImpactEffect.transform.SetParent(null);
            Destroy(this.gameObject);
            return;
        }
        PlayerStatusEffects effects = GameManager.Instance.GetPlayerInventory().statusEffects;
        if (effects.HasStatusEffect(this.statusEffect))
        {
            StatusEffect active = effects.statusEffects[this.statusEffect];
            if (active.addedTime < MyTime.time)
            {
                if (this.pickupImpactEffect != null) this.pickupImpactEffect.transform.SetParent(null);
                Destroy(this.gameObject);
                return;
            }
        }

        MyPlayer player = GameManager.Instance.GetPlayer();
        if (player != null)
        {
            Vector3 pos = this.useFeetPosition
                ? GameManager.Instance.GetPlayerMovement().GetRbFeetPosition()
                : GameManager.Instance.GetPlayerMovement().transform.position;
            this.transform.position = pos;
            this.transform.SetParent(player.transform);
            if (this.sparksEffect != null)
            {
                this.sparksEffect.transform.SetParent(player.transform);
                this.sparksEffect.transform.localPosition = Vector3.zero;
            }
            if (this.pickupImpactEffect != null)
                this.pickupImpactEffect.transform.position = player.transform.position;
        }

        Pickup.A_PickupTriggered += this.OnPickupTriggered;
        this.timeLeft = PowerupConstants.GetTime(this.statusEffect);
    }
}

public partial class Borgar
{
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
        int maxHp = playerHealth.GetCombinedMaxHp();
        float healAmount = Mathf.Max((float)this.flatHeal, (float)maxHp * this.ratioHeal);
        playerHealth.Heal((float)(int)healAmount, true);
        this.DestroyBorgar();
        GameObject go = PoolManager.Instance.eatPool.Get();
        if (go != null)
        {
            go.transform.position = this.transform.position;
            go.SetActive(true);
        }
    }
}
