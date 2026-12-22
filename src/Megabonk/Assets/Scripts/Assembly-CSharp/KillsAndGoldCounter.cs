using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4961

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class KillsAndGoldCounter : MonoBehaviour
{
    public TextMeshProUGUI t_gold; // 0x20
    public TextMeshProUGUI t_kills; // 0x28
    public TextMeshProUGUI t_silver; // 0x30
    public TextMeshProUGUI t_chestPrice; // 0x38
    [global::System.NonSerialized] public string killsString; // 0x40
    [global::System.NonSerialized] public bool queuedKillsUpdate; // 0x48
    [global::System.NonSerialized] public bool queuedGoldUpdate; // 0x49
    // RVA: 0x53BB80 VA: 0x18053BB80
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(myPlayer1 != null))
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            if (MyPlayer.Instance.inventory == null)
            {
                return;
            }
            if (MyPlayer.Instance != null)
            {
                this.OnSilverChange(0);
                this.UpdateGoldCounter();
                this.UpdateKillCounter();
                this.OnChestPriceIncreased();
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53A8F0 VA: 0x18053A8F0
    public void Awake()
    {
        this.UpdateKillCounter();
        this.queuedGoldUpdate = true;
        this.OnSilverChange(0);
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
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInitialized);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action17 = delegate3 as Action<PlayerInventory>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action17;
            Action<PlayerInventory> action18 = delegate3 as Action<PlayerInventory>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
        Action<string, float> action25 = RunStats.A_StatChange;
        Action<string, float> action26 = new Action<string, float>(this.OnRunStatChanged);
        Delegate delegate4 = Delegate.Combine(action25, action26);
        if (delegate4 != null)
        {
            Action<string, float> action27 = delegate4 as Action<string, float>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            RunStats.A_StatChange = action27;
            Action<string, float> action28 = delegate4 as Action<string, float>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            RunStats.A_StatChange = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        Action action1 = MoneyUtility.A_ChestPriceIncreased;
        Action action2 = new Action(this.OnChestPriceIncreased);
        Delegate delegate5 = Delegate.Combine(action1, action2);
        if (delegate5 != null)
        {
            Action action = delegate5 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MoneyUtility.A_ChestPriceIncreased = action;
            Action action3 = delegate5 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MoneyUtility.A_ChestPriceIncreased = null;
        }
        Action action4 = SpawnPlayerPortal.A_PortalClosed;
        Action action5 = new Action(this.OnSpawnFinished);
        Delegate delegate6 = Delegate.Combine(action4, action5);
        if (delegate6 != null)
        {
            Action action6 = delegate6 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalClosed = action6;
            Action action7 = delegate6 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalClosed = null;
        }
        Action<EStat> action19 = PlayerStatsNew.A_StatUpdate;
        Action<EStat> action110 = new Action<EStat>(this.OnStatsUpdated);
        Delegate delegate7 = Delegate.Combine(action19, action110);
        if (delegate7 != null)
        {
            Action<EStat> action111 = delegate7 as Action<EStat>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatsNew.A_StatUpdate = action111;
            Action<EStat> action112 = delegate7 as Action<EStat>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatsNew.A_StatUpdate = null;
        }
    }
    // RVA: 0x53B100 VA: 0x18053B100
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
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInitialized);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action17 = delegate3 as Action<PlayerInventory>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action17;
            Action<PlayerInventory> action18 = delegate3 as Action<PlayerInventory>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
        Action<string, float> action25 = RunStats.A_StatChange;
        Action<string, float> action26 = new Action<string, float>(this.OnRunStatChanged);
        Delegate delegate4 = Delegate.Remove(action25, action26);
        if (delegate4 != null)
        {
            Action<string, float> action27 = delegate4 as Action<string, float>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            RunStats.A_StatChange = action27;
            Action<string, float> action28 = delegate4 as Action<string, float>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            RunStats.A_StatChange = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        Action action1 = MoneyUtility.A_ChestPriceIncreased;
        Action action2 = new Action(this.OnChestPriceIncreased);
        Delegate delegate5 = Delegate.Remove(action1, action2);
        if (delegate5 != null)
        {
            Action action = delegate5 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MoneyUtility.A_ChestPriceIncreased = action;
            Action action3 = delegate5 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MoneyUtility.A_ChestPriceIncreased = null;
        }
        Action action4 = SpawnPlayerPortal.A_PortalClosed;
        Action action5 = new Action(this.OnSpawnFinished);
        Delegate delegate6 = Delegate.Remove(action4, action5);
        if (delegate6 != null)
        {
            Action action6 = delegate6 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalClosed = action6;
            Action action7 = delegate6 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalClosed = null;
        }
        Action<EStat> action19 = PlayerStatsNew.A_StatUpdate;
        Action<EStat> action110 = new Action<EStat>(this.OnStatsUpdated);
        Delegate delegate7 = Delegate.Remove(action19, action110);
        if (delegate7 != null)
        {
            Action<EStat> action111 = delegate7 as Action<EStat>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatsNew.A_StatUpdate = action111;
            Action<EStat> action112 = delegate7 as Action<EStat>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatsNew.A_StatUpdate = null;
        }
    }
    // RVA: 0x53B870 VA: 0x18053B870
    public void OnInventoryInitialized(PlayerInventory inv)
    {
        this.OnSilverChange(0);
        this.UpdateGoldCounter();
        this.UpdateKillCounter();
        this.OnChestPriceIncreased(); return;
    }
    // RVA: 0x53BEE0 VA: 0x18053BEE0
    public void Update()
    {
        if (this.queuedKillsUpdate)
        {
            this.UpdateKillCounter();
        }
        if (!this.queuedGoldUpdate)
        {
            return;
        }
        this.UpdateGoldCounter(); return;
    }
    // RVA: 0x53B8B0 VA: 0x18053B8B0
    public void OnRunStatChanged(string stat, float value)
    {
        if ((stat) == (this.killsString))
        {
            this.queuedKillsUpdate = true;
        }
    }
    // RVA: 0x53B860 VA: 0x18053B860
    public void OnGoldIncrease(PlayerInventory inv, int amount)
    {
        this.queuedGoldUpdate = true;
    }
    // RVA: 0x53BE30 VA: 0x18053BE30
    public void UpdateKillCounter()
    {
        this.queuedKillsUpdate = false;
        TextMeshProUGUI textMeshProUgui1 = this.t_kills;
        RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
        int num1 = RunStats.GetStat(EMyStat.kills);
        object obj2 = (object)(num1);
        string text1 = string.Format("<size=120%><sprite name=skull></size> {0:N0}", obj2);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
    }
    // RVA: 0x53BCA0 VA: 0x18053BCA0
    public void UpdateGoldCounter()
    {
        int num1;
        string text2;
        TextMeshProUGUI textMeshProUgui2;
        this.queuedGoldUpdate = false;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            throw new NullReferenceException();
        }
        if (MyPlayer.Instance.inventory == null)
        {
            num1 = 0;
            object obj2 = (object)(num1);
            TextMeshProUGUI textMeshProUgui1 = this.t_gold;
            string text1 = string.Format("<size=110%><sprite name=gold></size> {0:N0}", obj2);
            if (textMeshProUgui1 == null)
            {
                throw new NullReferenceException();
            }
            text2 = text1;
            textMeshProUgui2 = textMeshProUgui1;
        }
        else
        {
            TextMeshProUGUI obj7;
            if (1 != 0)
            {
                obj7 = this.t_gold;
            }
            else
            {
                TextMeshProUGUI textMeshProUgui3 = this.t_gold;
                obj7 = textMeshProUgui3;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.inventory == null)
            {
                throw new NullReferenceException();
            }
            float real1 = myPlayer2.inventory.__field_gold;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real2 = Math.Floor(real1);
            num1 = (real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue);
            object obj13 = (object)(num1);
            string text3 = string.Format("<size=110%><sprite name=gold></size> {0:N0}", obj13);
            if (obj7 == null)
            {
                throw new NullReferenceException();
            }
            text2 = text3;
            textMeshProUgui2 = obj7;
        }
        textMeshProUgui2.text = text2;
    }
    // RVA: 0x53B8E0 VA: 0x18053B8E0
    public void OnSilverChange(int delta)
    {
        if (SaveManager.__field_Instance == null)
        {
            this.t_silver.text = string.Format("<size=110%><sprite name=silver></size> {0:N0}", 0);
            return;
        }
        int silver = (int)Math.Floor((float)SaveManager.__field_Instance.progression.silver);
        this.t_silver.text = string.Format("<size=110%><sprite name=silver></size> {0:N0}", silver);
    }
    // RVA: 0x53B060 VA: 0x18053B060
    public void OnChestPriceIncreased()
    {
        TextMeshProUGUI textMeshProUgui1 = this.t_chestPrice;
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        int num1 = MoneyUtility.GetChestPrice();
        object obj2 = (object)(num1);
        string text1 = string.Format("<size=115%><sprite name=chest></size><sprite name=gold>{0}", obj2);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
    }
    // RVA: 0x53BB00 VA: 0x18053BB00
    public void OnSpawnFinished()
    {
        this.OnChestPriceIncreased();
        this.Invoke("OnChestPriceIncreased", 0.1f); return;
    }
    // RVA: 0x53BB50 VA: 0x18053BB50
    public void OnStatsUpdated(EStat stat)
    {
        if (stat == EStat.ChestPriceMultiplier)
        {
            if (PlayerStats.HasStats())
            {
                this.OnChestPriceIncreased();
            }
        }
    }
    // RVA: 0x53BF20 VA: 0x18053BF20
    public KillsAndGoldCounter() : base()
    {
        Type type1 = typeof(EMyStat);
        string text1 = (EMyStat.kills).ToString();
        this.killsString = text1;
        {}
    }
}
