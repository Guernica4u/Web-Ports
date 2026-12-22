// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4972

using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class XpAndGoldHUD : MonoBehaviour
{
    public XpAndGoldText xpText; // 0x20
    public XpAndGoldText goldText; // 0x28
    public XpAndGoldText silverText; // 0x30
    // RVA: 0x5469A0 VA: 0x1805469A0
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerInventory).TypeHandle);
        Action<PlayerInventory, int> action21 = PlayerInventory.A_GoldChange;
        Action<PlayerInventory, int> action22 = new Action<PlayerInventory, int>(this.OnGoldIncrease);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<PlayerInventory, int> action23 = delegate1 as Action<PlayerInventory, int>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            PlayerInventory.A_GoldChange = action23;
            Action<PlayerInventory, int> action24 = delegate1 as Action<PlayerInventory, int>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerInventory.A_GoldChange = null;
        }
        Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
        Action<int> action12 = new Action<int>(this.OnSilverChange);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<int> action13 = delegate2 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_SilverChanged = action13;
            Action<int> action14 = delegate2 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_SilverChanged = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
        Action<PlayerXp, int> action25 = PlayerXp.A_XpAdded;
        Action<PlayerXp, int> action26 = new Action<PlayerXp, int>(this.OnXpIncrease);
        Delegate delegate3 = Delegate.Combine(action25, action26);
        if (delegate3 != null)
        {
            Action<PlayerXp, int> action27 = delegate3 as Action<PlayerXp, int>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            PlayerXp.A_XpAdded = action27;
            Action<PlayerXp, int> action28 = delegate3 as Action<PlayerXp, int>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerXp.A_XpAdded = null;
        }
    }
    // RVA: 0x546DB0 VA: 0x180546DB0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerInventory).TypeHandle);
        Action<PlayerInventory, int> action21 = PlayerInventory.A_GoldChange;
        Action<PlayerInventory, int> action22 = new Action<PlayerInventory, int>(this.OnGoldIncrease);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<PlayerInventory, int> action23 = delegate1 as Action<PlayerInventory, int>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            PlayerInventory.A_GoldChange = action23;
            Action<PlayerInventory, int> action24 = delegate1 as Action<PlayerInventory, int>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerInventory.A_GoldChange = null;
        }
        Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
        Action<int> action12 = new Action<int>(this.OnSilverChange);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<int> action13 = delegate2 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_SilverChanged = action13;
            Action<int> action14 = delegate2 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_SilverChanged = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
        Action<PlayerXp, int> action25 = PlayerXp.A_XpAdded;
        Action<PlayerXp, int> action26 = new Action<PlayerXp, int>(this.OnXpIncrease);
        Delegate delegate3 = Delegate.Remove(action25, action26);
        if (delegate3 != null)
        {
            Action<PlayerXp, int> action27 = delegate3 as Action<PlayerXp, int>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            PlayerXp.A_XpAdded = action27;
            Action<PlayerXp, int> action28 = delegate3 as Action<PlayerXp, int>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerXp.A_XpAdded = null;
        }
    }
    // RVA: 0x547110 VA: 0x180547110
    public void OnGoldIncrease(PlayerInventory inv, int amount)
    {
        if (!(this.IsActive()))
        {
            return;
        }
        if (this.goldText == null)
        {
            throw new NullReferenceException();
        }
        this.goldText.Add(amount);
    }
    // RVA: 0x547190 VA: 0x180547190
    public void OnXpIncrease(PlayerXp pXp, int amount)
    {
        if (!(this.IsActive()))
        {
            return;
        }
        if (this.xpText == null)
        {
            throw new NullReferenceException();
        }
        this.xpText.Add(amount);
    }
    // RVA: 0x547150 VA: 0x180547150
    public void OnSilverChange(int amount)
    {
        if (!(this.IsActive()))
        {
            return;
        }
        if (this.silverText == null)
        {
            throw new NullReferenceException();
        }
        this.silverText.Add(amount);
    }
    // RVA: 0x546D00 VA: 0x180546D00
    public bool IsActive()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.config == null)
            {
                obj2 = saveManager1.config;
            }
            else
            {
                CFVisualsSettings cfVisualsSettings1 = saveManager1.config.cfVisualsSettings;
                if (cfVisualsSettings1 == null)
                {
                    obj2 = saveManager1.config;
                }
                else
                {
                    int num1 = saveManager1.config.cfVisualsSettings.xp_gold_hud;
                    return num1 == 1;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public XpAndGoldHUD() : base()
    {
        {} return;
    }
}
