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
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5149

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UnlocksUi : MonoBehaviour
{
    [global::System.NonSerialized] public List<UnlockContainer> unlockContainers; // 0x20
    public GameObject unlockContainerPrefab; // 0x28
    public Transform contentParent; // 0x30
    public ButtonNavigationSelectionOnly tabButtons; // 0x38
    public TabGridNavigation tabGridNavigation; // 0x40
    public GameObject exclChar; // 0x48
    public GameObject exclWeapon; // 0x50
    public GameObject exclTome; // 0x58
    public GameObject exclItem; // 0x60
    public GameObject exclHats; // 0x68
    public GameObject[] exclamationMarks; // 0x70
    // RVA: 0x37D1E0 VA: 0x18037D1E0
    public void Awake()
    {
        if (this.tabButtons == null)
        {
            ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.tabButtons;
        }
        else
        {
            Action<int> action11 = this.tabButtons.A_ButtonSelected;
            ButtonNavigationSelectionOnly buttonNavigationSelectionOnly2 = this.tabButtons;
            Action<int> action12 = new Action<int>(this.OnTabSelected);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                buttonNavigationSelectionOnly2.A_ButtonSelected = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                buttonNavigationSelectionOnly2.A_ButtonSelected = null;
            }
            Action action1 = UnlockContainer.A_RemovedAlert;
            Action action2 = new Action(this.UpdateExclamationMarks);
            Delegate delegate2 = Delegate.Combine(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                UnlockContainer.A_RemovedAlert = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                UnlockContainer.A_RemovedAlert = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if (saveManager1.progression == null)
                {
                    var obj20 = saveManager1.progression;
                }
                else
                {
                    MenuMeta menuMeta1 = saveManager1.progression.menuMeta;
                    if (menuMeta1 != null)
                    {
                        menuMeta1.hasVisitedUnlocks = true;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x37D610 VA: 0x18037D610
    public void OnDestroy()
    {
        if (this.tabButtons == null)
        {
            throw new NullReferenceException();
        }
        Action<int> action11 = this.tabButtons.A_ButtonSelected;
        ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.tabButtons;
        Action<int> action12 = new Action<int>(this.OnTabSelected);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<int> action13 = delegate1 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            buttonNavigationSelectionOnly1.A_ButtonSelected = action13;
            Action<int> action14 = delegate1 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            buttonNavigationSelectionOnly1.A_ButtonSelected = null;
        }
        Action action1 = UnlockContainer.A_RemovedAlert;
        Action action2 = new Action(this.UpdateExclamationMarks);
        Delegate delegate2 = Delegate.Remove(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            UnlockContainer.A_RemovedAlert = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UnlockContainer.A_RemovedAlert = null;
        }
    }
    // RVA: 0x37D810 VA: 0x18037D810
    public void OnEnable()
    {
        this.UpdateExclamationMarks(); return;
    }
    // RVA: 0x37D460 VA: 0x18037D460
    public void FocusCharacterPurchase(CharacterData character)
    {
        this.tabButtons.ButtonPressed(0, false);
        foreach (UnlockContainer c in this.unlockContainers) if (c.unlockable == character) ButtonManager.ForceHoverButton(c.GetComponent<MyButton>());
    }
    // RVA: 0x37DD60 VA: 0x18037DD60
    public void UpdateExclamationMarks()
    {
        HashSet<string> fresh = SaveManager.__field_Instance.progression.newUnlockables;
        DataManager data = DataManager.Instance;
        this.exclChar.SetActive(data.unsortedCharacterData.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclWeapon.SetActive(data.unsortedWeapons.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclTome.SetActive(data.unsortedTomes.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclItem.SetActive(data.unsortedItems.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclHats.SetActive(data.unsortedHats.Any(u => fresh.Contains(u.GetInternalName())));
    }
    // RVA: 0x37D820 VA: 0x18037D820
    public void OnTabSelected(int index)
    {
        IEnumerable source;
        switch (index)
        {
            case 0: source = DataManager.Instance.unsortedCharacterData; break;
            case 1: source = DataManager.Instance.unsortedWeapons; break;
            case 2: source = DataManager.Instance.unsortedTomes; break;
            case 3: source = DataManager.Instance.unsortedItems; break;
            case 4: source = DataManager.Instance.unsortedHats; break;
            default: return;
        }
        this.Refresh(source.Cast<UnlockableBase>().ToList());
    }
    // RVA: 0x37D980 VA: 0x18037D980
    public void Refresh(List<UnlockableBase> unlockables)
    {
        object obj3;
        List<UnlockableBase> list17;
        int num2;
        List<UnlockableBase> list18;
        int num3;
        UnlocksUi unlocksUi2;
        object obj26;
        List<UnlockableBase> list11 = unlockables;
        UnlocksUi unlocksUi1 = this;
        if (unlockables != null)
        {
            goto L_18037dd4e;
        }
        L_18037dd41:
        throw new NullReferenceException();
        L_18037dd4e:
        unlockables.Sort();
        if (this.unlockContainers == null)
        {
            throw new NullReferenceException();
        }
        if (global::WebPort.Raw.L(this.unlockContainers)._size > 0)
        {
            List<UnlockContainer> list12 = this.unlockContainers;
        }
        else
        {
            GameObject gameObject1 = this.unlockContainerPrefab;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            List<UnlockContainer> list13 = this.unlockContainers;
            UnlockContainer unlockContainer1 = gameObject1.GetComponent<UnlockContainer>();
            object obj8 = (global::WebPort.Raw.Add(list13, unlockContainer1));
        }
        List<UnlockableBase> list14 = unlockables;
        if (this.unlockContainers == null)
        {
            throw new NullReferenceException();
        }
        List<UnlockContainer>.Enumerator list15 = this.unlockContainers.GetEnumerator();
        List<UnlockContainer>.Enumerator list16 = list15;
        ;
        long num1 = 0;
        object obj14 = null;
        try
        {
            while (true)
            {
                if (!(list16.MoveNext()))
                {
                    break;
                }
                if (list16.Current == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = list16.Current.gameObject;
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject2.SetActive(false);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
            list17 = list14;
            num2 = 0;
            list18 = list11;
            num3 = 0;
            unlocksUi2 = unlocksUi1;
        }
        list16.Dispose();
        list17 = unlockables;
        num2 = 0;
        list18 = unlockables;
        num3 = 0;
        unlocksUi2 = this;
        while (true)
        {
            int num4;
            if (num3 >= global::WebPort.Raw.L(list17)._size)
            {
                goto L_18037dcee;
            }
            UnlockableBase unlockableBase1 = list18[num3];
            if (unlockableBase1 == null)
            {
                break;
            }
            if (!unlockableBase1.isEnabled)
            {
                num4 = num2;
                num2 = num4;
                num3 += 1;
            }
            else
            {
                UnlockableBase unlockableBase2 = list18[num3];
                if (unlockableBase2 == null)
                {
                    break;
                }
                if (!unlockableBase2.showInUnlocks)
                {
                    num4 = num2;
                    num2 = num4;
                    num3 += 1;
                }
                else
                {
                    if (unlocksUi2.unlockContainers == null)
                    {
                        obj3 = unlocksUi2.unlockContainers;
                        break;
                    }
                    if (num2 < global::WebPort.Raw.L(unlocksUi2.unlockContainers)._size)
                    {
                        List<UnlockContainer> list19 = unlocksUi2.unlockContainers;
                    }
                    else
                    {
                        Transform transform1 = unlocksUi2.contentParent;
                        GameObject gameObject3 = unlocksUi2.unlockContainerPrefab;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, transform1);
                        if (gameObject4 == null)
                        {
                            break;
                        }
                        UnlockContainer unlockContainer2 = gameObject4.GetComponent<UnlockContainer>();
                        if (unlocksUi2.unlockContainers == null)
                        {
                            obj26 = unlocksUi2.unlockContainers;
                            break;
                        }
                        object obj27 = (global::WebPort.Raw.Add(unlocksUi2.unlockContainers, unlockContainer2));
                    }
                    if (unlocksUi2.unlockContainers == null)
                    {
                        obj26 = unlocksUi2.unlockContainers;
                        break;
                    }
                    UnlockContainer unlockContainer3 = unlocksUi2.unlockContainers[num2];
                    UnlockableBase unlockableBase3 = list18[num3];
                    if (unlockContainer3 == null)
                    {
                        break;
                    }
                    unlockContainer3.Set(unlockableBase3);
                    if (unlocksUi2.unlockContainers == null)
                    {
                        obj26 = unlocksUi2.unlockContainers;
                        break;
                    }
                    UnlockContainer unlockContainer4 = unlocksUi2.unlockContainers[num2];
                    if (unlockContainer4 == null)
                    {
                        break;
                    }
                    GameObject gameObject5 = unlockContainer4.gameObject;
                    if (gameObject5 == null)
                    {
                        break;
                    }
                    gameObject5.SetActive(true);
                    num4 = num2 + 1;
                    num2 = num4;
                    num3 += 1;
                }
            }
        }
        throw new NullReferenceException();
        L_18037dcee:
        if (unlocksUi2.tabButtons == null)
        {
            throw new NullReferenceException();
        }
        if (unlocksUi2.tabButtons.buttons == null)
        {
            throw new NullReferenceException();
        }
        int num5 = unlocksUi2.tabButtons.current;
        long num6 = unchecked((long)(int)(num5));
        if (unchecked((uint)(unchecked((int)(num6)))) >= unchecked((uint)(unlocksUi2.tabButtons.buttons.Length)))
        {
            throw new IndexOutOfRangeException();
        }
        MyButtonTabs myButtonTabs1 = unlocksUi2.tabButtons.buttons[num6];
        if (myButtonTabs1 == null)
        {
            throw new NullReferenceException();
        }
        TabGridNavigation tabGridNavigation1 = unlocksUi2.tabGridNavigation;
        Button button1 = myButtonTabs1.GetButton();
        if (tabGridNavigation1 == null)
        {
            throw new NullReferenceException();
        }
        tabGridNavigation1.Set(button1);
        return;
        L_18037dd47:
        throw new NullReferenceException();
        L_18037dd4d:
        throw new NullReferenceException();
    }
    // RVA: 0x37E2F0 VA: 0x18037E2F0
    public UnlocksUi() : base()
    {
        List<UnlockContainer> list11 = new List<UnlockContainer>();
        this.unlockContainers = list11;
        {} return;
    }

    public sealed partial class __c__DisplayClass9_0
    {
        public string internalName; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass9_0() : base()
        {
        }
        // RVA: 0x379850 VA: 0x180379850
        public bool _UpdateExclamationMarks_b__0(CharacterData c)
        {
            if (c == null)
            {
                throw new NullReferenceException();
            }
            string text1 = c.GetInternalName();
            return text1 == this.internalName;
        }
        // RVA: 0x379850 VA: 0x180379850
        public bool _UpdateExclamationMarks_b__1(WeaponData w)
        {
            if (w == null)
            {
                throw new NullReferenceException();
            }
            string text1 = w.GetInternalName();
            return text1 == this.internalName;
        }
        // RVA: 0x379850 VA: 0x180379850
        public bool _UpdateExclamationMarks_b__2(TomeData t)
        {
            if (t == null)
            {
                throw new NullReferenceException();
            }
            string text1 = t.GetInternalName();
            return text1 == this.internalName;
        }
        // RVA: 0x379850 VA: 0x180379850
        public bool _UpdateExclamationMarks_b__3(ItemData i)
        {
            if (i == null)
            {
                throw new NullReferenceException();
            }
            string text1 = i.GetInternalName();
            return text1 == this.internalName;
        }
        // RVA: 0x379850 VA: 0x180379850
        public bool _UpdateExclamationMarks_b__4(HatData i)
        {
            if (i == null)
            {
                throw new NullReferenceException();
            }
            string text1 = i.GetInternalName();
            return text1 == this.internalName;
        }
    }
}
