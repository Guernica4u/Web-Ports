using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5127

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __RawAddr;

public partial class EnumSetting : BetterSetting
{
    public TextMeshProUGUI valueText; // 0xa8
    // RVA: 0x369370 VA: 0x180369370
    public void UpdateValue(int dir)
    {
        unsafe
        {
            object obj3 = this._settingValue;
            if (obj3 != null)
            {
                if (!(obj3 is int))
                {
                    throw new InvalidCastException();
                }
                int obj4 = (int)obj3;
                int num1 = obj4 + dir;
                if ((num1) < 0)
                {
                    return;
                }
                if (this.options == null)
                {
                    string[] textArray1 = this.options;
                }
                else
                {
                    if (num1 >= this.options.Length)
                    {
                        string[] textArray2 = this.options;
                        return;
                    }
                    object obj7 = (object)(num1);
                    this._settingValue = obj7;
                    this.ShowValue();
                    if (this.saveAction == null)
                    {
                        throw new NullReferenceException();
                    }
                    IntPtr num3 = default;
                    this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x368EF0 VA: 0x180368EF0 Slot: 5
    public override void ControllerInputDir(int dir, float multiplier)
    {
        unsafe
        {
            object obj3 = this._settingValue;
            if (obj3 != null)
            {
                if (!(obj3 is int))
                {
                    throw new InvalidCastException();
                }
                int obj4 = (int)obj3;
                int num1 = obj4 + dir;
                if ((num1) < 0)
                {
                    return;
                }
                if (this.options == null)
                {
                    string[] textArray1 = this.options;
                }
                else
                {
                    if (num1 >= this.options.Length)
                    {
                        string[] textArray2 = this.options;
                        return;
                    }
                    object obj7 = (object)(num1);
                    this._settingValue = obj7;
                    this.ShowValue();
                    if (this.saveAction == null)
                    {
                        throw new NullReferenceException();
                    }
                    IntPtr num3 = default;
                    this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x368FD0 VA: 0x180368FD0 Slot: 7
    public override void ShowValue()
    {
        int v = this._settingValue is int i ? i : 0;
        if (this.options.Length == 0 || v < 0 || v >= this.options.Length)
        {
            Debug.LogError(string.Format("Setting {0} has invalid value. Value: {1}, options length: {2}", this._settingName, v, this.options.Length));
            return;
        }
        var sb = new System.Text.StringBuilder(ConfigSettingsUtility.GetSettingEnumLocalized(this.options[v]) + "\n<size=45%>");
        for (int k = 0; k < this.options.Length; k++)
        {
            sb.Append(k == v ? "<sprite name=\"CircleFilled\">" : "<sprite name=\"CircleHollow\">");
            if (k != this.options.Length - 1) sb.Append("  ");
        }
        this.valueText.text = sb.ToString();
    }
    // RVA: 0x363D60 VA: 0x180363D60
    public int GetValue()
    {
        unsafe
        {
            object obj1 = this._settingValue;
            if (obj1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(obj1 is int))
            {
                throw new InvalidCastException();
            }
            int obj2 = (int)obj1;
            return obj2;
        }
    }
    // RVA: 0x363F50 VA: 0x180363F50
    public EnumSetting() : base()
    {
    }
}
