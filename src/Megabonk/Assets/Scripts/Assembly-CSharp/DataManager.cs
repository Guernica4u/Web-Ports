using System.Collections;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Utility;
using Rewired;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.Progression;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4835

using Actors.Enemies;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data.Hats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DataManager : MonoBehaviour
{
    public List<ShopItemData> unsortedShopItems; // 0x20
    public List<WeaponData> unsortedWeapons; // 0x28
    public List<CharacterData> unsortedCharacterData; // 0x30
    public List<TomeData> unsortedTomes; // 0x38
    public List<MapData> maps; // 0x40
    public List<EnemyData> unsortedEnemies; // 0x48
    public List<EncounterData> unsortedEncounters; // 0x50
    public List<MyAchievement> unsortedAchievements; // 0x58
    public List<ItemData> unsortedItems; // 0x60
    public List<UnlockableBase> unsortedUnlockables; // 0x68
    public List<SkinData> unsortedSkins; // 0x70
    public List<MusicTrack> unsortedMusic; // 0x78
    public List<HatData> unsortedHats; // 0x80
    [global::System.NonSerialized] public Dictionary<EShopItem, ShopItemData> __field_shopItems; // 0x88
    [global::System.NonSerialized] public Dictionary<EWeapon, WeaponData> weapons; // 0x90
    [global::System.NonSerialized] public Dictionary<ECharacter, CharacterData> characterData; // 0x98
    [global::System.NonSerialized] public Dictionary<ETome, TomeData> tomeData; // 0xa0
    [global::System.NonSerialized] public Dictionary<EEnemy, EnemyData> enemyData; // 0xa8
    [global::System.NonSerialized] public Dictionary<EEncounter, EncounterData> encounterData; // 0xb0
    [global::System.NonSerialized] public Dictionary<EItem, ItemData> itemData; // 0xb8
    [global::System.NonSerialized] public Dictionary<string, MyAchievement> achievementsData; // 0xc0
    [global::System.NonSerialized] public Dictionary<ECharacter, List<SkinData>> skinData; // 0xc8
    [global::System.NonSerialized] public Dictionary<EHat, HatData> hatData; // 0xd0
    public static Action A_DataLoaded; // static @0x0
    public static DataManager Instance; // static @0x8
    public Dictionary<EShopItem, ShopItemData> shopItems
    {
        // RVA: 0x4FAA70 VA: 0x1804FAA70
        get
        {
            return this.__field_shopItems;
        }
    }
    // RVA: 0x4F96D0 VA: 0x1804F96D0
    public void Load()
    {
        DataManager.Instance = this;
        foreach (var s in this.unsortedShopItems) this.__field_shopItems.Add(s.eShopItem, s);
        foreach (var w in this.unsortedWeapons) if (w.isEnabled) { w.Init(); this.weapons.Add(w.eWeapon, w); }
        foreach (var c in this.unsortedCharacterData) if (c.isEnabled) { this.characterData.Add(c.eCharacter, c); c.Init(); }
        foreach (var m in this.maps.ToList()) if (!m.isEnabled) this.maps.Remove(m);
        foreach (var t in this.unsortedTomes) if (t.isEnabled) this.tomeData.Add(t.eTome, t);
        foreach (var e in this.unsortedEnemies) this.enemyData.Add(e.enemyName, e);
        foreach (var e in this.unsortedEncounters) this.encounterData.Add(e.encounterType, e);
        foreach (var a in this.unsortedAchievements) if (a.isEnabled) this.achievementsData.Add(a.internalName, a);
        foreach (var i in this.unsortedItems) if (i.isEnabled) { this.itemData.Add(i.eItem, i); i.GetDummyItem(); }
        foreach (var u in this.unsortedUnlockables)
        {
            MyAchievement req = u.GetUnlockRequirement();
            if (req != null && req.isEnabled) req.SetUnlockable(u);
        }
        foreach (var s in this.unsortedSkins)
        {
            if (!this.skinData.ContainsKey(s.character)) this.skinData.Add(s.character, new List<SkinData>());
            this.skinData[s.character].Add(s);
        }
        foreach (var h in this.unsortedHats) if (h.isEnabled) this.hatData.Add(h.eHat, h);
        DataManager.A_DataLoaded?.Invoke();
    }
    // RVA: 0x4F93F0 VA: 0x1804F93F0
    public ShopItemData GetShopItemData(EShopItem item)
    {
        Dictionary<EShopItem, ShopItemData> dictionary21 = this.__field_shopItems;
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        return dictionary21[item];
    }
    // RVA: 0x4F9670 VA: 0x1804F9670
    public WeaponData GetWeapon(EWeapon weapon)
    {
        if (this.weapons == null)
        {
            throw new NullReferenceException();
        }
        return this.weapons[weapon];
    }
    // RVA: 0x4F9030 VA: 0x1804F9030
    public CharacterData GetCharacterData(ECharacter character)
    {
        if (this.characterData == null)
        {
            throw new NullReferenceException();
        }
        return this.characterData[character];
    }
    // RVA: 0x4F9610 VA: 0x1804F9610
    public TomeData GetTome(ETome eTome)
    {
        if (this.tomeData == null)
        {
            throw new NullReferenceException();
        }
        return this.tomeData[eTome];
    }
    // RVA: 0x4F92B0 VA: 0x1804F92B0
    public MapData GetMap(EMap map)
    {
        unsafe
        {
            if (this.maps == null)
            {
                throw new NullReferenceException();
            }
            List<MapData>.Enumerator list11 = this.maps.GetEnumerator();
            List<MapData>.Enumerator list12 = list11;
            long num1 = 0;
            object obj8 = null;
            try
            {
                while (true)
                {
                    if (!(list12.MoveNext()))
                    {
                        break;
                    }
                    if (list12.Current == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num2 = ((int)list12.Current.eMap);
                    if (num2 == unchecked((int)(map)))
                    {
                        goto L_1804f9374;
                    }
                }
                list12.Dispose();
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
            }
            return null;
            L_1804f9374:
            list12.Dispose();
            return list12.Current;
            L_1804f93da:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4F8F50 VA: 0x1804F8F50
    public List<TomeData> GetAllTomes()
    {
        if (this.tomeData == null)
        {
            throw new NullReferenceException();
        }
        var enumerable11 = this.tomeData.Values;
        return Enumerable.ToList(enumerable11);
    }
    // RVA: 0x4F8FC0 VA: 0x1804F8FC0
    public List<WeaponData> GetAllWeapons()
    {
        if (this.weapons == null)
        {
            throw new NullReferenceException();
        }
        var enumerable11 = this.weapons.Values;
        return Enumerable.ToList(enumerable11);
    }
    // RVA: 0x4F9150 VA: 0x1804F9150
    public EnemyData GetEnemyData(EEnemy eEnemy)
    {
        if (this.enemyData != null)
        {
            if (!(this.enemyData.ContainsKey(eEnemy)))
            {
                return null;
            }
            if (this.enemyData != null)
            {
                return this.enemyData[eEnemy];
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F90F0 VA: 0x1804F90F0
    public EncounterData GetEncounter(EEncounter encounter)
    {
        if (this.encounterData == null)
        {
            throw new NullReferenceException();
        }
        return this.encounterData[encounter];
    }
    // RVA: 0x4F8DF0 VA: 0x1804F8DF0
    public MyAchievement GetAchievement(string internalName)
    {
        Dictionary<string, MyAchievement> dictionary21;
        if (this.achievementsData == null)
        {
            dictionary21 = this.achievementsData;
        }
        else
        {
            if (!(this.achievementsData.ContainsKey(internalName)))
            {
                return null;
            }
            if (this.achievementsData == null)
            {
                dictionary21 = this.achievementsData;
            }
            else
            {
                return this.achievementsData[internalName];
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F9250 VA: 0x1804F9250
    public ItemData GetItem(EItem item)
    {
        if (this.itemData == null)
        {
            throw new NullReferenceException();
        }
        return this.itemData[item];
    }
    // RVA: 0x4F8E80 VA: 0x1804F8E80
    public List<UnlockableBase> GetAllPurchasable()
    {
        List<UnlockableBase> list11 = new List<UnlockableBase>();
        if (list11 == null)
        {
            throw new NullReferenceException();
        }
        list11.AddRange(this.unsortedCharacterData);
        list11.AddRange(this.unsortedWeapons);
        list11.AddRange(this.unsortedTomes);
        list11.AddRange(this.unsortedItems);
        return list11;
    }
    // RVA: 0x4F9090 VA: 0x1804F9090
    public string GetCharactersPath()
    {
        return "Assets/Scripts/_Data/Characters";
    }
    // RVA: 0x4F95E0 VA: 0x1804F95E0
    public string GetTomePath()
    {
        return "Assets/Scripts/_Data/Tomes";
    }
    // RVA: 0x4F90C0 VA: 0x1804F90C0
    public string GetDataPath()
    {
        return "Assets/Scripts/_Data";
    }
    // RVA: 0x4F9580 VA: 0x1804F9580
    public List<SkinData> GetSkins(ECharacter character)
    {
        if (this.skinData == null)
        {
            throw new NullReferenceException();
        }
        return this.skinData[character];
    }
    // RVA: 0x4F9450 VA: 0x1804F9450
    public SkinData GetSkin(ECharacter character, int savedIndex)
    {
        List<SkinData> skins = this.skinData[character];
        return skins[savedIndex >= 0 && savedIndex < skins.Count ? savedIndex : 0];
    }
    // RVA: 0x4F91E0 VA: 0x1804F91E0
    public HatData GetHat(EHat eHat)
    {
        if (unchecked((int)(eHat)) == 0)
        {
            return null;
        }
        if (this.hatData == null)
        {
            throw new NullReferenceException();
        }
        return this.hatData[eHat];
    }
    // RVA: 0x4FA740 VA: 0x1804FA740
    public DataManager() : base()
    {
        Dictionary<EShopItem, ShopItemData> dictionary21 = new Dictionary<EShopItem, ShopItemData>();
        this.__field_shopItems = dictionary21;
        Dictionary<EWeapon, WeaponData> dictionary22 = new Dictionary<EWeapon, WeaponData>();
        this.weapons = dictionary22;
        Dictionary<ECharacter, CharacterData> dictionary23 = new Dictionary<ECharacter, CharacterData>();
        this.characterData = dictionary23;
        Dictionary<ETome, TomeData> dictionary24 = new Dictionary<ETome, TomeData>();
        this.tomeData = dictionary24;
        Dictionary<EEnemy, EnemyData> dictionary25 = new Dictionary<EEnemy, EnemyData>();
        this.enemyData = dictionary25;
        Dictionary<EEncounter, EncounterData> dictionary26 = new Dictionary<EEncounter, EncounterData>();
        this.encounterData = dictionary26;
        Dictionary<EItem, ItemData> dictionary27 = new Dictionary<EItem, ItemData>();
        this.itemData = dictionary27;
        Dictionary<string, MyAchievement> dictionary28 = new Dictionary<string, MyAchievement>();
        this.achievementsData = dictionary28;
        Dictionary<ECharacter, List<SkinData>> dictionary29 = new Dictionary<ECharacter, List<SkinData>>();
        this.skinData = dictionary29;
        Dictionary<EHat, HatData> dictionary210 = new Dictionary<EHat, HatData>();
        this.hatData = dictionary210;
        {} return;
    }
}
