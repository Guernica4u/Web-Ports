// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5214

using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using System;
using System.Collections.Generic;
using UnityEngine;

using static __SharedBodyStubs;

public partial class WeaponData : UnlockableBase, IUpgradable
{
    public EWeapon eWeapon; // 0x50
    public Texture icon; // 0x58
    public bool onlySpawnWhenCloseEnemies; // 0x60
    public Dictionary<EStat, float> baseStats; // 0x68
    public float damage; // 0x70
    public float knockback; // 0x74
    public float critChance; // 0x78
    public EElement element; // 0x7c
    public int projectiles; // 0x80
    public int projectileBounces; // 0x84
    public float attackDuration; // 0x88
    public float maxDuration; // 0x8c
    public float maxSizeMultiplier; // 0x90
    public float effectDuration; // 0x94
    public float projectileSpeed; // 0x98
    public float endCooldown; // 0x9c
    public float burstTime; // 0xa0
    public float minBurstInterval; // 0xa4
    public bool canBounce; // 0xa8
    public EAmplificationMode amplificationMode; // 0xac
    public float procCoefficient; // 0xb0
    public bool useVision; // 0xb4
    public bool canMultiHit; // 0xb5
    public bool hasCrosshair; // 0xb6
    public float spawnProjectileRange; // 0xb8
    public bool isAura; // 0xbc
    public Vector3 spawnOffset; // 0xc0
    public GameObject attack; // 0xd0
    public UpgradeData upgradeData; // 0xd8
    public MyAchievement AchievementRequirement; // 0xe0
    [global::System.NonSerialized] public string __field_damageSourceName; // 0xe8
    public string damageSourceName
    {
        // RVA: 0x39E0A0 VA: 0x18039E0A0
        get
        {
            return this.__field_damageSourceName;
        }
        // RVA: 0x39E0B0 VA: 0x18039E0B0
        set
        {
            this.__field_damageSourceName = value;
        }
    }
    // RVA: 0x39D9F0 VA: 0x18039D9F0
    public void Init()
    {
        Type type1 = typeof(EWeapon);
        EWeapon eWeapon1 = this.eWeapon;
        string text1 = (eWeapon1).ToString();
        this.__field_damageSourceName = text1;
        Dictionary<EStat, float> dictionary21 = new Dictionary<EStat, float>();
        this.baseStats = dictionary21;
        if (this.baseStats != null)
        {
            this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(15))), 1.0f);
            if (this.baseStats != null)
            {
                this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(12))), this.damage);
                if (this.baseStats != null)
                {
                    this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(24))), this.knockback);
                    if (this.baseStats != null)
                    {
                        this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(16))), (float)(this.projectiles));
                        if (this.baseStats != null)
                        {
                            this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(45))), (float)(this.projectileBounces));
                            if (this.baseStats != null)
                            {
                                this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(10))), this.attackDuration);
                                if (this.baseStats != null)
                                {
                                    this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(11))), this.projectileSpeed);
                                    if (this.baseStats != null)
                                    {
                                        this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(9))), 1.0f);
                                        if (this.baseStats != null)
                                        {
                                            this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(18))), this.critChance);
                                            if (this.baseStats != null)
                                            {
                                                this.baseStats.Add(((global::Assets.Scripts.Menu.Shop.EStat)((int)(19))), 0f);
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
        }
        throw new NullReferenceException();
    }
    // RVA: 0x39D990 VA: 0x18039D990 Slot: 15
    public string GetUpgradeDescription(int level, List<StatModifier> upgradeOffer, ERarity rarity)
    {
        if (level == 0)
        {
            string text1 = this.GetDescription();
            return text1;
        }
        return StatUtility.GetUpgradeDescriptionWeapon(upgradeOffer, this); /* tail */
    }
    // RVA: 0x381660 VA: 0x180381660 Slot: 8
    public override Texture GetIcon()
    {
        return this.icon;
    }
    // RVA: 0x345E20 VA: 0x180345E20 Slot: 9
    public override MyAchievement GetUnlockRequirement()
    {
        return this.AchievementRequirement;
    }
    // RVA: 0x384720 VA: 0x180384720 Slot: 10
    public override UnlockableBase GetUnlockableRequirement()
    {
        return null;
    }
    // RVA: 0x39D920 VA: 0x18039D920 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        string text1 = LocalizationUtility.GetLocalizedString("Unlockables", "WEAPON", "Weapon", true);
        return text1;
    }
    // RVA: 0x39D830 VA: 0x18039D830 Slot: 12
    public override string GetInternalName()
    {
        Type type1 = typeof(EWeapon);
        EWeapon eWeapon1 = this.eWeapon;
        string text1 = (eWeapon1).ToString();
        return text1;
    }
    // RVA: 0x39D890 VA: 0x18039D890 Slot: 17
    public int GetLevel()
    {
        object obj1;
        if (GameManager.Instance == null)
        {
            obj1 = GameManager.Instance;
        }
        else
        {
            PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
            if (playerInventory1 != null)
            {
                if (playerInventory1.weaponInventory == null)
                {
                    obj1 = playerInventory1.weaponInventory;
                }
                else
                {
                    return playerInventory1.weaponInventory.GetWeaponLevel(this.eWeapon); /* tail */
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x39D900 VA: 0x18039D900 Slot: 18
    public int GetMaxLevel()
    {
        return InventoryUtility.GetWeaponMaxLevel(); /* tail */
    }
    // RVA: 0x39D9C0 VA: 0x18039D9C0 Slot: 19
    public List<StatModifier> GetUpgradeOffer(ERarity rarity)
    {
        if (this.upgradeData == null)
        {
            throw new NullReferenceException();
        }
        return this.upgradeData.GetUpgradeOffer(rarity, this.eWeapon); /* tail */
    }
    // RVA: 0x39D7D0 VA: 0x18039D7D0
    public float GetBaseStat(EStat eStat)
    {
        if (this.baseStats == null)
        {
            throw new NullReferenceException();
        }
        return this.baseStats[eStat];
    }
    // RVA: 0x39D790 VA: 0x18039D790
    public float CalculateTotalDistance(float initialSpeed, float reduction)
    {
        float real1;
        if (((initialSpeed) > (0f)) == false)
        {
            real1 = 0f;
        }
        else
        {
            float real2 = 0f;
            float real3 = initialSpeed;
            float real4 = 99.0f;
            float real5 = 0f;
            while (true)
            {
                float real6 = (real2 > real3 - reduction) == true ? real2 : (real3 - reduction > real4) == false ? real3 - reduction : real4;
                if ((real6 > real2) != true)
                {
                    break;
                }
                real5 = real5 + real3;
                real3 = real6;
            }
            real1 = real5 + real3;
        }
        return real1;
    }
    // RVA: 0x39D910 VA: 0x18039D910
    public float GetSpawnProjectileRange()
    {
        return this.spawnProjectileRange;
    }
    // RVA: 0x39DC30 VA: 0x18039DC30 Slot: 3
    public override string ToString()
    {
        string[] textArray1 = new string[10];
        float real1 = this.burstTime;
        object obj4 = (object)(real1);
        string text1 = string.Format("Cooldown: {0}\n", obj4);
        if (textArray1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(unchecked((uint)(textArray1.Length)) <= 0))
        {
            textArray1[0x0] = text1;
            float real2 = this.damage;
            object obj6 = (object)(real2);
            string text2 = string.Format("Damage: {0}\n", obj6);
            if (!(unchecked((uint)(textArray1.Length)) <= 1))
            {
                textArray1[0x1] = text2;
                float real3 = this.knockback;
                object obj8 = (object)(real3);
                string text3 = string.Format("Knockback: {0}\n", obj8);
                if (!(unchecked((uint)(textArray1.Length)) <= 2))
                {
                    textArray1[0x2] = text3;
                    float real4 = this.critChance;
                    object obj10 = (object)(real4);
                    string text4 = string.Format("Crit Chance: {0}\n", obj10);
                    if (!(unchecked((uint)(textArray1.Length)) <= 3))
                    {
                        textArray1[0x3] = text4;
                        EElement eElement1 = this.element;
                        object obj13 = (object)(eElement1);
                        string text5 = string.Format("Element: {0}\n", obj13);
                        if (!(unchecked((uint)(textArray1.Length)) <= 4))
                        {
                            textArray1[0x4] = text5;
                            int num1 = this.projectiles;
                            object obj15 = (object)(num1);
                            string text6 = string.Format("Projectile count: {0}\n", obj15);
                            if (!(unchecked((uint)(textArray1.Length)) <= 5))
                            {
                                textArray1[0x5] = text6;
                                int num3 = this.projectileBounces;
                                object obj17 = (object)(num3);
                                string text7 = string.Format("Bounces: {0}\n", obj17);
                                if (!(unchecked((uint)(textArray1.Length)) <= 6))
                                {
                                    textArray1[0x6] = text7;
                                    float real5 = this.attackDuration;
                                    object obj19 = (object)(real5);
                                    string text8 = string.Format("Duration: {0}\n", obj19);
                                    if (!(unchecked((uint)(textArray1.Length)) <= 7))
                                    {
                                        textArray1[0x7] = text8;
                                        float real6 = this.projectileSpeed;
                                        object obj21 = (object)(real6);
                                        string text9 = string.Format("Projecttile Speed: {0}\n", obj21);
                                        if (!(unchecked((uint)(textArray1.Length)) <= 8))
                                        {
                                            textArray1[0x8] = text9;
                                            float real7 = this.procCoefficient;
                                            object obj23 = (object)(real7);
                                            string text10 = string.Format("Proc Coeffcient: {0}\n", obj23);
                                            if (!(unchecked((uint)(textArray1.Length)) <= 9))
                                            {
                                                textArray1[0x9] = text10;
                                                string text11 = string.Concat(textArray1);
                                                return text11;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x39DFF0 VA: 0x18039DFF0
    public WeaponData() : base()
    {
        this.damage = 10.0f;
        this.knockback = 0.1f;
        this.projectiles = 1;
        this.attackDuration = 1.5f;
        this.maxDuration = -1.0f;
        this.maxSizeMultiplier = -1.0f;
        this.effectDuration = 1.5f;
        this.projectileSpeed = 1.0f;
        this.endCooldown = 1.0f;
        this.burstTime = 0.5f;
        this.minBurstInterval = 0.1f;
        this.procCoefficient = 1.0f;
        this.useVision = true;
        this.canMultiHit = true;
        this.spawnProjectileRange = 50.0f;
        this.spawnOffset.x = 0.0f;
        this.spawnOffset.y = 1.0f;
        this.spawnOffset.z = 1.0f;
    }
}
