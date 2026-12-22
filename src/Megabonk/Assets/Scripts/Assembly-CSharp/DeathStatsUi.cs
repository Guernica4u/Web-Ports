using System.Collections;
using System.Linq;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4985

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DeathStatsUi : MonoBehaviour
{
    public TextMeshProUGUI t_stats; // 0x20
    public TextMeshProUGUI t_gold; // 0x28
    public TextMeshProUGUI t_unlocks; // 0x30
    public TextMeshProUGUI t_silver; // 0x38
    public TextMeshProUGUI t_characterName; // 0x40
    public RawImage i_character; // 0x48
    public Transform weaponsParent; // 0x50
    public Transform tomesParent; // 0x58
    public Transform itemsParent; // 0x60
    public GameObject inventoryItemPrefab; // 0x68
    // RVA: 0x532DE0 VA: 0x180532DE0
    public void Start()
    {
        float minutes = MyTime.runTimer / 60f;
        int min = (int)Math.Floor(minutes);
        int sec = (int)Math.Floor(MyTime.runTimer % 60f);
        string time = string.Format("{0}:{1:00}", min, sec);

        string[] lines = new string[7];
        lines[0] = string.Format("{0}: {1:N0}\n", LocalizationUtility.GetLocalizedString("Game_RoundOver", "SUMMARY_KILLS"), RunStats.GetStat(EMyStat.kills));
        lines[1] = LocalizationUtility.GetLocalizedString("Game_RoundOver", "SUMMARY_TIME");
        lines[2] = ": ";
        lines[3] = time;
        lines[4] = "\n";
        Dictionary<string, string> levelArgs = new Dictionary<string, string>();
        levelArgs.Add("level", MyPlayer.Instance.inventory.GetCharacterLevel().ToString());
        lines[5] = LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", levelArgs);
        lines[6] = "\n";
        this.t_stats.text = string.Concat(lines);

        this.t_silver.text = string.Format("<sprite name=\"silver\"> +{0} {1}!", RunStats.GetStat(EMyStat.silverEarned), LocalizationUtility.GetLocalizedString("Other", "SILVER"));
        this.t_gold.text = string.Format("<sprite name=\"gold\"> +{0} {1}!", RunStats.GetStat(EMyStat.goldEarned), LocalizationUtility.GetLocalizedString("Other", "GOLD"));
        this.t_unlocks.text = string.Format("<sprite name=\"unlock\" tint> {0} {1}!", RunStats.achievements.Count, LocalizationUtility.GetLocalizedString("Main Menu", "UNLOCKS"));

        CharacterData characterData = MyPlayer.Instance.inventory.characterData;
        this.i_character.texture = characterData.GetIcon();
        this.t_characterName.text = characterData.GetName();
        this.ShowInventory();
        if (RunStats.achievements.Count <= 0) this.t_unlocks.text = "";
    }
    // RVA: 0x532730 VA: 0x180532730
    public void ShowInventory()
    {
        WeaponInventory weaponInventory = MyPlayer.Instance.inventory.weaponInventory;
        TomeInventory tomeInventory = MyPlayer.Instance.inventory.tomeInventory;
        ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;

        foreach (WeaponBase weapon in weaponInventory.weapons.Values)
        {
            InventoryItemPrefabUI ui = UnityEngine.Object
                .Instantiate(this.inventoryItemPrefab, this.weaponsParent)
                .GetComponent<InventoryItemPrefabUI>();
            ui.gameObject.SetActive(true);
            ui.SetItem(weapon.weaponData);
        }
        foreach (KeyValuePair<ETome, int> tome in tomeInventory.tomeLevels)
        {
            InventoryItemPrefabUI ui = UnityEngine.Object
                .Instantiate(this.inventoryItemPrefab, this.tomesParent)
                .GetComponent<InventoryItemPrefabUI>();
            ui.gameObject.SetActive(true);
            ui.SetItem(DataManager.Instance.GetTome(tome.Key));
        }
        if (tomeInventory.tomeLevels.Count <= 0)
        {
            this.tomesParent.gameObject.SetActive(false);
        }
        foreach (KeyValuePair<EItem, ItemBase> item in itemInventory.items)
        {
            InventoryItemPrefabUI ui = UnityEngine.Object
                .Instantiate(this.inventoryItemPrefab, this.itemsParent)
                .GetComponent<InventoryItemPrefabUI>();
            ui.gameObject.SetActive(true);
            ui.SetItem(item.Key);
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DeathStatsUi() : base()
    {
        {} return;
    }
}
