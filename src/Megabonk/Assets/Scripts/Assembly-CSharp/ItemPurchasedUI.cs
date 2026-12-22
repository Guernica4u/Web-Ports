using System.Linq;
using UnityEngine.EventSystems;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
using Rewired;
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
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Movement;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5068

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ItemPurchasedUI : MonoBehaviour
{
    public GameObject content; // 0x20
    public RawImage background; // 0x28
    public RawImage itemDisplay; // 0x30
    public TextMeshProUGUI itemNameText; // 0x38
    public TextMeshProUGUI extraText; // 0x40
    public ParticleSystem ps; // 0x48
    [global::System.NonSerialized] public bool hasClaimedAchievement; // 0x50
    [global::System.NonSerialized] public float fadeInTime; // 0x54
    [global::System.NonSerialized] public float fadeOutTime; // 0x58
    [global::System.NonSerialized] public float cardDesiredScale; // 0x5c
    [global::System.NonSerialized] public float textDesiredScale; // 0x60
    [global::System.NonSerialized] public float desiredAlpha; // 0x64
    [global::System.NonSerialized] public float yRotation; // 0x68
    [global::System.NonSerialized] public float animatorTime; // 0x6c
    [global::System.NonSerialized] public float animatorSpeed; // 0x70
    public AudioSource sfx; // 0x78
    public Texture silverIcon; // 0x80
    // RVA: 0x568EA0 VA: 0x180568EA0
    public void Awake()
    {
        Action<UnlockableBase> action11 = UnlocksFooter.A_Purchased;
        Action<UnlockableBase> action12 = new Action<UnlockableBase>(this.OnItemPurchased);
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
        Action<MyAchievement> action15 = ProgressionSaveFile.A_AchievementClaimed;
        Action<MyAchievement> action16 = new Action<MyAchievement>(this.OnAchievementClaimed);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<MyAchievement> action17 = delegate2 as Action<MyAchievement>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_AchievementClaimed = action17;
            Action<MyAchievement> action18 = delegate2 as Action<MyAchievement>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_AchievementClaimed = null;
        }
        Action<SkinData> action19 = SkinContainer.A_Purchased;
        Action<SkinData> action110 = new Action<SkinData>(this.OnSkinPurchased);
        Delegate delegate3 = Delegate.Combine(action19, action110);
        if (delegate3 != null)
        {
            Action<SkinData> action111 = delegate3 as Action<SkinData>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_Purchased = action111;
            Action<SkinData> action112 = delegate3 as Action<SkinData>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_Purchased = null;
        }
    }
    // RVA: 0x569210 VA: 0x180569210
    public void OnDestroy()
    {
        Action<UnlockableBase> action11 = UnlocksFooter.A_Purchased;
        Action<UnlockableBase> action12 = new Action<UnlockableBase>(this.OnItemPurchased);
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
        Action<MyAchievement> action15 = ProgressionSaveFile.A_AchievementClaimed;
        Action<MyAchievement> action16 = new Action<MyAchievement>(this.OnAchievementClaimed);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<MyAchievement> action17 = delegate2 as Action<MyAchievement>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_AchievementClaimed = action17;
            Action<MyAchievement> action18 = delegate2 as Action<MyAchievement>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_AchievementClaimed = null;
        }
        Action<SkinData> action19 = SkinContainer.A_Purchased;
        Action<SkinData> action110 = new Action<SkinData>(this.OnSkinPurchased);
        Delegate delegate3 = Delegate.Remove(action19, action110);
        if (delegate3 != null)
        {
            Action<SkinData> action111 = delegate3 as Action<SkinData>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_Purchased = action111;
            Action<SkinData> action112 = delegate3 as Action<SkinData>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_Purchased = null;
        }
    }
    // RVA: 0x569540 VA: 0x180569540
    public void OnSkinPurchased(SkinData skinData)
    {
        IEnumerator enumerator1 = this.ShowNewItem(skinData);
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(enumerator1)); return;
    }
    // RVA: 0x569540 VA: 0x180569540
    public void OnItemPurchased(UnlockableBase unlockable)
    {
        IEnumerator enumerator1 = this.ShowNewItem(unlockable);
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(enumerator1)); return;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnAchievementClaimed(MyAchievement achievement)
    {
    }
    // RVA: 0x569690 VA: 0x180569690
    public void Update()
    {
        this.Animate(); return;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Test()
    {
    }
    // RVA: 0x568A60 VA: 0x180568A60
    public void Animate()
    {
        float t = this.animatorTime;
        float card = Easing.OutElastic(Mathf.Clamp01(t * 0.85f));
        float tilt = Easing.OutElastic(Mathf.Clamp01(t * 0.5f));
        this.itemDisplay.transform.localScale = card * Vector3.one;
        this.itemDisplay.transform.localRotation = Quaternion.Euler(0f, this.yRotation, (tilt - 1f) * 10f);
        this.yRotation = Mathf.Lerp(this.yRotation, 0f, Mathf.Clamp01(Time.deltaTime * 3f));
        float nt = Mathf.Clamp01((t - 0.1f) * 0.5f);
        this.itemNameText.transform.localScale = Easing.OutPower(nt, 20) * Vector3.one;
        this.itemNameText.transform.localRotation = Quaternion.Euler(0f, 0f, (Easing.OutElastic(nt) - 1f) * 10f);
        this.extraText.transform.localScale = Easing.OutPower(Mathf.Clamp01(t - 0.5f), 10) * Vector3.one;
        this.animatorTime += Time.deltaTime * this.animatorSpeed;
    }
    // RVA: 0x569600 VA: 0x180569600
    public IEnumerator ShowNewItem(UnlockableBase unlockable)
    {
        yield return new WaitForSeconds(0.1f);
        this.ShowPanel(unlockable.GetIcon(), unlockable.GetName());
        var args = new Dictionary<string, string> { { "item", unlockable.GetUnlockableTypeDisplayString() } };
        this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "ITEM_PURCHASED").GetLocalizedString(new object[] { args }));
    }
    // RVA: 0x569570 VA: 0x180569570
    public IEnumerator ShowNewItem(MyAchievement achievement)
    {
        yield return new WaitForSeconds(0.1f);
        this.ShowPanel(this.silverIcon, achievement.GetRewardString());
        this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "JUICE").GetLocalizedString());
    }
    // RVA: 0x5691D0 VA: 0x1805691D0
    public void Close()
    {
        object obj1;
        this.StopAllCoroutines();
        if (this.content == null)
        {
            obj1 = this.content;
        }
        else
        {
            this.content.SetActive(false);
            if (this.ps == null)
            {
                obj1 = this.ps;
            }
            else
            {
                this.ps.Stop(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5696A0 VA: 0x1805696A0
    public ItemPurchasedUI() : base()
    {
        this.fadeInTime = 0.6f;
        this.fadeOutTime = 0.2f;
        this.desiredAlpha = 0.99f;
        this.yRotation = 1000.0f;
        this.animatorSpeed = 0.8f;
        {} return;
    }

    // iterator state machine for ShowNewItem (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowNewItem_d__24 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ItemPurchasedUI __4__this; // 0x20
        public UnlockableBase unlockable; // 0x28
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _ShowNewItem_d__24(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x57A810 VA: 0x18057A810 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__2__current = new WaitForSeconds(0.1f);
                this.__1__state = 1;
                return true;
            }
            if (state != 1) return false;
            this.__1__state = -1;
            this.__4__this.ShowPanel(this.unlockable.GetIcon(), this.unlockable.GetName());
            var args = new Dictionary<string, string> { { "item", this.unlockable.GetUnlockableTypeDisplayString() } };
            this.__4__this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "ITEM_PURCHASED").GetLocalizedString(new object[] { args }));
            return false;
        }
        // RVA: 0x57AC00 VA: 0x18057AC00 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }

    // iterator state machine for ShowNewItem (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowNewItem_d__25 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ItemPurchasedUI __4__this; // 0x20
        public MyAchievement achievement; // 0x28
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _ShowNewItem_d__25(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x57AC40 VA: 0x18057AC40 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__2__current = new WaitForSeconds(0.1f);
                this.__1__state = 1;
                return true;
            }
            if (state != 1) return false;
            this.__1__state = -1;
            this.__4__this.ShowPanel(this.__4__this.silverIcon, this.achievement.GetRewardString());
            this.__4__this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "JUICE").GetLocalizedString());
            return false;
        }
        // RVA: 0x57AEE0 VA: 0x18057AEE0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
