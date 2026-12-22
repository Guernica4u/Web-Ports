using System.Linq;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
using System.Collections;
using Rewired;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5143

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UnlockContainer : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
    public UnlockableBase unlockable; // 0x20
    public RawImage icon; // 0x28
    public RawImage fullReleaseOnly; // 0x30
    public RawImage backgroundLocked; // 0x38
    public RawImage backgroundUnlocked; // 0x40
    public Texture t_unknown; // 0x48
    public string requirementsString; // 0x50
    public bool isUnlocked; // 0x58
    public bool fullGameOnly; // 0x59
    public bool isPurchased; // 0x5a
    public GameObject notPurchasedOverlay; // 0x60
    public TextMeshProUGUI t_price; // 0x68
    public GameObject alert; // 0x70
    public GameObject activationToggle; // 0x78
    public GameObject activationToggleCheckmark; // 0x80
    public GameObject unactivatedOverlay; // 0x88
    [global::System.NonSerialized] public Button button; // 0x90
    public static Action<UnlockContainer> A_Selected; // static @0x0
    public static Action<UnlockContainer> A_Clicked; // static @0x8
    public Color defaultBackgroundColor; // 0x98
    public bool visualsOnlyNoButton; // 0xa8
    public static Action A_RemovedAlert; // static @0x10
    // RVA: 0x379970 VA: 0x180379970
    public void Awake()
    {
        Button button1 = (((Component)this)).GetComponent<Button>();
        this.button = button1;
        Action<UnlockableBase> action11 = UnlocksFooter.A_Purchased;
        Action<UnlockableBase> action12 = new Action<UnlockableBase>(this.OnPurchased);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<UnlockableBase> action13 = delegate1 as Action<UnlockableBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            UnlocksFooter.A_Purchased = action13;
            Action<UnlockableBase> action14 = delegate1 as Action<UnlockableBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UnlocksFooter.A_Purchased = null;
        }
    }
    // RVA: 0x379C20 VA: 0x180379C20
    public void OnDestroy()
    {
        Action<UnlockableBase> action11 = UnlocksFooter.A_Purchased;
        Action<UnlockableBase> action12 = new Action<UnlockableBase>(this.OnPurchased);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<UnlockableBase> action13 = delegate1 as Action<UnlockableBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            UnlocksFooter.A_Purchased = action13;
            Action<UnlockableBase> action14 = delegate1 as Action<UnlockableBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UnlocksFooter.A_Purchased = null;
        }
    }
    // RVA: 0x379D50 VA: 0x180379D50
    public void OnEnable()
    {
        UnlockableBase unlockableBase1 = this.unlockable;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (unlockableBase1 != null)
        {
            this.Set(this.unlockable);
        }
    }
    // RVA: 0x37A310 VA: 0x18037A310
    public void Set(UnlockableBase unlockable)
    {
        this.unlockable = unlockable;
        this.icon.enabled = true;
        this.backgroundUnlocked.color = this.GetBackgroundColor(unlockable);
        this.fullGameOnly = !unlockable.isEnabled;
        this.isUnlocked = !this.fullGameOnly && MyAchievements.IsUnlocked(unlockable, out this.requirementsString);
        this.fullReleaseOnly.gameObject.SetActive(this.fullGameOnly);
        this.icon.texture = this.fullGameOnly ? this.t_unknown : unlockable.GetIcon();
        this.backgroundUnlocked.color = this.GetBackgroundColor(unlockable);
        this.isPurchased = MyAchievements.IsPurchased(unlockable);
        this.notPurchasedOverlay.SetActive(this.isUnlocked && !this.isPurchased);
        this.t_price.text = string.Format("<size=110%><sprite name=silver></size> {0:N0}", unlockable.GetPrice());
        SaveManager sm = SaveManager.__field_Instance;
        this.alert.SetActive(sm != null && sm.progression.newUnlockables.Contains(unlockable.GetInternalName()));
        this.SetUnlocked(this.isUnlocked);
        if (this.activationToggle == null) return;
        bool toggle = this.isPurchased && MyAchievements.CanToggleActivation(unlockable);
        this.activationToggle.SetActive(toggle);
        if (!toggle) { this.unactivatedOverlay.SetActive(false); return; }
        this.activationToggleCheckmark.SetActive(MyAchievements.IsActivated(unlockable));
        this.unactivatedOverlay.SetActive(!this.activationToggleCheckmark.activeSelf);
    }
    // RVA: 0x37A1F0 VA: 0x18037A1F0
    public void SetEmpty()
    {
        if (this.icon == null)
        {
            var obj1 = this.icon;
        }
        else
        {
            this.icon.enabled = false;
            GameObject gameObject1 = this.notPurchasedOverlay;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x37A230 VA: 0x18037A230
    public void SetUnlocked(bool isUnlocked)
    {
        this.icon.color = isUnlocked ? Color.white : Color.black;
        this.backgroundLocked.gameObject.SetActive(!isUnlocked);
        this.backgroundUnlocked.gameObject.SetActive(isUnlocked);
    }
    // RVA: 0x37A0A0 VA: 0x18037A0A0
    public void SetAchievement(MyAchievement ach)
    {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (ach != null);
        bool flag3;
        if (flag1)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag2 = MyAchievements.IsUnlocked(ach);
            flag3 = flag2;
        }
        else
        {
            flag3 = flag1;
        }
        if (this != null)
        {
            this.isUnlocked = flag3;
            this.SetUnlocked(flag3);
            if (this.icon == null)
            {
                RawImage rawImage1 = this.icon;
            }
            else
            {
                object obj4;
                this.icon.enabled = true;
                if (!(ach != null))
                {
                    IconManager iconManager1 = IconManager.Instance;
                    if (iconManager1 == null)
                    {
                        obj4 = this.icon;
                    }
                    else if (this.icon == null)
                    {
                        obj4 = this.icon;
                    }
                    else
                    {
                        this.icon.texture = iconManager1.questionMark; return;
                    }
                }
                else if (ach == null)
                {
                    obj4 = this.icon;
                }
                else
                {
                    RawImage rawImage2 = this.icon;
                    Texture texture1 = ach.GetIcon();
                    if (rawImage2 != null)
                    {
                        rawImage2.texture = texture1; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x379AD0 VA: 0x180379AD0
    public Color GetBackgroundColor(UnlockableBase unlockable)
    {
        if (unlockable is ItemData item) return Color.Lerp(item.GetColor(), Color.white, 0.25f);
        return this.defaultBackgroundColor;
    }
    // RVA: 0x379E40 VA: 0x180379E40 Slot: 4
    public void OnSelect(BaseEventData eventData)
    {
        if (this.visualsOnlyNoButton) return;
        if (this.unlockable != null && SaveManager.__field_Instance.progression.newUnlockables.Remove(this.unlockable.GetInternalName()))
        {
            this.alert.SetActive(false);
            if (A_RemovedAlert != null) A_RemovedAlert();
        }
        if (A_Selected != null) A_Selected(this);
    }
    // RVA: 0x37A8B0 VA: 0x18037A8B0
    public void ToggleActivation()
    {
        if (this.activationToggle == null || !MyAchievements.IsPurchased(this.unlockable) || !MyAchievements.CanToggleActivation(this.unlockable)) return;
        bool activate = !MyAchievements.IsActivated(this.unlockable);
        this.activationToggleCheckmark.SetActive(activate);
        this.unactivatedOverlay.SetActive(!activate);
        HashSet<string> off = SaveManager.__field_Instance.progression.inactivated;
        if (activate) off.Remove(this.unlockable.GetInternalName());
        else off.Add(this.unlockable.GetInternalName());
    }
    // RVA: 0x379DC0 VA: 0x180379DC0
    public void OnPurchased(UnlockableBase unlockable)
    {
        UnlockableBase unlockableBase1 = this.unlockable;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (unlockable == unlockableBase1)
        {
            this.Set(unlockable);
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UnlockContainer() : base()
    {
        {} return;
    }
}
