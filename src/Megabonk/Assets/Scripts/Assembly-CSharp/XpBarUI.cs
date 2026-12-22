using System.Linq;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4974

using Assets.Scripts.Actors.Player;
using Assets.Scripts.UI.Localization;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class XpBarUI : MonoBehaviour
{
    public TextMeshProUGUI t_levelText; // 0x20
    public RawImage xpBar; // 0x28
    [global::System.NonSerialized] public Color defaultColor; // 0x30
    public Material rainbow; // 0x40
    [global::System.NonSerialized] public Material defaultMaterial; // 0x48
    [global::System.NonSerialized] public float desiredRatio; // 0x50
    // RVA: 0x547650 VA: 0x180547650
    public void Awake()
    {
        this.SetLevelText(0);
        if (this.xpBar == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.xpBar.color;
        this.defaultColor = color1;
        float real1 = color1.a;
        float real2 = color1.b;
        float real3 = color1.g;
        float real4 = color1.r;
        RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
        Action<PlayerXp, int> action21 = PlayerXp.A_XpAdded;
        Action<PlayerXp, int> action22 = new Action<PlayerXp, int>(this.OnXpIncrease);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<PlayerXp, int> action23 = delegate1 as Action<PlayerXp, int>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            PlayerXp.A_XpAdded = action23;
            Action<PlayerXp, int> action24 = delegate1 as Action<PlayerXp, int>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerXp.A_XpAdded = null;
        }
        Action<int> action11 = PlayerXp.A_LevelUp;
        Action<int> action12 = new Action<int>(this.OnLevelUp);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<int> action13 = delegate2 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerXp.A_LevelUp = action13;
            Action<int> action14 = delegate2 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerXp.A_LevelUp = null;
        }
        Action action1 = LevelupScreen.A_LevelupEnabled;
        Action action2 = new Action(this.OnLevelupShow);
        Delegate delegate3 = Delegate.Combine(action1, action2);
        if (delegate3 != null)
        {
            Action action = delegate3 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            LevelupScreen.A_LevelupEnabled = action;
            Action action3 = delegate3 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            LevelupScreen.A_LevelupEnabled = null;
        }
        Action action4 = LevelupScreen.A_LevelUpClose;
        Action action5 = new Action(this.OnLevelupHide);
        Delegate delegate4 = Delegate.Combine(action4, action5);
        if (delegate4 != null)
        {
            Action action6 = delegate4 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            LevelupScreen.A_LevelUpClose = action6;
            Action action7 = delegate4 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            LevelupScreen.A_LevelUpClose = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInitialized);
        Delegate delegate5 = Delegate.Combine(action15, action16);
        if (delegate5 != null)
        {
            Action<PlayerInventory> action17 = delegate5 as Action<PlayerInventory>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action17;
            Action<PlayerInventory> action18 = delegate5 as Action<PlayerInventory>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x547BC0 VA: 0x180547BC0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
        Action<PlayerXp, int> action21 = PlayerXp.A_XpAdded;
        Action<PlayerXp, int> action22 = new Action<PlayerXp, int>(this.OnXpIncrease);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<PlayerXp, int> action23 = delegate1 as Action<PlayerXp, int>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            PlayerXp.A_XpAdded = action23;
            Action<PlayerXp, int> action24 = delegate1 as Action<PlayerXp, int>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerXp.A_XpAdded = null;
        }
        Action<int> action11 = PlayerXp.A_LevelUp;
        Action<int> action12 = new Action<int>(this.OnLevelUp);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<int> action13 = delegate2 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerXp.A_LevelUp = action13;
            Action<int> action14 = delegate2 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerXp.A_LevelUp = null;
        }
        Action action1 = LevelupScreen.A_LevelupEnabled;
        Action action2 = new Action(this.OnLevelupShow);
        Delegate delegate3 = Delegate.Remove(action1, action2);
        if (delegate3 != null)
        {
            Action action = delegate3 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            LevelupScreen.A_LevelupEnabled = action;
            Action action3 = delegate3 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            LevelupScreen.A_LevelupEnabled = null;
        }
        Action action4 = LevelupScreen.A_LevelUpClose;
        Action action5 = new Action(this.OnLevelupHide);
        Delegate delegate4 = Delegate.Remove(action4, action5);
        if (delegate4 != null)
        {
            Action action6 = delegate4 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            LevelupScreen.A_LevelUpClose = action6;
            Action action7 = delegate4 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            LevelupScreen.A_LevelUpClose = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInitialized);
        Delegate delegate5 = Delegate.Remove(action15, action16);
        if (delegate5 != null)
        {
            Action<PlayerInventory> action17 = delegate5 as Action<PlayerInventory>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action17;
            Action<PlayerInventory> action18 = delegate5 as Action<PlayerInventory>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x548420 VA: 0x180548420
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
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 != null)
            {
                if (myPlayer3.inventory == null)
                {
                    var obj6 = myPlayer3.inventory;
                }
                else
                {
                    this.Refresh(myPlayer3.inventory.playerXp);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x548260 VA: 0x180548260
    public void Refresh(PlayerXp playerXp) { this.desiredRatio = Ratio(playerXp); this.SetLevelText(playerXp.level); }
    // RVA: 0x548320 VA: 0x180548320
    public void SetLevelText(int level)
    {
        int num1 = level;
        TextMeshProUGUI textMeshProUgui1 = this.t_levelText;
        Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
        string text1 = num1.ToString();
        if (dictionary21 != null)
        {
            dictionary21.Add("level", text1);
            string text2 = LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", dictionary21);
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = text2;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5480E0 VA: 0x1805480E0
    public void OnInventoryInitialized(PlayerInventory pInventory)
    {
        if (pInventory == null)
        {
            throw new NullReferenceException();
        }
        this.Refresh(pInventory.playerXp); return;
    }
    // RVA: 0x5481B0 VA: 0x1805481B0
    public void OnXpIncrease(PlayerXp pXp, int amount) { this.desiredRatio = Ratio(pXp); }
    // RVA: 0x548530 VA: 0x180548530
    public void Update()
    {
        float real8;
        float real9;
        Transform transform3;
        float real10;
        if (this.xpBar != null)
        {
            goto L_18054873e;
        }
        RawImage rawImage1 = this.xpBar;
        L_18054873d:
        throw new NullReferenceException();
        L_18054873e:
        if (LevelupScreen.isLevelingUp)
        {
            Transform transform1 = this.xpBar.transform;
            if (this.xpBar == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = this.xpBar.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform2.localScale;
            float real1 = vector31.x;
            float real2 = vector31.y;
            float real3 = vector31.z;
            float real4 = Time.deltaTime;
            float real5 = (0f > real4 * 8.0f) == true ? 0f : ((real4 * 8.0f) > (1.0f)) == false ? real4 * 8.0f : 1.0f;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            real8 = (1.0f - real2) * real5 + real2;
            real9 = (1.0f - real1) * real5 + real1;
            transform3 = transform1;
            real10 = (1.0f - real3) * real5 + real3;
        }
        else
        {
            Transform transform4 = this.xpBar.transform;
            if (this.xpBar == null)
            {
                throw new NullReferenceException();
            }
            Transform transform5 = this.xpBar.transform;
            if (transform5 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = transform5.localScale;
            float real11 = this.desiredRatio;
            float real12 = vector32.x;
            float real13 = vector32.y;
            float real14 = vector32.z;
            float real15 = Time.deltaTime;
            float real16 = (0f > real15 * 8.0f) == true ? 0f : ((real15 * 8.0f) > (1.0f)) == false ? real15 * 8.0f : 1.0f;
            if (transform4 == null)
            {
                throw new NullReferenceException();
            }
            real8 = (1.0f - real13) * real16 + real13;
            real9 = (real11 - real12) * real16 + real12;
            transform3 = transform4;
            real10 = (1.0f - real14) * real16 + real14;
        }
        transform3.localScale = new Vector3 { x = real9, y = real8, z = real10 };
    }
    // RVA: 0x548100 VA: 0x180548100
    public void OnLevelUp(int level)
    {
        this.SetLevelText(level); return;
    }
    // RVA: 0x548180 VA: 0x180548180
    public void OnLevelupShow()
    {
        if (this.xpBar == null)
        {
            throw new NullReferenceException();
        }
        this.xpBar.material = this.rainbow;
    }
    // RVA: 0x548110 VA: 0x180548110
    public void OnLevelupHide()
    {
        RawImage rawImage1;
        if (this.xpBar == null)
        {
            rawImage1 = this.xpBar;
        }
        else
        {
            this.xpBar.material = this.defaultMaterial;
            if (this.xpBar == null)
            {
                rawImage1 = this.xpBar;
            }
            else
            {
                Transform transform1 = this.xpBar.transform;
                if (transform1 != null)
                {
                    transform1.localScale = new Vector3 { x = 0.0f, y = 1.0f, z = 1.0f };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public XpBarUI() : base()
    {
        {} return;
    }
}
