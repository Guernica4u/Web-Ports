using System.Collections;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5138

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ShopContainer : MonoBehaviour
{
    public RawImage icon; // 0x20
    [global::System.NonSerialized] public ShopItemData __field_data; // 0x28
    public Transform levelsParent; // 0x30
    public GameObject backgroundLocked; // 0x38
    public GameObject backgroundUnlocked; // 0x40
    public GameObject alert; // 0x48
    public ShopItemData data
    {
        // RVA: 0x375D50 VA: 0x180375D50
        get
        {
            return this.__field_data;
        }
        // RVA: 0x375D60 VA: 0x180375D60
        set
        {
            this.__field_data = value;
        }
    }
    // RVA: 0x375220 VA: 0x180375220
    public void Awake()
    {
        Action<ShopContainer> action11 = ShopWindow.A_LevelChanged;
        Action<ShopContainer> action12 = new Action<ShopContainer>(this.OnShopItemLevelChanged);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<ShopContainer> action13 = delegate1 as Action<ShopContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ShopWindow.A_LevelChanged = action13;
            Action<ShopContainer> action14 = delegate1 as Action<ShopContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ShopWindow.A_LevelChanged = null;
        }
        Action<ShopContainer> action15 = MyButtonShop.A_Select;
        Action<ShopContainer> action16 = new Action<ShopContainer>(this.OnButtonSelect);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<ShopContainer> action17 = delegate2 as Action<ShopContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonShop.A_Select = action17;
            Action<ShopContainer> action18 = delegate2 as Action<ShopContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonShop.A_Select = null;
        }
    }
    // RVA: 0x375440 VA: 0x180375440
    public void OnButtonSelect(ShopContainer shopBtn)
    {
        if (shopBtn != this || this.__field_data == null || SaveManager.__field_Instance == null) return;
        if (SaveManager.__field_Instance.progression.newShopItems.Remove(this.__field_data.GetInternalName())) this.alert.SetActive(false);
    }
    // RVA: 0x375670 VA: 0x180375670
    public void OnDestroy()
    {
        Action<ShopContainer> action11 = ShopWindow.A_LevelChanged;
        Action<ShopContainer> action12 = new Action<ShopContainer>(this.OnShopItemLevelChanged);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<ShopContainer> action13 = delegate1 as Action<ShopContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ShopWindow.A_LevelChanged = action13;
            Action<ShopContainer> action14 = delegate1 as Action<ShopContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ShopWindow.A_LevelChanged = null;
        }
    }
    // RVA: 0x375A90 VA: 0x180375A90
    public void Set(ShopItemData shopItemData)
    {
        object obj5;
        Color color1;
        ProgressionSaveFile progressionSaveFile1;
        string num1 = default;
        this.__field_data = shopItemData;
        if (shopItemData != null)
        {
            goto L_180375d3c;
        }
        L_180375d3b:
        throw new NullReferenceException();
        L_180375d3c:
        if (this.icon == null)
        {
            throw new NullReferenceException();
        }
        this.icon.texture = shopItemData.icon;
        ShopItemData shopItemData1 = this.__field_data;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        bool flag1 = MyAchievements.IsUnlocked(shopItemData1, out num1);
        if (this.icon == null)
        {
            throw new NullReferenceException();
        }
        if (flag1)
        {
            color1 = Color.white;
            this.icon.color = color1;
        }
        else
        {
            color1 = Color.black;
            this.icon.color = color1;
        }
        if (this.backgroundLocked == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.backgroundLocked.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(!(flag1));
        if (this.backgroundUnlocked == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject2 = this.backgroundUnlocked.gameObject;
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        gameObject2.SetActive(flag1);
        GameObject gameObject3 = this.alert;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameObject3 != null)
        {
            goto L_180375d3e;
        }
        L_180375cf3:
        GameObject gameObject4 = this.alert;
        if (!(gameObject4 != null))
        {
            goto L_180375d40;
        }
        if (this.alert != null)
        {
            goto L_180375d41;
        }
        obj5 = this.alert;
        throw new NullReferenceException();
        L_180375d41:
        int num2 = 0;
        L_180375d14:
        this.alert.SetActive(((num2) != 0));
        L_180375d40:
        this.RefreshLevel(flag1);
        return;
        L_180375d3e:
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 == null)
        {
            throw new NullReferenceException();
        }
        if (saveManager1.progression == null)
        {
            throw new NullReferenceException();
        }
        ShopItemData shopItemData2 = this.__field_data;
        if (shopItemData2 == null)
        {
            throw new NullReferenceException();
        }
        HashSet<string> hashSet11 = saveManager1.progression.newShopItems;
        string text1 = shopItemData2.GetInternalName();
        if (hashSet11 == null)
        {
            throw new NullReferenceException();
        }
        if (!(hashSet11.Contains(text1)))
        {
            goto L_180375cf3;
        }
        if (this.alert == null)
        {
            throw new NullReferenceException();
        }
        num2 = 1;
        goto L_180375d14;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Update()
    {
    }
    // RVA: 0x375880 VA: 0x180375880
    public void RefreshLevel(bool isUnlocked)
    {
        object obj8;
        Transform transform1 = this.levelsParent;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transform1 == null)
        {
            return;
        }
        if (this.levelsParent == null)
        {
            obj8 = this.levelsParent;
        }
        else
        {
            Transform transform2 = this.levelsParent;
            int num1 = 0;
            while (true)
            {
                object obj11;
                GameObject gameObject2;
                int num4;
                GameObject gameObject5;
                int num6;
                int num2 = transform2.childCount;
                if (num1 >= num2)
                {
                    return;
                }
                ShopItemData shopItemData1 = this.__field_data;
                if (shopItemData1 == null)
                {
                    break;
                }
                int num3 = shopItemData1.GetMaxLevel();
                if (this.levelsParent == null)
                {
                    obj11 = this.levelsParent;
                    break;
                }
                if (num1 >= num3)
                {
                    Transform transform3 = this.levelsParent.GetChild(num1);
                    if (transform3 == null)
                    {
                        break;
                    }
                    GameObject gameObject1 = transform3.gameObject;
                    if (gameObject1 == null)
                    {
                        break;
                    }
                    gameObject2 = gameObject1;
                    num4 = 0;
                }
                else
                {
                    Transform transform4 = this.levelsParent.GetChild(num1);
                    if (transform4 == null)
                    {
                        break;
                    }
                    GameObject gameObject3 = transform4.gameObject;
                    if (gameObject3 == null)
                    {
                        break;
                    }
                    gameObject2 = gameObject3;
                    num4 = 1;
                }
                gameObject2.SetActive(((num4) != 0));
                ShopItemData shopItemData2 = this.__field_data;
                if (shopItemData2 == null)
                {
                    break;
                }
                int num5 = shopItemData2.GetLevel();
                if (this.levelsParent == null)
                {
                    obj11 = this.levelsParent;
                    break;
                }
                if (num5 > num1)
                {
                    Transform transform5 = this.levelsParent.GetChild(num1);
                    if (transform5 == null)
                    {
                        break;
                    }
                    Transform transform6 = transform5.GetChild(0);
                    if (transform6 == null)
                    {
                        break;
                    }
                    GameObject gameObject4 = transform6.gameObject;
                    if (gameObject4 == null)
                    {
                        break;
                    }
                    gameObject5 = gameObject4;
                    num6 = 1;
                }
                else
                {
                    Transform transform7 = this.levelsParent.GetChild(num1);
                    if (transform7 == null)
                    {
                        break;
                    }
                    Transform transform8 = transform7.GetChild(0);
                    if (transform8 == null)
                    {
                        break;
                    }
                    GameObject gameObject6 = transform8.gameObject;
                    if (gameObject6 == null)
                    {
                        break;
                    }
                    gameObject5 = gameObject6;
                    num6 = 0;
                }
                gameObject5.SetActive(((num6) != 0));
                if (!(isUnlocked))
                {
                    if (this.levelsParent == null)
                    {
                        obj11 = this.levelsParent;
                        break;
                    }
                    Transform transform9 = this.levelsParent.GetChild(num1);
                    if (transform9 == null)
                    {
                        break;
                    }
                    GameObject gameObject7 = transform9.gameObject;
                    if (gameObject7 == null)
                    {
                        break;
                    }
                    gameObject7.SetActive(false);
                }
                if (this.levelsParent == null)
                {
                    obj8 = this.levelsParent;
                    break;
                }
                transform2 = this.levelsParent;
                num1 += 1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3757A0 VA: 0x1803757A0
    public void OnShopItemLevelChanged(ShopContainer shopContainer)
    {
        string num1 = default;
        if (shopContainer == null)
        {
            throw new NullReferenceException();
        }
        ShopItemData shopItemData1 = this.__field_data;
        ShopItemData shopItemData2 = shopContainer.__field_data;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (shopItemData2 == shopItemData1)
        {
            ShopItemData shopItemData3 = shopContainer.__field_data;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag2 = MyAchievements.IsUnlocked(shopItemData3, out num1);
            this.RefreshLevel(flag2);
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShopContainer() : base()
    {
        {} return;
    }
}
