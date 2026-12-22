using System.Collections;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5543

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups
{

    public partial class PlayerHealth
    {
        public static int maxMaxHp; // static @0x0
        public int hp; // 0x10
        public int maxHp; // 0x14
        public float overheal; // 0x18
        public float maxOverheal; // 0x1c
        public float shield; // 0x20
        public float maxShield; // 0x24
        public static Action<PlayerHealth, DamageContainer, bool> A_TakeDamage; // static @0x8
        public static Action<PlayerHealth, float, bool> A_Heal; // static @0x10
        public static Action<PlayerHealth> A_MaxValuesChanged; // static @0x18
        public static Action<PlayerHealth> A_OverhealUpdate; // static @0x20
        public static Action A_CooldownOver; // static @0x28
        public static Action A_Died; // static @0x30
        public static Action<Enemy> A_Evaded; // static @0x38
        public static Action<DamageContainer, bool> A_CheckStopDamage; // static @0x40
        [global::System.NonSerialized] public float baseHp; // 0x28
        [global::System.NonSerialized] public float baseShield; // 0x2c
        [global::System.NonSerialized] public string lvlHpMovingStatName; // 0x30
        [global::System.NonSerialized] public float minFallDamageSpeed; // 0x38
        [global::System.NonSerialized] public float maxFallDamageSpeed; // 0x3c
        public float fallDamageTakenAtTime; // 0x40
        public const string fallDamageSource = "fallDamage";
        public const string externalDamageSource = "Enemy";
        public static Action A_StoppedDamage; // static @0x48
        public static Action A_DamagePlayerCalled; // static @0x50
        public static HashSet<string> selfDamageSources; // static @0x58
        public static string thornsDamageSource; // static @0x60
        [global::System.NonSerialized] public float shieldRechargeAtTime; // 0x44
        [global::System.NonSerialized] public float shieldRegenCooldownTime; // 0x48
        public const float damageCooldownTime = 0.15f;
        public static Action<Enemy, int> A_LifestealProc; // static @0x68
        [global::System.NonSerialized] public int lifestealHeal; // 0x4c
        public static Action<int> A_LifestealHealing; // static @0x70
        [global::System.NonSerialized] public float leftOverHeal; // 0x50
        public const string healthRegenDamageSource = "HealthRegen";
        [global::System.NonSerialized] public float nextCheckDeadTime; // 0x54
        [global::System.NonSerialized] public float checkDeadInterval; // 0x58
        [global::System.NonSerialized] public float overhealRemovalFractionPerSecond; // 0x5c
        [global::System.NonSerialized] public float shieldHealingPerTick; // 0x60
        [global::System.NonSerialized] public float shieldHealingValue; // 0x64
        [global::System.NonSerialized] public float healingValue; // 0x68
        [global::System.NonSerialized] public float healingTime; // 0x6c
        [global::System.NonSerialized] public float healInterval; // 0x70
        [global::System.NonSerialized] public float healPerInterval; // 0x74
        [global::System.NonSerialized] public float healingPerMinute; // 0x78
        [global::System.NonSerialized] public int maxIntervalsPerMinute; // 0x7c
        [global::System.NonSerialized] public float damageCooldown; // 0x80
        // RVA: 0x42ACA0 VA: 0x18042ACA0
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
        // RVA: 0x428DD0 VA: 0x180428DD0
        public void OnDestroy()
        {
            Action<EStat> action11 = PlayerStatsNew.A_StatUpdate;
            Action<EStat> action12 = new Action<EStat>(this.OnStatUpdate);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<EStat> action13 = delegate1 as Action<EStat>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatsNew.A_StatUpdate = action13;
                Action<EStat> action14 = delegate1 as Action<EStat>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatsNew.A_StatUpdate = null;
            }
            Action<float> action15 = PlayerMovement.A_Landed;
            Action<float> action16 = new Action<float>(this.OnPlayerLanded);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<float> action17 = delegate2 as Action<float>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_Landed = action17;
                Action<float> action18 = delegate2 as Action<float>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_Landed = null;
            }
            Action<Pickup> action19 = Pickup.A_PickupTriggered;
            Action<Pickup> action110 = new Action<Pickup>(this.OnPickup);
            Delegate delegate3 = Delegate.Remove(action19, action110);
            if (delegate3 != null)
            {
                Action<Pickup> action111 = delegate3 as Action<Pickup>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action111;
                Action<Pickup> action112 = delegate3 as Action<Pickup>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamaged);
            Delegate delegate4 = Delegate.Remove(action21, action22);
            if (delegate4 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate4 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate4 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action113 = PlayerXp.A_LevelUp;
            Action<int> action114 = new Action<int>(this.OnLevelUp);
            Delegate delegate5 = Delegate.Remove(action113, action114);
            if (delegate5 != null)
            {
                Action<int> action115 = delegate5 as Action<int>;
                if (action115 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action115;
                Action<int> action116 = delegate5 as Action<int>;
                if (action116 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x4295D0 VA: 0x1804295D0
        public void OnPickup(Pickup pickup)
        {
            if (pickup == null)
            {
                throw new NullReferenceException();
            }
            if (pickup.ePickup == EPickup.Health)
            {
                int num1 = this.maxHp;
                float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
                float real2 = real1 * ((float)(num1) * 0.33f);
                float real3 = real1 * ((float)(num1) * 0.33f);
                int num2 = this.Heal((float)((real3 >= -2147483648f && real3 < 2147483648f ? unchecked((int)real3) : int.MinValue)), false);
            }
        }
        // RVA: 0x429980 VA: 0x180429980
        public void OnStatUpdate(EStat stat)
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 == null)
            {
                return;
            }
            if ((unchecked((int)(stat)) & -3) != 0)
            {
                if (stat != EStat.Overheal)
                {
                    if (stat != EStat.HealthRegen)
                    {
                        return;
                    }
                    this.UpdateRegenValues(0f); return;
                }
            }
            this.UpdateMaxValues();
        }
        // RVA: 0x4294C0 VA: 0x1804294C0
        public void OnLevelUp(int lvl)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj10 = myPlayer1.inventory;
                }
                else
                {
                    string text1 = this.lvlHpMovingStatName;
                    StatInventory statInventory1 = myPlayer1.inventory.statInventory;
                    StatModifier statModifier1 = new StatModifier();
                    if (statModifier1 != null)
                    {
                        statModifier1.modifyType = EStatModifyType.Flat;
                        statModifier1.stat = EStat.MaxHealth;
                        statModifier1.modification = (float)(lvl);
                        if (statInventory1 == null)
                        {
                            float real1 = (float)(lvl);
                        }
                        else
                        {
                            statInventory1.ChangeMovingStat(text1, statModifier1);
                            this.UpdateMaxValues(); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x42A730 VA: 0x18042A730
        public void UpdateRegenValues(float forceValue = 0.0f)
        {
            float real1;
            if (float.IsNaN(forceValue))
            {
                real1 = forceValue;
            }
            else if (!(forceValue == 0f || float.IsNaN(forceValue)))
            {
                real1 = forceValue;
            }
            else
            {
                float real2 = PlayerStats.GetStat(EStat.HealthRegen);
                real1 = real2;
            }
            this.healingPerMinute = real1;
            float real3 = global::WebPort.Raw.Abs(this.healingPerMinute);
            float real4 = (float)(this.maxIntervalsPerMinute);
            this.shieldHealingPerTick = (real1 * 2.5f > 25.0f ? real1 * 2.5f : 25.0f);
            float real5 = (real3 < real4 ? real3 : real4);
            float real6 = (real3 < real4 ? real3 : real4);
            this.healInterval = global::WebPort.Raw.Abs(60.0f / (float)((real6 >= -2147483648f && real6 < 2147483648f ? unchecked((int)real6) : int.MinValue)));
            float real7 = (this.healingPerMinute >= 0f) == false ? -1.0f : 1.0f;
            this.healingTime = 0.0f;
            this.healPerInterval = (global::WebPort.Raw.Abs(this.healingPerMinute)) / (float)((real5 >= -2147483648f && real5 < 2147483648f ? unchecked((int)real5) : int.MinValue)) * real7;
        }
        // RVA: 0x429640 VA: 0x180429640
        public void OnPlayerLanded(float speed)
        {
            object obj14;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_18042996d;
            }
            L_18042996c:
            throw new NullReferenceException();
            L_18042996d:
            if (MyPlayer.Instance.character != ECharacter.Calcium)
            {
                goto L_18042996f;
            }
            L_1804297ad:
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement.onRamp)
            {
                var obj10 = myPlayer2.playerMovement;
                return;
            }
            var obj11 = myPlayer2.playerMovement;
            goto L_180429970;
            L_18042996f:
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            if (MyPlayer.Instance.character == ECharacter.TonyMcZoom)
            {
                goto L_1804297ad;
            }
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.playerMovement.IsCrouching())
            {
                goto L_1804297ad;
            }
            MyPlayer myPlayer5 = MyPlayer.Instance;
            if (myPlayer5 == null)
            {
                throw new NullReferenceException();
            }
            if (MyPlayer.Instance.character == ECharacter.Spaceman)
            {
                return;
            }
            L_180429970:
            float real1 = this.minFallDamageSpeed;
            float real2 = PlayerStats.GetStat(EStat.JumpHeight);
            float real3 = this.maxFallDamageSpeed;
            float real4 = PlayerStats.GetStat(EStat.JumpHeight);
            if ((real2 + real1 > speed) == true)
            {
                return;
            }
            float real5 = (speed - (real2 + real1)) / (real4 + real3) * -80.0f;
            float real6 = (speed - (real2 + real1)) / (real4 + real3) * -80.0f;
            int num1 = 10 - (real6 >= -2147483648f && real6 < 2147483648f ? unchecked((int)real6) : int.MinValue);
            float real7 = PlayerStats.GetStat(EStat.FallDamageReduction);
            float real8 = real7 * (float)(num1);
            int num2 = this.hp;
            int num3 = num1 - (real8 >= -2147483648f && real8 < 2147483648f ? unchecked((int)real8) : int.MinValue);
            int num4 = num2 - (num1 - (real8 >= -2147483648f && real8 < 2147483648f ? unchecked((int)real8) : int.MinValue));
            int num5;
            if ((num2 - (num3)) > 1)
            {
                num5 = num3;
            }
            else
            {
                int num6 = this.hp;
                num5 = num6 - 1;
            }
            if (((float)(num5) >= 1.0f) == false)
            {
                float real9 = (float)(num5);
                float real10 = (float)(num1);
            }
            else
            {
                Vector3 vector31 = Vector3.up;
                float real11 = vector31.z;
                float real13 = Vector3.up.x;
                float real14 = Vector3.up.y;
                Vector3 vector32 = Vector3.up;
                (this).DamagePlayerExternal((float)(num5), 0f, new Vector3 { x = real13, y = real14, z = real11 }, false, "fallDamage", DcFlags.None, EDamageEffect.None, null);
            }
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            if (EffectManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            EffectManager.Instance.PlayerLandHard();
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real15 = MyTime.time;
            this.fallDamageTakenAtTime = real15;
        }
        // RVA: 0x42A520 VA: 0x18042A520
        public void UpdateMaxValues()
        {
            unsafe
            {
                GameManager gameManager1 = GameManager.Instance;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(gameManager1 == null))
                {
                    int num1 = this.maxHp;
                    float real1 = PlayerStats.GetStat(EStat.MaxHealth);
                    this.maxHp = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
                    float real2 = PlayerStats.GetStat(EStat.Shield);
                    int num2 = this.maxHp;
                    this.maxShield = (float)((real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue));
                    RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                    if (!(num2 <= PlayerHealth.maxMaxHp))
                    {
                        this.maxHp = PlayerHealth.maxMaxHp;
                    }
                    float real3;
                    if (1 != 0)
                    {
                        real3 = this.maxShield;
                    }
                    else
                    {
                        float real4 = this.maxShield;
                        real3 = real4;
                    }
                    float real5 = (float)(PlayerHealth.maxMaxHp);
                    if ((real3 > real5) != false)
                    {
                        float real6 = (float)(PlayerHealth.maxMaxHp);
                        this.maxShield = real6;
                    }
                    int num3 = this.maxHp;
                    int num4 = this.hp;
                    if (!(num4 <= num3))
                    {
                        this.hp = num3;
                    }
                    if (((this.shield) > (this.maxShield)) == false)
                    {
                        float real7 = this.shield;
                    }
                    else
                    {
                        float real8 = this.shield;
                        this.shield = this.maxShield;
                        var obj8 = this.maxShield;
                    }
                    int num5 = this.maxHp;
                    int num6 = this.Heal((float)(num5 - num1), true);
                    float real9 = PlayerStats.GetStat(EStat.Overheal);
                    float real10 = (float)(this.maxHp) * real9;
                    this.maxOverheal = (float)((real10 >= -2147483648f && real10 < 2147483648f ? unchecked((int)real10) : int.MinValue));
                    Action<PlayerHealth> action11 = PlayerHealth.A_MaxValuesChanged;
                    if (action11 != null)
                    {
                        action11.Invoke(this);
                    }
                }
                return;
            }
        }
        // RVA: 0x428180 VA: 0x180428180
        public void DamagePlayer(Enemy enemy, Vector3 direction, DcFlags flags = (DcFlags)0)
        {
            unsafe
            {
                if (this.CanTakeDamage())
                {
                    RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
                    var obj1 = direction.x;
                    float real1 = direction.z;
                    float real2 = direction.x;
                    float real3 = direction.y;
                    float real4 = direction.x;
                    float real5 = direction.y;
                    DamageContainer damageContainer1 = DamageUtility.GetPlayerDamage(enemy, new Vector3 { x = real2, y = real3, z = real1 }, flags);
                    this.Damage(damageContainer1, false);
                }
                return;
            }
        }
        // RVA: 0x427FD0 VA: 0x180427FD0
        public void DamagePlayerExternal(float damage, float knockback, Vector3 direction, bool ignoreShield = false, string damageSource = "Enemy", DcFlags flags = (DcFlags)0, EDamageEffect damageEffect = (EDamageEffect)0, Enemy enemy = default)
        {
            unsafe
            {
                if (!(this.CanTakeDamage()))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj10;
                    if (myPlayer1.inventory == null)
                    {
                        obj10 = myPlayer1.inventory;
                    }
                    else
                    {
                        PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
                        if (playerStatusEffects1 == null)
                        {
                            obj10 = myPlayer1.inventory;
                        }
                        else
                        {
                            if (playerStatusEffects1.HasStatusEffect(EStatusEffect.Invulnerability))
                            {
                                return;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
                            float real1 = direction.z;
                            var obj12 = direction.x;
                            float real2 = direction.x;
                            float real3 = direction.y;
                            float real4 = direction.x;
                            float real5 = direction.y;
                            DamageContainer damageContainer1 = DamageUtility.GetPlayerDamage(damage, knockback, new Vector3 { x = real2, y = real3, z = real1 }, null, damageSource, flags);
                            if (damageContainer1 != null)
                            {
                                damageContainer1.enemy = enemy;
                                damageContainer1.damageEffect = EDamageEffect.None;
                                if (damageSource == "Poison")
                                {
                                    damageContainer1.damageEffect = EDamageEffect.Poison;
                                }
                                this.Damage(damageContainer1, ignoreShield);
                                return;
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x428220 VA: 0x180428220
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
        // RVA: 0x4279F0 VA: 0x1804279F0
        public void CheckDamageCooldown(DamageContainer dc)
        {
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            if ((dc.damageSource) == ("Enemy"))
            {
                float real1 = PlayerStats.GetStat(EStat.DamageCooldownMultiplier);
                this.damageCooldown = real1 * 0.15f;
            }
        }
        // RVA: 0x427B40 VA: 0x180427B40
        public void CheckShieldRecharge(DamageContainer dc)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            if (dc != null)
            {
                HashSet<string> hashSet11 = PlayerHealth.selfDamageSources;
                if (hashSet11 != null)
                {
                    if (!(hashSet11.Contains(dc.damageSource)))
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real1 = MyTime.time + this.shieldRegenCooldownTime;
                        this.shieldRechargeAtTime = real1;
                    }
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x428DB0 VA: 0x180428DB0
        public void KillPlayer()
        {
            if (this.hp <= 0)
            {
                return;
            }
            this.hp = 0;
            this.PlayerDied(); return;
        }
        // RVA: 0x427C20 VA: 0x180427C20
        public bool CheckStopDamage(DamageContainer dc, bool ignoreShield)
        {
            unsafe
            {
                if (dc != null)
                {
                    byte num1 = unchecked((byte)(dc.flags));
                    if ((unchecked((sbyte)(num1)) & 4) == 0)
                    {
                        goto L_180427f0b;
                    }
                    L_180427ea3:
                    if ((unchecked((sbyte)(unchecked((byte)(dc.flags)))) & 1) == 0)
                    {
                        goto L_180427f0d;
                    }
                    L_180427f0a:
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        goto L_180427f0f;
                    }
                    goto L_180427f10;
                    L_180427f0f:
                    if (myPlayer1.inventory != null)
                    {
                        goto L_180427f11;
                    }
                    object obj10 = myPlayer1.inventory;
                    goto L_180427f12;
                    L_180427f11:
                    PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
                    if (playerStatusEffects1 != null)
                    {
                        goto L_180427f13;
                    }
                    obj10 = myPlayer1.inventory;
                    goto L_180427f14;
                    L_180427f13:
                    if (!(playerStatusEffects1.HasStatusEffect(EStatusEffect.TimeFreeze)))
                    {
                        goto L_180427f15;
                    }
                    L_180427ede:
                    int num2 = 1;
                    goto L_180427f16;
                    L_180427f15:
                    RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                    Action<DamageContainer, bool> action21 = PlayerHealth.A_CheckStopDamage;
                    if (action21 != null)
                    {
                        action21.Invoke(dc, ignoreShield);
                    }
                    num2 = (0f >= dc.damage) == true ? 1 : 0;
                    L_180427f16:
                    return unchecked((byte)(num2)) != 0;
                    L_180427f14:
                    L_180427f12:
                    L_180427f10:
                    goto L_180427f0e;
                    L_180427f0d:
                    Enemy enemy1 = dc.enemy;
                    RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
                    if (!(DamageUtility.CheckEvade(enemy1)))
                    {
                        goto L_180427f0a;
                    }
                    this.Evade(dc);
                    goto L_180427ede;
                    L_180427f0e:
                    goto L_180427f0c;
                    L_180427f0b:
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        AuraAttacks auraAttacks1 = myPlayer2.playerConstantAttacks;
                        if (auraAttacks1 != null)
                        {
                            AegisAttack aegisAttack1 = auraAttacks1.aegisAttack;
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            if (!(aegisAttack1 != null))
                            {
                                goto L_180427ea3;
                            }
                            MyPlayer myPlayer3 = MyPlayer.Instance;
                            if (myPlayer3 != null)
                            {
                                AuraAttacks auraAttacks2 = myPlayer3.playerConstantAttacks;
                                if (auraAttacks2 != null)
                                {
                                    if (auraAttacks2.aegisAttack == null)
                                    {
                                        obj10 = auraAttacks2.aegisAttack;
                                    }
                                    else
                                    {
                                        if (!auraAttacks2.aegisAttack.isActive)
                                        {
                                            var obj20 = auraAttacks2.aegisAttack;
                                            goto L_180427ea3;
                                        }
                                        byte num3 = unchecked((byte)(dc.flags));
                                        if ((unchecked((sbyte)(num3)) & 2) != 0)
                                        {
                                            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                            Color color1 = MyColorUtility.weakAegisColor;
                                            this.UseAegis(dc, color1, "Weak Block");
                                            byte num5 = unchecked((byte)(dc.flags));
                                            float real1 = (unchecked((sbyte)(num5)) & 8) != 0 ? dc.damage * 0.75f : dc.damage * 0.33f;
                                            dc.damage = real1;
                                            goto L_180427ea3;
                                        }
                                        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                        Color color2 = MyColorUtility.aegisColor;
                                        this.UseAegis(dc, color2, "Block");
                                        MyPlayer myPlayer4 = MyPlayer.Instance;
                                        if (myPlayer4 != null)
                                        {
                                            if (MyPlayer.Instance.character == ECharacter.Athena)
                                            {
                                                goto L_180427ede;
                                            }
                                            float real2 = dc.damage * 0.05f;
                                            dc.damage = real2;
                                            if ((real2 > 0f) != false)
                                            {
                                                dc.damage = (real2 > 1.0f ? real2 : 1.0f);
                                            }
                                            dc.knockback = 0.0f;
                                            goto L_180427ea3;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    L_180427f0c: ;
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x42A800 VA: 0x18042A800
        public void UseAegis(DamageContainer dc, Color color, string text = "Block")
        {
            float real1;
            float real2;
            float real3;
            Enemy enemy1;
            float real16;
            float real17;
            float real26;
            float real27;
            float real28;
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            EffectManager effectManager1 = EffectManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_18042aaa9;
            }
            L_18042aaa8:
            throw new NullReferenceException();
            L_18042aaa9:
            Transform transform1 = myPlayer1.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            if (effectManager1 == null)
            {
                throw new NullReferenceException();
            }
            float real5 = vector31.z;
            Color color1 = color;
            float real6 = vector31.x;
            float real7 = vector31.y;
            float real8 = vector31.z;
            float real9 = vector31.x;
            float real10 = vector31.y;
            effectManager1.PopupText(text, color1, new Vector3 { x = real6, y = real7, z = real8 }, 22);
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
            vector31 = transform2.position;
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            float real18;
            if (1 != 0)
            {
                float real12 = vector31.y;
                float real13 = vector31.x;
                float real14 = color1.a;
                float real15 = vector31.z;
                enemy1 = dc.enemy;
                real16 = vector31.x - dc.direction.x;
                real17 = vector31.y - dc.direction.y;
                real18 = vector31.z - dc.direction.z;
            }
            else
            {
                float real19 = vector31.y;
                float real20 = vector31.x;
                float real21 = color1.a;
                float real22 = vector31.z;
                Enemy enemy2 = dc.enemy;
                float real23 = vector31.x - dc.direction.x;
                float real24 = vector31.y - dc.direction.y;
                float real25 = vector31.z - dc.direction.z;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                enemy1 = enemy2;
                real16 = real23;
                real17 = real24;
                real18 = real25;
            }
            if (!(enemy1 != null))
            {
                real26 = real16;
                real27 = real17;
                real28 = real18;
            }
            else
            {
                if (dc.enemy == null)
                {
                    throw new NullReferenceException();
                }
                vector31 = dc.enemy.GetFeetPosition();
                float real29 = vector31.y;
                float real30 = vector31.x;
                float real31 = vector31.z;
                real26 = vector31.x;
                real27 = vector31.y;
                real28 = vector31.z;
            }
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            AuraAttacks auraAttacks1 = myPlayer3.playerConstantAttacks;
            if (auraAttacks1 == null)
            {
                throw new NullReferenceException();
            }
            if (auraAttacks1.aegisAttack == null)
            {
                throw new NullReferenceException();
            }
            auraAttacks1.aegisAttack.UseShield(new Vector3 { x = real26, y = real27, z = real28 });
            ControllerShaker.Shake(0, 0.3f, 0.1f);
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            MyStats.AddValue(EMyStat.aegisBlocks, 1.0f); return;
        }
        // RVA: 0x42AAE0 VA: 0x18042AAE0
        public bool WillDamageKill(DamageContainer dc, bool ignoreShield)
        {
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            if (!(ignoreShield))
            {
                if (((this.shield) > (0f)) != false)
                {
                    return false;
                }
                float real1 = this.shield;
            }
            return (0f >= (float)(this.hp) + this.overheal - dc.damage) == true;
        }
        // RVA: 0x42AAB0 VA: 0x18042AAB0
        public bool WillDamageKill(float damage, bool ignoreShield)
        {
            if (!(ignoreShield))
            {
                if (((this.shield) > (0f)) != false)
                {
                    return false;
                }
                float real1 = this.shield;
            }
            return (0f >= (float)(this.hp) + this.overheal - damage) == true;
        }
        // RVA: 0x4287C0 VA: 0x1804287C0
        public void Evade(DamageContainer dc)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj10;
                    if (myPlayer1.inventory == null)
                    {
                        obj10 = myPlayer1.inventory;
                    }
                    else
                    {
                        object obj12;
                        ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                        if (itemInventory1 == null)
                        {
                            obj10 = myPlayer1.inventory;
                        }
                        else if (itemInventory1.items == null)
                        {
                            obj10 = myPlayer1.inventory;
                            obj12 = itemInventory1.items;
                        }
                        else
                        {
                            bool flag1 = itemInventory1.items.ContainsKey(((global::Assets.Scripts.Inventory__Items__Pickups.Items.EItem)((int)(8))));
                            Color obj13;
                            if (!flag1)
                            {
                                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                obj13 = MyColorUtility.evadeColor;
                            }
                            else
                            {
                                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                obj13 = MyColorUtility.evadePhantomColor;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                            EffectManager effectManager1 = EffectManager.Instance;
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                Transform transform1 = myPlayer2.transform;
                                if (transform1 != null)
                                {
                                    Vector3 vector31 = transform1.position;
                                    if (effectManager1 == null)
                                    {
                                        float real1 = vector31.z;
                                        float real2 = vector31.y;
                                        float real3 = vector31.x;
                                    }
                                    else
                                    {
                                        float real4 = vector31.z;
                                        float real5 = vector31.x;
                                        float real6 = vector31.y;
                                        float real7 = vector31.z;
                                        float real8 = vector31.x;
                                        float real9 = vector31.y;
                                        effectManager1.PopupText("EVADE", obj13, new Vector3 { x = real5, y = real6, z = real7 }, 22);
                                        this.Retaliate(dc);
                                        MyPlayer myPlayer3 = MyPlayer.Instance;
                                        if (myPlayer3 != null)
                                        {
                                            if (myPlayer3.playerSfxs == null)
                                            {
                                                obj12 = myPlayer3.playerSfxs;
                                            }
                                            else
                                            {
                                                myPlayer3.playerSfxs.Evade(flag1);
                                                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                                                Action<Enemy> action11 = PlayerHealth.A_Evaded;
                                                if (action11 == null)
                                                {
                                                    return;
                                                }
                                                if (dc != null)
                                                {
                                                    action11.Invoke(dc.enemy);
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x429AC0 VA: 0x180429AC0
        public void Retaliate(DamageContainer dc)
        {
            if (dc.enemy == null) return;
            int thorns = (int)PlayerStats.GetStat(EStat.Thorns);
            if (thorns <= 0) return;
            dc.enemy.DamageFromPlayerOther(WeaponUtility.GetDamageContainer(null, thorns, 1f, PlayerHealth.thornsDamageSource, -dc.direction, dc.enemy));
            EffectManager.Instance.EnemyHitEffect(dc.enemy.GetCenterPosition(), Vector3.zero, true, PlayerHealth.thornsDamageSource, null, true);
        }
        // RVA: 0x428AB0 VA: 0x180428AB0
        public float GetDamageCooldown()
        {
            float real1 = PlayerStats.GetStat(EStat.DamageCooldownMultiplier);
            return real1 * 0.15f;
        }
        // RVA: 0x429320 VA: 0x180429320
        public void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
        {
            unsafe
            {
                int num1 = this.maxHp;
                int num2 = this.hp;
                if (!(num2 < num1))
                {
                    if (((this.maxOverheal) > (this.overheal)) == false)
                    {
                        float real1 = this.maxOverheal;
                        return;
                    }
                    float real2 = this.maxOverheal;
                }
                if (dc != null)
                {
                    goto L_1804294b5;
                }
                L_1804294b4:
                throw new NullReferenceException();
                L_1804294b5:
                if (dc.damageEffect != EDamageEffect.Bloodmark)
                {
                    float real3 = PlayerStats.GetStat(EStat.Lifesteal);
                    if ((0f >= real3) != true)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                        double real4 = Math.Floor((double)(real3));
                        float real5;
                        int num3;
                        if (1 != 0)
                        {
                            num3 = (real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue);
                            real5 = (float)((real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue));
                        }
                        else
                        {
                            int num4 = (real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue);
                            float real6 = (float)((real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue));
                            RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                            num3 = num4;
                            real5 = real6;
                        }
                        if (MyRandom.random == null)
                        {
                            throw new NullReferenceException();
                        }
                        double real7 = MyRandom.random.NextDouble();
                        int num5 = ((((double)(real3 - real5) > real7) == false) ? num3 : (num3 + 0x1));
                        this.lifestealHeal = this.lifestealHeal + num5;
                        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                        Action<Enemy, int> action21 = PlayerHealth.A_LifestealProc;
                        if (action21 != null)
                        {
                            action21.Invoke(enemy, num5);
                        }
                    }
                }
                return;
            }
        }
        // RVA: 0x42A330 VA: 0x18042A330
        public void TryLifestealHit(Enemy enemy, DamageContainer dc)
        {
            unsafe
            {
                float real1 = PlayerStats.GetStat(EStat.Lifesteal);
                if ((0f >= real1) == true)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                double real2 = Math.Floor((double)(real1));
                float real3;
                int num1;
                if (1 != 0)
                {
                    num1 = (real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue);
                    real3 = (float)((real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue));
                }
                else
                {
                    int num2 = (real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue);
                    float real4 = (float)((real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue));
                    RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                    num1 = num2;
                    real3 = real4;
                }
                if (MyRandom.random == null)
                {
                    throw new NullReferenceException();
                }
                double real5 = MyRandom.random.NextDouble();
                int num3 = ((((double)(real1 - real3) > real5) == false) ? num1 : (num1 + 0x1));
                this.lifestealHeal = this.lifestealHeal + num3;
                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                Action<Enemy, int> action21 = PlayerHealth.A_LifestealProc;
                if (action21 == null)
                {
                    return;
                }
                action21.Invoke(enemy, num3);
                return;
            }
        }
        // RVA: 0x427880 VA: 0x180427880
        public void ApplyLifesteal()
        {
            unsafe
            {
                int num1 = this.Heal((float)(this.lifestealHeal), true);
                this.lifestealHeal = 0;
                if (!(num1 <= 0))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                    Action<int> action11 = PlayerHealth.A_LifestealHealing;
                    if (action11 != null)
                    {
                        action11.Invoke(num1);
                    }
                }
                return;
            }
        }
        // RVA: 0x428AF0 VA: 0x180428AF0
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
        // RVA: 0x429D60 VA: 0x180429D60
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
        // RVA: 0x427A70 VA: 0x180427A70
        public void CheckDead()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextCheckDeadTime > MyTime.time) == true)
            {
                float real1 = this.nextCheckDeadTime;
                return;
            }
            int num1 = this.hp;
            float real2 = MyTime.time + this.checkDeadInterval;
            this.nextCheckDeadTime = real2;
            if (num1 > 0)
            {
                return;
            }
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            if (GameManager.Instance.__field_isGameOver)
            {
                var obj1 = GameManager.Instance;
                return;
            }
            this.PlayerDied(); return;
        }
        // RVA: 0x42A4A0 VA: 0x18042A4A0
        public void UpdateHealthRegen()
        {
            float real1 = global::WebPort.Raw.Abs(this.healingPerMinute);
            float real2 = (float)(this.maxIntervalsPerMinute);
            float real3 = (real1 < real2 ? real1 : real2);
            float real4 = (real1 < real2 ? real1 : real2);
            float real5 = (float)((real4 >= -2147483648f && real4 < 2147483648f ? unchecked((int)real4) : int.MinValue));
            this.healInterval = global::WebPort.Raw.Abs(60.0f / (float)((real4 >= -2147483648f && real4 < 2147483648f ? unchecked((int)real4) : int.MinValue)));
            float real6 = ((this.healingPerMinute) >= (0f)) == false ? -1.0f : 1.0f;
            this.healingTime = 0.0f;
            this.healPerInterval = (global::WebPort.Raw.Abs(this.healingPerMinute)) / (float)((real3 >= -2147483648f && real3 < 2147483648f ? unchecked((int)real3) : int.MinValue)) * real6;
        }
        // RVA: 0x429A40 VA: 0x180429A40
        public void PlayerDied()
        {
            unsafe
            {
                this.hp = 0;
                this.shield = 0.0f;
                this.overheal = 0.0f;
                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                Action action1 = PlayerHealth.A_Died;
                if (action1 == null)
                {
                    return;
                }
                action1.Invoke();
                return;
            }
        }
        // RVA: 0x428DA0 VA: 0x180428DA0
        public bool IsDead()
        {
            return this.hp <= 0;
        }
        // RVA: 0x427960 VA: 0x180427960
        public bool CanTakeDamage()
        {
            int num1 = this.hp;
            if (num1 <= 0)
            {
                return false;
            }
            if ((this.damageCooldown > 0.1f) == true)
            {
                float real1 = this.damageCooldown;
                return false;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            if (MyPlayer.Instance == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = MyPlayer.Instance.isTeleporting;
            return !flag1;
        }
        // RVA: 0x428A70 VA: 0x180428A70
        public int GetCombinedHp()
        {
            float real1 = (float)(this.hp) + this.overheal;
            return (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
        }
        // RVA: 0x428A90 VA: 0x180428A90
        public int GetCombinedMaxHp()
        {
            float real1 = (float)(this.maxHp) + this.overheal;
            return (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
        }
        // RVA: 0x428AD0 VA: 0x180428AD0
        public float GetHpRatio()
        {
            return (float)(this.hp) / (float)(this.maxHp);
        }
        // RVA: 0x427FB0 VA: 0x180427FB0
        public bool DamageCooldown()
        {
            return (this.damageCooldown > 0.1f) == true;
        }
        // RVA: 0x427920 VA: 0x180427920
        public bool CanHeal() { return this.hp < this.maxHp && this.hp > 0; }
        // RVA: 0x427940 VA: 0x180427940
        public bool CanLifesteal() { return this.hp < this.maxHp || this.maxOverheal > this.overheal; }
        // RVA: 0x42AB30 VA: 0x18042AB30
        static PlayerHealth()
        {
            PlayerHealth.maxMaxHp = 50000;
            HashSet<string> hashSet11 = new HashSet<string>();
            RuntimeHelpers.RunClassConstructor(typeof(ItemKevin).TypeHandle);
            if (hashSet11 == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = hashSet11.Add(ItemKevin.damageSource);
            bool flag2 = hashSet11.Add(nameof(EStat.HealthRegen));
            PlayerHealth.selfDamageSources = hashSet11;
            PlayerHealth.thornsDamageSource = "Thorns";
        }
    }
}
