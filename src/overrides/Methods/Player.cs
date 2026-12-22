using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Xp_and_Levels;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace Assets.Scripts.Actors.Player
{
    public partial class MyPlayer
    {
        public void Start() { }   // the original only compares Instance with this and drops the result
        public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
        {
            if (dc.knockback <= 0f) return;
            this.playerMovement.PushPlayer(dc.direction * dc.knockback);
            Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), true);
            this.isInvincible = true;
            this.damageCooldownOverAtTime = MyTime.time + 0.15f;
        }
        public void OnCollisionStay(Collision other)
        {
            MyPlayer.A_Collided?.Invoke();
            if (this.isTeleporting || MyTime.paused || other.gameObject.layer != this.enemyLayer) return;
            if (this.enemyCooldowns.TryGetValue(other.gameObject, out float until) && until > MyTime.time) return;
            if (!EnemyManager.Instance.GetEnemy(other.collider, out Enemy enemy)) return;
            this.enemyCooldowns[other.gameObject] = MyTime.time + this.enemyAttackCooldown;
            GameManager.Instance.GetPlayerInventory().playerHealth.DamagePlayer(enemy, this.transform.position - other.GetContact(0).point, DcFlags.None);
            var expired = new List<GameObject>();
            foreach (var pair in this.enemyCooldowns) if (MyTime.time >= pair.Value) expired.Add(pair.Key);
            foreach (GameObject go in expired) this.enemyCooldowns.Remove(go);
            MyPlayer.A_CollidedEnemy?.Invoke();
        }
        public void RefreshSize(CharacterData characterData, Vector3 direction, float sizeMultiplier = 1f)
        {
            CapsuleCollider capsule = this.GetComponent<CapsuleCollider>();
            this.inventory = MapController.GetPlayerInventory(characterData);
            this.width = sizeMultiplier * characterData.colliderWidth;
            capsule.height = sizeMultiplier * characterData.colliderHeight;
            capsule.radius = sizeMultiplier * characterData.colliderWidth;
            this.feet.transform.position = this.transform.position + Vector3.down * capsule.height * 0.5f;
            this.head.transform.position = this.transform.position + Vector3.up * capsule.height * 0.5f;
            this.playerRenderer.transform.position = this.feet.transform.position;
            this.playerRenderer.transform.localScale = Vector3.one * sizeMultiplier;
            this.playerMovement.ResetState(this.character, direction);
            this.__field_baseMovementSpeed = this.playerMovement.movementValues.__field_maxRunSpeed;
        }
        public void UpdateSpawnDirectionBias()
        {
            float change = -1f;
            Vector3 v = this.playerMovement.GetVelocity();
            if (v.magnitude < 4f)
            {
                this.averageMovingDirection = Vector3.Lerp(this.averageMovingDirection, Vector3.zero, 0.02f);
                this.averageMovingDirectionShooting = Vector3.Lerp(this.averageMovingDirectionShooting, Vector3.zero, 0.06f);
            }
            else
            {
                change = 1f;
                this.averageMovingDirection += VectorExtensions.XZVector(v.normalized * 0.04f);
                this.averageMovingDirectionShooting += VectorExtensions.XZVector(v.normalized * 0.14f);
                if (this.averageMovingDirection.magnitude > this.maxVectorSize) this.averageMovingDirection = this.averageMovingDirection.normalized * this.maxVectorSize;
                if (this.averageMovingDirectionShooting.magnitude > this.maxVectorSizeShooting) this.averageMovingDirectionShooting = this.averageMovingDirectionShooting.normalized * this.maxVectorSizeShooting;
            }
            this.movingDirectionBias = Mathf.Clamp01(this.movingDirectionBias + change * this.biasMoveSpeed);
        }
    }
}
namespace Assets.Scripts.Managers
{
    public partial class MapController
    {
        public static bool HasPlayerInventory() { return MapController.inventory != null; }
    }
}
namespace Assets.Scripts.Inventory__Items__Pickups
{
    public partial class PlayerHealth
    {
        public PlayerHealth(PlayerStatsNew playerStats)
        {
            this.baseHp = 100f; this.baseShield = 25f; this.lvlHpMovingStatName = "LevelHp";
            this.minFallDamageSpeed = 30f; this.maxFallDamageSpeed = 140f;
            this.shieldRegenCooldownTime = 6f; this.checkDeadInterval = 1f; this.overhealRemovalFractionPerSecond = 0.03f;
            this.shieldHealingPerTick = 10f; this.healingPerMinute = 10f;
            this.maxIntervalsPerMinute = (int)Math.Round(1f / Time.fixedDeltaTime, MidpointRounding.AwayFromZero) * 60;
            this.maxHp = (int)playerStats.GetStat(EStat.MaxHealth);
            this.hp = this.maxHp;
            this.shield = 0f;
            this.maxShield = (int)playerStats.GetStat(EStat.Shield);
            this.shieldRechargeAtTime = MyTime.time + this.shieldRegenCooldownTime;
            this.UpdateRegenValues(playerStats.GetStat(EStat.HealthRegen));
            PlayerStatsNew.A_StatUpdate += this.OnStatUpdate;
            PlayerMovement.A_Landed += this.OnPlayerLanded;
            Pickup.A_PickupTriggered += this.OnPickup;
            Enemy.A_Damage += this.OnEnemyDamaged;
            PlayerXp.A_LevelUp += this.OnLevelUp;
        }
        public bool CanHeal() { return this.hp < this.maxHp && this.hp > 0; }
        public bool CanLifesteal() { return this.hp < this.maxHp || this.maxOverheal > this.overheal; }
        public void Damage(DamageContainer dc, bool ignoreShield)
        {
            PlayerHealth.A_DamagePlayerCalled?.Invoke();
            if (this.hp <= 0 || this.damageCooldown > 0.1f || MyPlayer.Instance.isTeleporting || this.CheckStopDamage(dc, ignoreShield)) { PlayerHealth.A_StoppedDamage?.Invoke(); return; }
            this.Retaliate(dc);
            if (dc.damage <= 0f) return;
            bool shieldDamage = false;
            if (this.shield > 0f && !ignoreShield)
            {
                this.shield = (int)Mathf.Max(this.shield - dc.damage, 0f);
                shieldDamage = true;
            }
            else
            {
                float left = dc.damage;
                if (this.overheal > 0f)
                {
                    left -= this.overheal;
                    this.overheal = Mathf.Clamp(this.overheal - dc.damage, 0f, this.maxOverheal);
                }
                if (left > 0f) this.hp = (int)Mathf.Max(this.hp - left, 0f);
                if (this.hp <= 0 && MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.ZaWarudo))
                {
                    MyPlayer.Instance.inventory.statusEffects.AddNewEffect(new StatusEffect(EStatusEffect.TimeFreeze, ItemZaWarudo.freezeTime + MyTime.time, new StatModifier[0]), ItemZaWarudo.freezeTime);
                    MyPlayer.Instance.inventory.itemInventory.RemoveItem(EItem.ZaWarudo, true);
                    this.hp = this.maxHp;
                }
            }
            if (this.hp <= 0) this.PlayerDied();
            if (dc.damageSource == "Enemy") this.damageCooldown = PlayerStats.GetStat(EStat.DamageCooldownMultiplier) * 0.15f;
            if (!PlayerHealth.selfDamageSources.Contains(dc.damageSource)) this.shieldRechargeAtTime = MyTime.time + this.shieldRegenCooldownTime;
            PlayerHealth.A_TakeDamage?.Invoke(this, dc, shieldDamage);
        }
        public int Heal(float amount, bool allowOverheal = true)
        {
            if (MyPlayer.Instance == null || MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Bleed)) return 0;
            float total = PlayerStats.GetStat(EStat.HealingMultiplier) * amount + this.leftOverHeal;
            int whole = Mathf.FloorToInt(total);
            this.leftOverHeal = total - whole;
            if (whole <= 0) return 0;
            if (allowOverheal && this.hp >= this.maxHp && this.maxOverheal > this.overheal)
            {
                this.overheal = Mathf.Clamp(this.overheal + whole, 0f, this.maxOverheal);
                PlayerHealth.A_Heal?.Invoke(this, whole, false);
                return whole;
            }
            if (this.hp >= this.maxHp || this.hp <= 0) return 0;
            int before = this.hp;
            this.hp = Mathf.Clamp(this.hp + whole, 0, this.maxHp);
            PlayerHealth.A_Heal?.Invoke(this, whole, false);
            return this.hp - before;
        }
        public void Retaliate(DamageContainer dc)
        {
            if (dc.enemy == null) return;
            int thorns = (int)PlayerStats.GetStat(EStat.Thorns);
            if (thorns <= 0) return;
            dc.enemy.DamageFromPlayerOther(WeaponUtility.GetDamageContainer(null, thorns, 1f, PlayerHealth.thornsDamageSource, -dc.direction, dc.enemy));
            EffectManager.Instance.EnemyHitEffect(dc.enemy.GetCenterPosition(), Vector3.zero, true, PlayerHealth.thornsDamageSource, null, true);
        }
        public void Tick()
        {
            if (this.damageCooldown > 0f)
            {
                this.damageCooldown -= MyTime.fixedDeltaTime;
                if (this.damageCooldown <= 0f) PlayerHealth.A_CooldownOver?.Invoke();
            }
            int stolen = this.Heal(this.lifestealHeal, true);
            this.lifestealHeal = 0;
            if (stolen > 0) PlayerHealth.A_LifestealHealing?.Invoke(stolen);

            this.healingTime += MyTime.fixedDeltaTime;
            if (this.healingTime >= this.healInterval)
            {
                this.healingTime -= this.healInterval;
                this.healingValue += this.healPerInterval;
                if (this.healingValue >= 1f)
                {
                    int n = Mathf.FloorToInt(this.healingValue);
                    this.healingValue -= n;
                    this.Heal(n, false);
                }
                else if (this.healingValue <= -1f)
                {
                    int n = Mathf.FloorToInt(this.healingValue);
                    this.healingValue -= n;
                    int damage = Mathf.Abs(this.hp + n <= 0 ? 1 - this.hp : n);   // negative regen never kills
                    if (this.hp - damage >= 1 && damage > 0)
                        this.DamagePlayerExternal(damage, 0f, Vector3.zero, true, "HealthRegen", DcFlags.BypassAll, EDamageEffect.None, null);
                }
            }
            if (MyTime.time >= this.shieldRechargeAtTime && this.maxShield > this.shield)
            {
                float gain = this.shieldHealingPerTick * MyTime.fixedDeltaTime;
                this.shield = Mathf.Clamp(this.shield + gain, 0f, this.maxShield);
                PlayerHealth.A_Heal?.Invoke(this, gain, true);
            }
            if (this.overheal > 0f)
            {
                this.overheal = Mathf.Clamp(this.overheal - this.maxOverheal * this.overhealRemovalFractionPerSecond * MyTime.fixedDeltaTime, 0f, this.maxOverheal);
                PlayerHealth.A_OverhealUpdate?.Invoke(this);
            }
            if (this.nextCheckDeadTime > MyTime.time) return;
            this.nextCheckDeadTime = MyTime.time + this.checkDeadInterval;
            if (this.hp <= 0 && !GameManager.Instance.__field_isGameOver) this.PlayerDied();
        }
    }
}
namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class PlayerStatsNew
    {
        public PlayerStatsNew(PlayerInventory inventory, bool ignoreShopItems = false)
        {
            this.queuedUpdateStats = new HashSet<EStat>();
            this.statsToUpdateBuffer = new List<EStat>();
            this.ignoreShopItems = ignoreShopItems;
            this.playerInventory = inventory;
            this.stats = new Dictionary<EStat, float>();
            this.rawStats = new Dictionary<EStat, float>();
            this.statValuesMap = new Dictionary<EStat, StatComponents>();
            this.statToShopItems = new Dictionary<EStat, HashSet<EShopItem>>();
            foreach (EStat s in Enum.GetValues(typeof(EStat)))
            {
                this.stats.Add(s, GetBaseValue(s));
                this.rawStats.Add(s, GetBaseValue(s));
                this.statToShopItems[s] = new HashSet<EShopItem>();
                this.statValuesMap[s] = new StatComponents();
            }
            foreach (EStat s in Enum.GetValues(typeof(EStat))) this.UpdateStat(s);
            PlayerStatusEffects.A_StatusModifiedStat += this.QueueUpdateStat;
            TomeInventory.A_TomeUpgrade += this.QueueUpdateStatTome;
            StatInventory.A_StatsChanged += this.QueueUpdateStat;
            ItemInventory.A_StatsChanged += this.QueueUpdateStat;
            PassiveAbility.A_StatModified += this.QueueUpdateStat;
        }
        public static float GetBaseValue(EStat stat)
        {
            switch ((int)stat)
            {
                case 0: return 100f;
                case 1: return 10f;
                case 5: case 18: return 0.01f;
                case 26: return 7f;
                case 29: return 5f;
                case 8: case 9: case 10: case 11: case 12: case 15: case 19: case 20: case 21: case 22: case 23: case 24: case 25:
                case 31: case 32: case 33: case 34: case 39: case 40: case 41:
                case 48: case 49: case 50: case 51: case 52: case 53: case 54: case 55: case 56: return 1f;
                default: return 0f;
            }
        }
        private static void Apply(StatModifier m, EStat stat, ref float flat, ref float add, ref float mult)
        {
            if (m.stat != stat) return;
            float v = m.GetModificationTotal(1);
            if (m.modifyType == EStatModifyType.Flat) flat += v;
            else if (m.modifyType == EStatModifyType.Addition) add += v;
            else if (m.modifyType == EStatModifyType.Multiplication) mult *= v;
        }
        // (base + flat) * (1 + additions) * multipliers; the end of this one comes from the machine code, the lifter lost it
        public void UpdateStat(EStat stat)
        {
            float start = GetBaseValue(stat), flat = 0f, add = 0f, mult = 1f;
            PlayerInventory inv = this.playerInventory;
            foreach (StatModifier m in inv.characterData.statModifiers) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.tomeInventory.statToTomes.TryGetValue(stat, out HashSet<ETome> tomes))
                foreach (ETome t in tomes) Apply(inv.tomeInventory.tomeUpgrade[t], stat, ref flat, ref add, ref mult);
            foreach (ItemBase item in inv.itemInventory.items.Values)
                if (item.statModifiers.TryGetValue(stat, out StatModifiersContainer c)) foreach (StatModifier m in c.GetModifiers()) Apply(m, stat, ref flat, ref add, ref mult);
            foreach (StatusEffect effect in inv.statusEffects.statusEffects.Values)
                foreach (StatModifier m in effect.modifiers) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.statInventory.permanentChanges.TryGetValue(stat, out List<StatModifier> permanent)) foreach (StatModifier m in permanent) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.statInventory.temporaryChanges.TryGetValue(stat, out List<TemporaryStat> temporary)) foreach (TemporaryStat t in temporary) Apply(t.modifier, stat, ref flat, ref add, ref mult);
            foreach (StatModifier m in inv.statInventory.movingStats.Values) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.passiveAbility != null && inv.passiveAbility.statModifiers.TryGetValue(stat, out StatModifiersContainer p)) foreach (StatModifier m in p.GetModifiers()) Apply(m, stat, ref flat, ref add, ref mult);

            float v = (start + flat) * (1f + add) * mult;
            this.rawStats[stat] = v;
            if (stat == EStat.MaxHealth) v = Mathf.Clamp(v, 1f, 2.1474836e9f);
            else if (stat == EStat.Armor) v = v / (v + 0.75f) * 0.999f;
            else if (stat == EStat.Evasion) v = v / (v + 1f) * 0.999f;
            this.stats[stat] = v;
            StatComponents parts = this.statValuesMap[stat];
            parts.__field_baseValue = start + flat;
            parts.__field_additiveValue = 1f + add;
            parts.__field_multiplicativeValue = mult;
            PlayerStatsNew.A_StatUpdate?.Invoke(stat);
        }
    }
}
namespace Inventory__Items__Pickups.Xp_and_Levels
{
    public partial class PlayerXp
    {
        public int GetXpInt() { return Mathf.FloorToInt(this.xp); }
        public void AddXp(int amount)
        {
            float gained = amount * Mathf.Clamp(PlayerStats.GetStat(EStat.XpIncreaseMultiplier), 0f, PlayerXp.maxXpMultiplier);
            int whole = Mathf.FloorToInt(gained);
            this.leftOverXp += gained - whole;
            int extra = Mathf.FloorToInt(this.leftOverXp);
            if (extra > 0) { this.leftOverXp -= extra; whole += extra; }
            this.xp += whole;
            PlayerXp.A_XpAdded?.Invoke(this, whole);
            int reached = XpUtility.XpToLevel(this.xp);
            if (reached <= this.level) return;
            this.level = reached;
            PlayerXp.A_LevelUp?.Invoke(this.level);
        }
    }
}
public partial class PlayerInventory
{
    public void AddUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, ERarity rarity)
    {
        if (upgradable is TomeData tome) this.tomeInventory.AddTome(tome, upgradeOffer, rarity);
        else if (upgradable is WeaponData weapon) this.weaponInventory.AddWeapon(weapon, upgradeOffer);
    }
    public void ChangeGold(int amount)
    {
        if (this.hasHitGoldCap) return;
        float change = amount <= 0 ? amount : this.playerStats.GetStat(EStat.GoldIncreaseMultiplier) * amount;
        if (change > 0f)
        {
            if ((int)Math.Round((double)change, MidpointRounding.AwayFromZero) + PlayerInventory.goldThisFrame > PlayerInventory.maxGoldPerFrame)
            {
                this.hasHitGoldCap = true;
                change = PlayerInventory.maxGoldPerFrame - PlayerInventory.goldThisFrame;
            }
            PlayerInventory.goldThisFrame += Mathf.FloorToInt(change);
        }
        this.__field_gold = Mathf.Min(this.__field_gold + change, 2.1474836e9f);
        int before = this.__field_goldInt;
        this.__field_goldInt = (int)Math.Min(Math.Floor((double)this.__field_gold), int.MaxValue);
        PlayerInventory.A_GoldChange?.Invoke(this, this.__field_goldInt - before);
    }
}
public partial class PlayerInput
{
    public InputState GetInputState()
    {
        return new InputState(this.moveHorizontal, this.moveVertical, this.cameraRotation.y, this.cameraRotation.x, this.jumping, this.sliding, this.holdingJump, this.holdingWallrun);
    }
    private static void SetMovement(PlayerMovement pm, InputState s)
    {
        pm.inputState = s;
        pm.x = s.moveHorizontal;
        pm.y = s.moveVertical;
        pm.jumping = s.jumping;
        pm.crouching = s.crouching;
    }
    public void OnPlayerDied() { SetMovement(MyPlayer.Instance.playerMovement, default(InputState)); }
    public void FixedUpdate()
    {
        if (!GameManager.Instance.isPlaying || MyPlayer.Instance == null || MyPlayer.Instance.playerMovement == null || MyTime.paused) return;
        if (!MyPlayer.Instance.IsDead() && !ChallengesTracker.HasChallengeModifier("no_movement")) SetMovement(MyPlayer.Instance.playerMovement, this.GetInputState());
        MyPlayer.Instance.playerMovement.MovementTick();
        if (this.interacting) this.detectInteractables.TryInteract();
        if (this.currentJumpBufferTick < this.jumpBufferTicks)
        {
            this.currentJumpBufferTick++;
            if (this.currentJumpBufferTick >= this.jumpBufferTicks) this.jumping = false;
        }
        this.interacting = false;
    }
    public void SetSpawnDirection(Vector3 direction, float pitch = 0f)
    {
        this.cameraRotation = this.desiredCameraRotation = new Vector3(pitch, Quaternion.LookRotation(direction).eulerAngles.y, 0f);
    }
    public void ManualRotation()
    {
        var controls = SaveManager.__field_Instance.config.cfControlSettings;
        float sensitivity = controls.sensitivity, pad = controls.controller_sensitivity * Time.deltaTime * 50f;
        float yaw = Input.GetAxis(this.stringMouseX) * sensitivity + MyInputManager.GetPlayer().GetAxis(MyInputManager.LookHorizontal) * pad;
        float pitch = -Input.GetAxis(this.stringMouseY) * sensitivity + MyInputManager.GetPlayer().GetAxis(MyInputManager.LookVertical) * pad;
        if (controls.rotate_camera_with_arrow_keys == 1)
        {
            yaw += Input.GetKey(KeyCode.LeftArrow) ? -3f : Input.GetKey(KeyCode.RightArrow) ? 3f : 0f;
            pitch += Input.GetKey(KeyCode.UpArrow) ? 3f : Input.GetKey(KeyCode.DownArrow) ? -3f : 0f;
        }
        if (controls.inverted_horizontal_axis == 1) yaw = -yaw;
        if (controls.inverted_vertical_axis == 1) pitch = -pitch;
        if (ChallengesTracker.HasChallengeModifier("inverted_controls")) { yaw = -yaw; pitch = -pitch; }
        this.desiredCameraRotation = new Vector3(Mathf.Clamp(this.desiredCameraRotation.x + pitch, -40f, 75f), this.desiredCameraRotation.y + yaw, 0f);
        float smoothing = this.GetCameraSmoothing();
        if (smoothing <= 0f) { this.cameraRotation = this.desiredCameraRotation; return; }
        float speed = this.cameraSmoothingMin + (this.cameraSmoothingMax - this.cameraSmoothingMin) * (1f - smoothing);
        this.cameraRotation = Vector3.Lerp(this.cameraRotation, this.desiredCameraRotation, Time.deltaTime * speed * 20f);
    }
}
public partial class PlayerCamera
{
    public void CheckFadeObjects(Ray ray, float distance, float radius)
    {
        ray.origin += ray.direction * (radius + 0.25f);
        foreach (RaycastHit hit in Physics.SphereCastAll(ray, radius, distance + radius, GameManager.Instance.whatIsCameraCollision))
            if (hit.collider.gameObject.CompareTag("CameraFade")) PlayerCamera.A_CameraFadeObjectEnter?.Invoke(hit.collider.gameObject);
    }
    public void DeathCam()
    {
        Transform player = MyPlayer.Instance.transform;
        Vector3 focus = player.position + MyPlayer.Instance.playerRenderer.transform.up * 0.55f;
        this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.LookRotation(focus - this.transform.position, player.up), Time.deltaTime * 5f);
        this.transform.position = Vector3.Lerp(this.transform.position, focus + Vector3.up * 4.5f, Time.deltaTime * 0.5f);
    }
    public Vector3 GetCameraPosition()
    {
        Vector3 head = this.GetPlayerHeadPosition();
        float zoomOut = Mathf.Clamp(MyTime.runTimer / 1320f, 0f, 1.5f);   // the camera backs off as the run goes on
        if (MapController.isFinalBossStage && !GameManager.Instance.IsFinalBossDead()) zoomOut *= 0.5f;
        float fov = this.camera.fieldOfView;
        float distance = zoomOut * this.maxExtraZoomoutDistance + this.offset3rdPerson.z + (fov < 90f ? (90f - fov) / 5f : (90f - fov) / 10f);
        Vector3 back = -this.transform.forward * distance;
        Ray ray = new Ray(head, back.normalized);
        float length = back.magnitude - this.cameraRadius, nearest = float.MaxValue;
        foreach (RaycastHit hit in Physics.SphereCastAll(ray, this.cameraRadius, length, GameManager.Instance.whatIsCameraCollision))
        {
            GameObject go = hit.collider.gameObject;
            if (go.CompareTag("CameraFade") || go.CompareTag("CameraIgnore") || go.CompareTag("Ignore") || hit.collider.isTrigger || go.CompareTag("Interactable")) continue;
            if (hit.distance < nearest) distance = nearest = hit.distance;
        }
        this.CheckFadeObjects(ray, length, 6f);
        this.currentZ = Mathf.Lerp(this.currentZ, distance, Time.deltaTime * 30f);
        return head + Vector3.up - this.transform.forward * this.currentZ + Vector3.down * this.currentBob;
    }
    public void PortalCamera()
    {
        if (this.isPortalCameraFocusingPlayer || this.portal == null)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, this.GetCameraPosition(), Time.deltaTime * 5f);
            this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.Euler(MyPlayer.Instance.playerInput.cameraRotation), Time.deltaTime * 5f);
            return;
        }
        Vector3 goal = this.portal.position + this.portal.forward * (this.offset3rdPerson.z + 3f) + Vector3.up * this.offset3rdPerson.y;
        this.transform.position = Vector3.Lerp(this.transform.position, goal, Time.deltaTime * 0.9f);
        this.transform.LookAt(this.portal);
    }
}
public partial class PlayerRenderer
{
    public void SetCharacter(CharacterData characterData, PlayerInventory inventory, Vector3 spawnDir)
    {
        this.hatTransform.SetParent(null);
        this.characterData = characterData;
        if (this.rendererObject != null) UnityEngine.Object.Destroy(this.rendererObject);
        this.animator = null;
        if (characterData == null) return;
        var preferences = SaveManager.__field_Instance.config.preferences;
        this.skinData = DataManager.Instance.GetSkin(characterData.eCharacter, (int)preferences.characterSkins[characterData.eCharacter]);
        this.desiredLookRotation = Quaternion.identity;
        if (spawnDir != Vector3.zero) this.transform.rotation = this.desiredLookRotation = Quaternion.LookRotation(spawnDir);
        this.lastValidMoveDirection = spawnDir;
        if (characterData.prefab == null) return;
        this.rendererObject = UnityEngine.Object.Instantiate<GameObject>(characterData.prefab, this.transform);
        this.rendererObject.transform.localPosition = Vector3.zero;
        this.rendererObject.transform.localRotation = Quaternion.identity;
        this.animator = this.rendererObject.GetComponent<Animator>();
        this.renderer = this.rendererObject.GetComponentInChildren<SkinnedMeshRenderer>();
        this.SetSkin(this.skinData);
        if (this.rendererObject.layer != LayerMask.NameToLayer("Player"))
            foreach (Transform t in this.rendererObject.GetComponentsInChildren<Transform>())
            {
                string n = t.gameObject.name.ToLower();
                if (n == "torso") this.torso = t;
                if (n == "hips" || n == "root") this.hips = t;
            }
        this.SetHat(DataManager.Instance.GetHat(preferences.GetCharacterHat(characterData.eCharacter)));
        this.A_CharacterSet?.Invoke(characterData);
    }
    public void SetHat(HatData hatData)
    {
        this.currentHat = hatData;
        if (this.characterData.meshDefault != null) this.renderer.sharedMesh = this.characterData.meshDefault;
        foreach (Transform t in this.rendererObject.GetComponentsInChildren<Transform>())
        {
            string n = t.gameObject.name.ToLower();
            if (n != "head" && n != "neck") continue;
            this.hatTransform.SetParent(t);
            this.hatTransform.localPosition = Vector3.zero;
            this.hatTransform.localRotation = Quaternion.identity;
            break;
        }
        this.hatTransform.gameObject.SetActive(hatData != null);
        if (hatData == null) return;
        this.hatFilter.sharedMesh = hatData.mesh;
        this.hatRenderer.material = hatData.material;
        HatOrientation o = hatData.orientations.Find(x => x.character == this.characterData.eCharacter);
        if (o == null) return;
        this.hatTransform.localPosition = o.pos;
        this.hatTransform.localRotation = Quaternion.Euler(o.rot);
        this.hatTransform.localScale = o.scale;
        if (o.meshForHat == EMeshForHat.Low) this.renderer.sharedMesh = this.characterData.meshLow;
        else if (o.meshForHat == EMeshForHat.Lowest) this.renderer.sharedMesh = this.characterData.meshLowest;
    }
    public void SetMaterial(Material mat)
    {
        foreach (Renderer r in this.GetComponentsInChildren<Renderer>())
        {
            if (r.GetComponent<ParticleSystem>() != null) continue;
            Material[] list = r.materials;
            for (int i = 0; i < list.Length; i++) list[i] = mat;
            r.materials = list;
        }
    }
    // The original has a second branch for shader level 45 and up (MK Toon properties); WebGL 2 is always 35, so it takes this one.
    public void SetSkin(SkinData skinData)
    {
        this.CreateMaterials(skinData.materials.Length);
        for (int i = 0; i < this.activeMaterials.Length; i++)
        {
            Material from = skinData.materials[i], to = this.activeMaterials[i];
            if (from.mainTexture != null) to.SetTexture("_MainTex", from.mainTexture);
            if (to.HasProperty("_Color")) to.SetColor("_Color", from.color);
        }
    }
    public void Update()
    {
        if (this.activeMaterials == null) return;
        if (PlayerCamera.Instance != null && PlayerCamera.Instance.cameraState == PlayerCamera.ECameraState.Portal) return;
        PlayerMovement pm = this.playerMovement;
        if (pm == null || this.animator == null || this.animator.speed <= 0f || MyTime.paused || this.rendererObject == null) return;
        if (this.isDamageFlash && MyTime.time > this.resetMaterialTime) this.ResetMaterial();
        this.transform.position = pm.feet.position;
        Vector3 wish = pm.GetWishDir();
        if (ChallengesTracker.HasChallengeModifier("no_movement")) wish = Quaternion.Euler(0f, MyPlayer.Instance.playerInput.cameraRotation.y, 0f) * Vector3.forward;

        bool climbing = pm.climbCancel < pm.climbCancelTicks;
        if (pm.x != 0f || pm.y != 0f || climbing) { this.animator.SetBool("moving", true); this.moving = true; }
        else if (this.moving) { this.stoppedMovingAtTime = MyTime.time; this.moving = false; }
        else if (MyTime.time >= this.movingToIdleTimeout + this.stoppedMovingAtTime) this.animator.SetBool("moving", false);
        if (wish != Vector3.zero) { this.lastValidMoveDirection.x = wish.x; this.lastValidMoveDirection.z = wish.z; }

        this.smoothingMultiplier = 1f;
        Vector3 up = Vector3.up;
        if (PlayerMovement.Instance.IsGrinding())
        {
            up = ((Vector3)pm.rail.splineContainer.EvaluateUpVector(pm.progress)).normalized;
            Vector3 along = ((Vector3)pm.rail.splineContainer.EvaluateTangent(pm.progress) * pm.railDirectionMultiplier).normalized;
            this.lastValidMoveDirection.x = along.x;
            this.lastValidMoveDirection.z = along.z;
        }
        else if (climbing) up = (pm.__field_wallNormal + Vector3.up).normalized;
        else if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 51f, GameManager.Instance.whatIsGround) && !hit.collider.gameObject.CompareTag("CameraIgnore"))
        {
            this.smoothingMultiplier = 1f - Mathf.Clamp01((hit.distance - 1f) / 3f) * 0.95f;
            up = hit.normal;
        }
        this.smoothedNormal = Vector3.Lerp(this.smoothedNormal, up, Time.deltaTime * 14f * this.smoothingMultiplier);
        Vector3 look = Vector3.ProjectOnPlane(this.lastValidMoveDirection, this.smoothedNormal);
        if (look != Vector3.zero) this.desiredLookRotation = Quaternion.LookRotation(look, this.smoothedNormal);
        this.transform.rotation = this.desiredLookRotation;
        this.animator.SetBool("grounded", pm.IsTouchingGround() || climbing);
        this.animator.SetBool("jumping", pm.resetJumpCounter < 4);
        this.animator.SetBool("grinding", pm.IsGrinding() || (pm.__field_crouchState > 0 && MyTime.time > pm.jumpedTime + pm.jumpAnimationCooldownSlide && pm.resetJumpCounter >= 4));
    }
}
