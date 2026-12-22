using System.Collections;
using System.Linq;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4996

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InventoryItemPrefabUI : MonoBehaviour
{
    public RawImage icon; // 0x20
    public TextMeshProUGUI t_level; // 0x28
    public GameObject lockedOverlay; // 0x30
    public ToolTipObject toolTipObject; // 0x38
    [global::System.NonSerialized] public UnlockableBase item; // 0x40
    public GameObject banishedIcon; // 0x48
    // RVA: 0x538EE0 VA: 0x180538EE0
    public void Awake()
    {
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponToggled;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponToggled);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponToggled = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponToggled = null;
        }
    }
    // RVA: 0x539160 VA: 0x180539160
    public void OnDestroy()
    {
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponToggled;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponToggled);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponToggled = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponToggled = null;
        }
    }
    // RVA: 0x539290 VA: 0x180539290
    public void OnWeaponToggled(WeaponBase weaponBase)
    {
        if (weaponBase == null)
        {
            throw new NullReferenceException();
        }
        UnlockableBase unlockableBase1 = this.item;
        WeaponData weaponData1 = weaponBase.weaponData;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(weaponData1 != unlockableBase1))
        {
            bool flag2 = weaponBase.__field_enabled;
            this.RefreshEnabled(flag2);
        }
    }
    // RVA: 0x5394D0 VA: 0x1805394D0
    public void SetBanished()
    {
        this.t_level.text = string.Empty;
        this.banishedIcon.SetActive(true);
        this.icon.color = new Color(0.5f, 0.5f, 0.5f, 1f);
    }
    // RVA: 0x539550 VA: 0x180539550
    public void SetItem(UnlockableBase item)
    {
        this.item = item;
        this.lockedOverlay.SetActive(false);
        if (this.banishedIcon != null) this.banishedIcon.SetActive(false);
        this.icon.color = Color.white;
        this.icon.enabled = item != null;
        if (item == null) { this.t_level.text = ""; return; }
        this.icon.texture = item.GetIcon();
        int level = this.GetLevel(item);
        this.t_level.text = level > 99 ? level.ToString()
            : LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", new Dictionary<string, string> { { "level", level.ToString() } });
        if (this.toolTipObject != null) this.toolTipObject.text = "<size=120%>" + item.GetName() + ":</size> " + item.GetDescription();
        if (!(item is WeaponData w)) return;
        this.RefreshEnabled(!MyPlayer.Instance.inventory.weaponInventory.weapons.TryGetValue(w.eWeapon, out WeaponBase owned) || owned.__field_enabled);
    }
    // RVA: 0x539330 VA: 0x180539330
    public void RefreshEnabled(bool isEnabled)
    {
        if (this.toolTipObject != null)
        {
            this.toolTipObject.text = string.Concat("<size=120%>", this.item.GetName(), ":</size> ", this.item.GetDescription());
            if (!isEnabled)
            {
                this.toolTipObject.text = string.Concat(this.toolTipObject.text, " (Disabled)");
            }
        }
        this.icon.color = isEnabled ? Color.white : Color.black;
    }
    // RVA: 0x539A50 VA: 0x180539A50
    public void SetItem(EItem eItem)
    {
        if (DataManager.Instance != null)
        {
            goto L_180539cb0;
        }
        var obj5 = DataManager.Instance;
        L_180539caf:
        throw new NullReferenceException();
        L_180539cb0:
        ItemData itemData1 = DataManager.Instance.GetItem(eItem);
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (itemData1 == null);
        if (this.icon == null)
        {
            throw new NullReferenceException();
        }
        if (flag1)
        {
            this.icon.enabled = false;
            if (this.t_level == null)
            {
                throw new NullReferenceException();
            }
            this.t_level.text = "";
            return;
        }
        this.icon.enabled = true;
        if (itemData1 == null)
        {
            throw new NullReferenceException();
        }
        RawImage rawImage1 = this.icon;
        Texture texture1 = itemData1.GetIcon();
        if (rawImage1 == null)
        {
            throw new NullReferenceException();
        }
        rawImage1.texture = texture1;
        int num1 = this.GetLevel(itemData1);
        int num2 = num1;
        if (num1 <= 0)
        {
            if (this.t_level == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui1 = this.t_level;
            this.t_level.text = "";
        }
        else
        {
            TextMeshProUGUI textMeshProUgui2 = this.t_level;
            string text1 = num2.ToString();
            string text2 = string.Concat("x", text1);
            if (textMeshProUgui2 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui2.text = text2;
        }
        ToolTipObject toolTipObject1 = this.toolTipObject;
        if (!(toolTipObject1 != null))
        {
            return;
        }
        ToolTipObject toolTipObject2 = this.toolTipObject;
        string text3 = itemData1.GetName();
        string text4 = itemData1.GetDescription();
        string text5 = string.Concat("<size=120%>", text3, ":</size> ", text4);
        if (toolTipObject2 == null)
        {
            throw new NullReferenceException();
        }
        toolTipObject2.text = text5;
    }
    // RVA: 0x539010 VA: 0x180539010
    public int GetLevel(UnlockableBase item)
    {
        if (item == null) return 1;
        if (item is WeaponData weapon) return weapon.GetLevel();
        if (item is TomeData tome) return tome.GetLevel();
        if (!(item is ItemData itemData)) return 1;
        return MyPlayer.Instance.inventory.itemInventory.GetAmount(itemData.eItem);
    }
    // RVA: 0x539CC0 VA: 0x180539CC0
    public void SetUnavailable()
    {
        object obj1;
        if (this.lockedOverlay == null)
        {
            obj1 = this.lockedOverlay;
        }
        else
        {
            this.lockedOverlay.SetActive(true);
            if (this.icon == null)
            {
                obj1 = this.icon;
            }
            else
            {
                this.icon.enabled = false;
                if (this.t_level == null)
                {
                    obj1 = this.t_level;
                }
                else
                {
                    this.t_level.text = "";
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public InventoryItemPrefabUI() : base()
    {
        {} return;
    }
}
