using System.Collections;
using UnityEngine;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Player.Movement;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4801

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PlayerInventory
{
    public PlayerStatsNew playerStats; // 0x10
    public CharacterData characterData; // 0x18
    public ItemInventory itemInventory; // 0x20
    public WeaponInventory weaponInventory; // 0x28
    public PlayerXp playerXp; // 0x30
    public PlayerStatusEffects statusEffects; // 0x38
    public PlayerHealth playerHealth; // 0x40
    public TomeInventory tomeInventory; // 0x48
    public StatInventory statInventory; // 0x50
    public PassiveAbility passiveAbility; // 0x58
    public ActiveAbility activeAbility; // 0x60
    [global::System.NonSerialized] public float __field_gold; // 0x68
    public static int maxGoldPerFrame; // static @0x0
    public static int goldThisFrame; // static @0x4
    [global::System.NonSerialized] public bool hasHitGoldCap; // 0x6c
    [global::System.NonSerialized] public int __field_goldInt; // 0x70
    public int banishes; // 0x74
    public int refreshes; // 0x78
    public int skips; // 0x7c
    public static Action<PlayerInventory, int> A_GoldChange; // static @0x8
    public bool pause; // 0x80
    [global::System.NonSerialized] public int pendingXp; // 0x84
    public int skipsUsed; // 0x88
    public int refreshesUsed; // 0x8c
    public int banishesUsed; // 0x90
    public float gold
    {
        // RVA: 0x4E0AE0 VA: 0x1804E0AE0
        get
        {
            return this.__field_gold;
        }
        // RVA: 0x4E0B00 VA: 0x1804E0B00
        set
        {
            this.__field_gold = value;
        }
    }
    public int goldInt
    {
        // RVA: 0x4E0AD0 VA: 0x1804E0AD0
        get
        {
            return this.__field_goldInt;
        }
        // RVA: 0x4E0AF0 VA: 0x1804E0AF0
        set
        {
            this.__field_goldInt = value;
        }
    }
    // RVA: 0x4E0800 VA: 0x1804E0800
    public PlayerInventory(CharacterData characterData, bool ignoreShopItems = false) : base()
    {
        this.characterData = characterData;
        this.InitSkipRefreshBanish();
        PlayerXp playerXp1 = new PlayerXp();
        this.playerXp = playerXp1;
        ItemInventory itemInventory1 = new ItemInventory();
        this.itemInventory = itemInventory1;
        WeaponInventory weaponInventory1 = new WeaponInventory();
        this.weaponInventory = weaponInventory1;
        PlayerStatusEffects playerStatusEffects1 = new PlayerStatusEffects();
        this.statusEffects = playerStatusEffects1;
        TomeInventory tomeInventory1 = new TomeInventory();
        this.tomeInventory = tomeInventory1;
        StatInventory statInventory1 = new StatInventory();
        this.statInventory = statInventory1;
        PlayerStatsNew playerStatsNew1 = new PlayerStatsNew(this, ignoreShopItems);
        this.playerStats = playerStatsNew1;
        PlayerStatsNew playerStatsNew2 = this.playerStats;
        PlayerHealth playerHealth1 = new PlayerHealth(playerStatsNew2);
        this.playerHealth = playerHealth1;
        if (characterData != null)
        {
            object obj11;
            PassiveAbility passiveAbility1 = PassiveAbilityFactory.CreatePassiveAbility(characterData.passive);
            this.passiveAbility = passiveAbility1;
            if (this.passiveAbility == null)
            {
                obj11 = this.passiveAbility;
            }
            else
            {
                this.passiveAbility.Init();
                ProjectileScythe.nextHitIsBig = false;
                ActiveAbility activeAbility1 = ActiveAbilityFactory.CreateAbility(EAbiltiyActive.Dash);
                this.activeAbility = activeAbility1;
                if (this.activeAbility != null)
                {
                    this.activeAbility.Init();
                }
                if (ignoreShopItems)
                {
                    return;
                }
                if (this.weaponInventory == null)
                {
                    obj11 = this.weaponInventory;
                }
                else
                {
                    this.weaponInventory.AddWeapon(characterData.weapon, null);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4E0680 VA: 0x1804E0680
    public void PhysicsTick()
    {
        object obj1;
        if (this.pause)
        {
            return;
        }
        if (this.weaponInventory == null)
        {
            obj1 = this.weaponInventory;
        }
        else
        {
            this.weaponInventory.Tick();
            if (this.itemInventory == null)
            {
                obj1 = this.itemInventory;
            }
            else
            {
                this.itemInventory.Tick();
                if (this.playerStats == null)
                {
                    obj1 = this.playerStats;
                }
                else
                {
                    this.playerStats.Tick();
                    if (this.statusEffects == null)
                    {
                        obj1 = this.statusEffects;
                    }
                    else
                    {
                        this.statusEffects.Tick();
                        if (this.playerHealth == null)
                        {
                            obj1 = this.playerHealth;
                        }
                        else
                        {
                            this.playerHealth.Tick();
                            if (this.statInventory == null)
                            {
                                obj1 = this.statInventory;
                            }
                            else
                            {
                                this.statInventory.Tick();
                                if (this.passiveAbility == null)
                                {
                                    obj1 = this.passiveAbility;
                                }
                                else
                                {
                                    this.passiveAbility.Tick();
                                    if (this.activeAbility == null)
                                    {
                                        var obj2 = this.activeAbility;
                                        return;
                                    }
                                    this.activeAbility.Tick();
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4E0750 VA: 0x1804E0750
    public void Update()
    {
        this.hasHitGoldCap = false;
        RuntimeHelpers.RunClassConstructor(typeof(PlayerInventory).TypeHandle);
        PlayerInventory.goldThisFrame = 0;
    }
    // RVA: 0x4DFD80 VA: 0x1804DFD80
    public void AddUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, ERarity rarity)
    {
        if (upgradable is TomeData tome) this.tomeInventory.AddTome(tome, upgradeOffer, rarity);
        else if (upgradable is WeaponData weapon) this.weaponInventory.AddWeapon(weapon, upgradeOffer);
    }
    // RVA: 0x4DFF90 VA: 0x1804DFF90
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
    // RVA: 0x4DFF00 VA: 0x1804DFF00
    public void AddXp(int amount)
    {
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        if (ChallengesTracker.HasChallengeModifier("no_xp"))
        {
            return;
        }
        if (this.playerHealth == null)
        {
            throw new NullReferenceException();
        }
        if (this.playerHealth.IsDead())
        {
            return;
        }
        this.pendingXp = this.pendingXp + amount;
    }
    // RVA: 0x4E0640 VA: 0x1804E0640
    public void LateUpdate()
    {
        int num1 = this.pendingXp;
        if (num1 <= 0)
        {
            return;
        }
        if (this.playerXp == null)
        {
            throw new NullReferenceException();
        }
        int num2 = this.pendingXp;
        this.playerXp.AddXp(num2);
        this.pendingXp = 0;
    }
    // RVA: 0x4DFCB0 VA: 0x1804DFCB0
    public void AddSilver(int amount)
    {
        object obj3;
        if (this.playerHealth == null)
        {
            obj3 = this.playerHealth;
        }
        else
        {
            if (this.playerHealth.IsDead())
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.progression == null)
                {
                    obj3 = saveManager1.progression;
                }
                else
                {
                    saveManager1.progression.AddSilver(amount);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DFB80 VA: 0x1804DFB80
    public void AddLevel()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj4;
            if (myPlayer1.inventory == null)
            {
                obj4 = myPlayer1.inventory;
            }
            else
            {
                PlayerXp playerXp1 = myPlayer1.inventory.playerXp;
                if (playerXp1 == null)
                {
                    obj4 = myPlayer1.inventory;
                }
                else
                {
                    int num1 = playerXp1.xp;
                    RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
                    int num2 = XpUtility.XpToNextLevelTotal(num1);
                    RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                    if (ChallengesTracker.HasChallengeModifier("no_xp"))
                    {
                        return;
                    }
                    if (this.playerHealth == null)
                    {
                        var obj6 = this.playerHealth;
                    }
                    else
                    {
                        if (this.playerHealth.IsDead())
                        {
                            return;
                        }
                        this.pendingXp = this.pendingXp + num2;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4E0320 VA: 0x1804E0320
    public int GetCharacterLevel()
    {
        if (this.playerXp == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.playerXp.level;
        return num1;
    }
    // RVA: 0x4E0340 VA: 0x1804E0340
    public bool HasPassive(EPassive passive)
    {
        if (this.passiveAbility == null)
        {
            throw new NullReferenceException();
        }
        EPassive ePassive1 = this.passiveAbility.GetPassiveType();
        return unchecked((int)(ePassive1)) == unchecked((int)(passive));
    }
    // RVA: 0x4E0380 VA: 0x1804E0380
    public void InitSkipRefreshBanish()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.config == null)
            {
                var obj16 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 != null)
                {
                    DataManager dataManager1;
                    if (saveManager1.config.cfGameSettings.pege_mode == 1)
                    {
                        this.refreshes = 0;
                        this.skips = 0;
                        this.banishes = 0;
                        return;
                    }
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    ShopItemData shopItemData1 = DataManager.Instance.GetShopItemData(EShopItem.Refresh);
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    ShopItemData shopItemData2 = DataManager.Instance.GetShopItemData(EShopItem.Skip);
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    ShopItemData shopItemData3 = DataManager.Instance.GetShopItemData(EShopItem.Banish);
                    Type type1 = typeof(EMyStat);
                    string text1 = (EMyStat.runs).ToString();
                    RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                    float real1 = MyStats.GetStat(text1);
                    int num3 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
                    if (shopItemData1 == null)
                    {
                        bool flag1 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue) >= 3;
                    }
                    else
                    {
                        bool flag2 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue) >= 3;
                        int num4 = shopItemData1.GetLevel();
                        int num5 = shopItemData1.GetMaxLevel();
                        int num6 = ((num4 < num5) ? num4 : num5) + (num3 >= 6 ? 1 : 0);
                        this.refreshes = num6;
                        if (shopItemData2 != null)
                        {
                            int num7 = shopItemData2.GetLevel();
                            int num8 = shopItemData2.GetMaxLevel();
                            int num9 = ((num7 < num8) ? num7 : num8) + (flag2 ? 1 : 0);
                            this.skips = num9;
                            if (shopItemData3 != null)
                            {
                                int num10 = shopItemData3.GetLevel();
                                int num11 = shopItemData3.GetMaxLevel();
                                int num12 = ((num10 < num11) ? num10 : num11) + (num3 >= 9 ? 1 : 0);
                                this.banishes = num12;
                                this.skipsUsed = 0;
                                this.refreshesUsed = 0;
                                this.banishesUsed = 0;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4E02A0 VA: 0x1804E02A0
    public void Cleanup()
    {
        object obj1;
        if (this.itemInventory == null)
        {
            obj1 = this.itemInventory;
        }
        else
        {
            this.itemInventory.Cleanup();
            if (this.weaponInventory == null)
            {
                obj1 = this.weaponInventory;
            }
            else
            {
                this.weaponInventory.Cleanup();
                if (this.statusEffects == null)
                {
                    obj1 = this.statusEffects;
                }
                else
                {
                    this.statusEffects.OnDestroy();
                    if (this.playerStats == null)
                    {
                        obj1 = this.playerStats;
                    }
                    else
                    {
                        this.playerStats.OnDestroy();
                        if (this.playerHealth == null)
                        {
                            obj1 = this.playerHealth;
                        }
                        else
                        {
                            this.playerHealth.OnDestroy();
                            if (this.passiveAbility == null)
                            {
                                obj1 = this.passiveAbility;
                            }
                            else
                            {
                                this.passiveAbility.Cleanup();
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4E07B0 VA: 0x1804E07B0
    static PlayerInventory()
    {
        PlayerInventory.maxGoldPerFrame = 10000;
        PlayerInventory.goldThisFrame = 0;
    }
}
