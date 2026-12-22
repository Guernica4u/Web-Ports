using System.Collections;
using MsPlayer = Assets.Scripts.Actors.Player.MyPlayer;
using MsEnemy = Assets.Scripts.Actors.Enemies.Enemy;
using MsEnemyState = Assets.Scripts.Actors.Enemies.EEnemyState;
using MsEnemyFlag = Assets.Scripts.Actors.Enemies.EEnemyFlag;
using MsEnemyManager = Assets.Scripts.Managers.EnemyManager;
using MsEEnemy = Actors.Enemies.EEnemy;
using MsTime = Assets.Scripts.Utility.MyTime;
using MsLogger = Assets.Scripts.Utility.MyLogger;
using MsMoney = Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney.MoneyUtility;
using MsRandom = Utility.MyRandom;
using MsXp = Inventory__Items__Pickups.XpUtility;
using MsRarity = Assets.Scripts.Inventory__Items__Pickups.Rarity;
using MsItemRarity = Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity;
using MsItem = Assets.Scripts.Inventory__Items__Pickups.Items.EItem;
using MsPickup = Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup;
using MsPool = Assets.Scripts.Objects.Pooling.PoolManager;
using MsSpawnPositions = Assets.Scripts.Game.Spawning.SpawnPositions;
using MsMapInfo = Assets.Scripts.MapGeneration.MapInfo;
using MsAchievements = Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements;
using MsChallengeSummoner = Assets.Scripts.Game.Spawning.New.Summoners.ChallengeSummoner;
using MsRaycastUtility = Utility.RaycastUtility;
using MsChallengesTracker = Assets.Scripts.Saves___Serialization.Progression.Challenges.ChallengesTracker;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4789

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableUnlock : BaseInteractable
{
    public UnlockableBase unlock; // 0x58
    public GameObject fx; // 0x60
    public RawImage icon; // 0x68
    [global::System.NonSerialized] public bool done; // 0x70
    public bool useUnlock; // 0x71
    // RVA: 0x4D0C20 VA: 0x1804D0C20
    public void Start()
    {
        base.Start();
        if (this.unlock == null)
        {
            UnlockableBase unlockableBase1 = this.unlock;
        }
        else
        {
            RawImage rawImage1 = this.icon;
            Texture texture1 = this.unlock.GetIcon();
            if (rawImage1 != null)
            {
                rawImage1.texture = texture1; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D0850 VA: 0x1804D0850 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.useUnlock)
        {
            MsAchievements.TryUnlock(this.unlock.GetUnlockRequirement().internalName);
        }
        if (this.unlock is WeaponData)
        {
            WeaponData weaponData = (WeaponData)this.unlock;
            MsPlayer.Instance.inventory.weaponInventory.AddWeapon(DataManager.Instance.GetWeapon(weaponData.eWeapon), null);
        }
        else if (this.unlock is TomeData)
        {
            TomeData tomeData = (TomeData)this.unlock;
            MsPlayer.Instance.inventory.tomeInventory.AddTome(tomeData, tomeData.GetUpgradeOffer(ERarity.New), ERarity.New);
        }
        else if (this.unlock is ItemData)
        {
            MsPlayer.Instance.inventory.itemInventory.AddItem(((ItemData)this.unlock).eItem);
        }
        else if (this.unlock is HatData)
        {
            MsPlayer.Instance.playerRenderer.SetHat((HatData)this.unlock);
        }
        this.fx.transform.SetParent(null);
        this.fx.SetActive(true);
        UnityEngine.Object.Destroy(this.gameObject);
        return true;
    }
    // RVA: 0x4D0820 VA: 0x1804D0820 Slot: 5
    public override string GetInteractString()
    {
        if (this.unlock == null)
        {
            throw new NullReferenceException();
        }
        string text1 = this.unlock.GetName();
        return text1;
    }
    // RVA: 0x4D0C70 VA: 0x1804D0C70
    public InteractableUnlock() : base()
    {
        this.useUnlock = true;
        this.showOutline = true;
        {} return;
    }
}
