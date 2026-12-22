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
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4990

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Animation;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class QuestsCompletedUi : MonoBehaviour
{
    public GameObject prefab; // 0x20
    public Transform contentParent; // 0x28
    public ScrollRect scrollRect; // 0x30
    public AudioSource source; // 0x38
    [global::System.NonSerialized] public float delay; // 0x40
    // RVA: 0x53F440 VA: 0x18053F440
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
        List<MyAchievement> list11 = RunStats.achievements;
        QuestsCompletedUi._AnimateQuests_d__6 obj6 = (global::QuestsCompletedUi._AnimateQuests_d__6)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::QuestsCompletedUi._AnimateQuests_d__6));
        obj6.__1__state = 0;
        obj6.__4__this = this;
        obj6.achievements = list11;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj6)); return;
    }
    // RVA: 0x53F3B0 VA: 0x18053F3B0
    public IEnumerator AnimateQuests(List<MyAchievement> achievements)
    {
        yield return new WaitForSeconds(0.4f);
        int index = 0;
        foreach (MyAchievement a in achievements)
        {
            this.TestAddItem(a);
            this.source.pitch = (float)index / achievements.Count * 0.5f + 1f;
            this.source.Play();
            yield return new WaitForSeconds(this.delay);
            index++;
        }
    }
    // RVA: 0x53F520 VA: 0x18053F520
    public void TestAddItem(MyAchievement ach)
    {
        Transform transform1 = this.contentParent;
        GameObject gameObject1 = this.prefab;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
        if (gameObject2 != null)
        {
            GameObject gameObject3 = gameObject2.gameObject;
            if (gameObject3 != null)
            {
                gameObject3.SetActive(true);
                QuestsCompletedEntry questsCompletedEntry1 = gameObject2.GetComponent<QuestsCompletedEntry>();
                if (questsCompletedEntry1 != null)
                {
                    if (ach != null)
                    {
                        RawImage rawImage1 = questsCompletedEntry1.icon;
                        Texture texture1 = ach.GetIcon();
                        if (rawImage1 != null)
                        {
                            rawImage1.texture = texture1;
                            TextMeshProUGUI textMeshProUgui1 = questsCompletedEntry1.t_name;
                            string text1 = ach.GetDisplayName();
                            if (textMeshProUgui1 != null)
                            {
                                textMeshProUgui1.text = text1;
                                TextMeshProUGUI textMeshProUgui2 = questsCompletedEntry1.t_description;
                                string text2 = ach.GetUnlockRequirement();
                                if (textMeshProUgui2 != null)
                                {
                                    textMeshProUgui2.text = text2;
                                    TextMeshProUGUI textMeshProUgui3 = questsCompletedEntry1.t_unlock;
                                    string text3 = ach.GetUnlockedString();
                                    if (textMeshProUgui3 != null)
                                    {
                                        textMeshProUgui3.text = text3;
                                        Transform transform2 = questsCompletedEntry1.transform;
                                        if (transform2 != null)
                                        {
                                            object obj20;
                                            Vector3 vector31 = Vector3.zero;
                                            float real1 = vector31.z;
                                            float real2 = Vector3.zero.x;
                                            float real3 = Vector3.zero.y;
                                            Vector3 vector32 = Vector3.zero;
                                            transform2.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                                            if (questsCompletedEntry1.uiAnimation == null)
                                            {
                                                obj20 = questsCompletedEntry1.uiAnimation;
                                            }
                                            else
                                            {
                                                questsCompletedEntry1.uiAnimation.Scale(1.0f, 0.2f, EEasing.InOutCirc);
                                                if (questsCompletedEntry1.myButton == null)
                                                {
                                                    obj20 = questsCompletedEntry1.myButton;
                                                }
                                                else
                                                {
                                                    GameObject gameObject4 = questsCompletedEntry1.myButton.gameObject;
                                                    if (gameObject4 != null)
                                                    {
                                                        gameObject4.SetActive(true);
                                                        Canvas.ForceUpdateCanvases();
                                                        if (this.scrollRect == null)
                                                        {
                                                            obj20 = this.scrollRect;
                                                        }
                                                        else
                                                        {
                                                            this.scrollRect.verticalNormalizedPosition = 0f;
                                                            Canvas.ForceUpdateCanvases(); return;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x53F790 VA: 0x18053F790
    public QuestsCompletedUi() : base()
    {
        this.delay = 0.35f;
        {} return;
    }

    // iterator state machine for AnimateQuests (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _AnimateQuests_d__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public List<MyAchievement> achievements; // 0x20
        public QuestsCompletedUi __4__this; // 0x28
        public int _index_5__2; // 0x30
        public List<MyAchievement>.Enumerator __7__wrap2; // 0x38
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
        public _AnimateQuests_d__6(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x5453F0 VA: 0x1805453F0 Slot: 5
        void IDisposable.Dispose() { }
        // RVA: 0x5450A0 VA: 0x1805450A0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.AnimateQuests(this.achievements);
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
        // RVA: 0x545480 VA: 0x180545480
        public void __m__Finally1()
        {
            this.__1__state = -1;
            (this.__7__wrap2).Dispose(); return;
        }
        // RVA: 0x5453B0 VA: 0x1805453B0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
