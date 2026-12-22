using System.Linq;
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
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4924

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class AchievementPopup : MonoBehaviour
{
    public RectTransform content; // 0x20
    public RawImage icon; // 0x28
    public TextMeshProUGUI t_title; // 0x30
    public TextMeshProUGUI t_description; // 0x38
    public RandomSfx sfx; // 0x40
    [global::System.NonSerialized] public Queue<MyAchievement> queue; // 0x48
    [global::System.NonSerialized] public bool isAnimating; // 0x50
    [global::System.NonSerialized] public float contentHeight; // 0x54
    [global::System.NonSerialized] public float moveTime; // 0x58
    [global::System.NonSerialized] public float stayTime; // 0x5c
    // RVA: 0x514390 VA: 0x180514390
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        Action<MyAchievement> action11 = MyAchievements.A_Unlocked;
        Action<MyAchievement> action12 = new Action<MyAchievement>(this.OnAchievementUnlocked);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<MyAchievement> action13 = delegate1 as Action<MyAchievement>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyAchievements.A_Unlocked = action13;
            Action<MyAchievement> action14 = delegate1 as Action<MyAchievement>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyAchievements.A_Unlocked = null;
        }
    }
    // RVA: 0x5145A0 VA: 0x1805145A0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        Action<MyAchievement> action11 = MyAchievements.A_Unlocked;
        Action<MyAchievement> action12 = new Action<MyAchievement>(this.OnAchievementUnlocked);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyAchievement> action13 = delegate1 as Action<MyAchievement>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyAchievements.A_Unlocked = action13;
            Action<MyAchievement> action14 = delegate1 as Action<MyAchievement>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyAchievements.A_Unlocked = null;
        }
    }
    // RVA: 0x514760 VA: 0x180514760
    public void Start()
    {
        if (this.content == null)
        {
            throw new NullReferenceException();
        }
        Vector2 vector21 = this.content.sizeDelta;
        Vector2 vector22 = vector21;
        this.contentHeight = vector22.y;
    }
    // RVA: 0x5144E0 VA: 0x1805144E0
    public void OnAchievementUnlocked(MyAchievement achievement)
    {
        if (this.queue == null)
        {
            throw new NullReferenceException();
        }
        this.queue.Enqueue(achievement);
        if (!(this.isAnimating))
        {
            AchievementPopup._ShowAchievements_d__14 obj3 = (global::AchievementPopup._ShowAchievements_d__14)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::AchievementPopup._ShowAchievements_d__14));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)));
        }
    }
    // RVA: 0x5146F0 VA: 0x1805146F0
    public IEnumerator ShowAchievements()
    {
        this.content.gameObject.SetActive(true);
        this.isAnimating = true;
        while (this.queue.Count > 0)
        {
            MyAchievement a = this.queue.Dequeue();
            this.icon.texture = a.GetIcon();
            this.t_title.text = a.GetDisplayName();
            this.t_description.text = a.GetUnlockRequirement();
            this.sfx.Play(0f, 1f);
            for (float t = 0f; t < this.moveTime;)
            {
                t += Time.deltaTime;
                this.content.anchoredPosition = Vector2.up * (this.contentHeight * Mathf.Clamp01(1f - Easing.InOutQuad(t / this.moveTime)));
                yield return null;
            }
            yield return new WaitForSeconds(this.stayTime);
            for (float t = 0f; t < this.moveTime;)
            {
                t += Time.deltaTime;
                this.content.anchoredPosition = Vector2.up * (this.contentHeight * (1f - Mathf.Clamp01(1f - Easing.InOutQuad(t / this.moveTime))));
                yield return null;
            }
        }
        this.content.gameObject.SetActive(false);
        this.isAnimating = false;
    }
    // RVA: 0x5147A0 VA: 0x1805147A0
    public AchievementPopup() : base()
    {
        Queue<MyAchievement> queue11 = new Queue<MyAchievement>();
        this.queue = queue11;
        this.moveTime = 0.75f;
        this.stayTime = 4.0f;
        {} return;
    }

    // iterator state machine for ShowAchievements (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowAchievements_d__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public AchievementPopup __4__this; // 0x20
        public float _t_5__2; // 0x28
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
        public _ShowAchievements_d__14(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x52C460 VA: 0x18052C460 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.ShowAchievements();
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
        // RVA: 0x52C8D0 VA: 0x18052C8D0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
