using System.Linq;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4957

using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InputTipUi : MonoBehaviour
{
    public MyGlyphDisplay glyphContainer; // 0x20
    public TextMeshProUGUI t_tip; // 0x28
    public CanvasGroup group; // 0x30
    public AudioSource audio; // 0x38
    [global::System.NonSerialized] public Vector3 defaultPosition; // 0x40
    [global::System.NonSerialized] public string currentAction; // 0x50
    [global::System.NonSerialized] public float timeout; // 0x58
    [global::System.NonSerialized] public float fadeTime; // 0x5c
    [global::System.NonSerialized] public float delay; // 0x60
    [global::System.NonSerialized] public bool isShowingTip; // 0x64
    [global::System.NonSerialized] public bool skipping; // 0x65
    [global::System.NonSerialized] public Queue<InputTip> tipQueue; // 0x68
    // RVA: 0x537340 VA: 0x180537340
    public void Awake()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localPosition;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.defaultPosition.x = real2;
        this.defaultPosition.y = real4;
        float real5 = vector31.z;
        this.defaultPosition.z = real5;
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action action1 = GameManager.A_RunStarted;
        Action action2 = new Action(this.OnRunStarted);
        Delegate delegate2 = Delegate.Combine(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_RunStarted = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_RunStarted = null;
        }
    }
    // RVA: 0x5375A0 VA: 0x1805375A0
    public void OnDestroy()
    {
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action action1 = GameManager.A_RunStarted;
        Action action2 = new Action(this.OnRunStarted);
        Delegate delegate2 = Delegate.Remove(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_RunStarted = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_RunStarted = null;
        }
    }
    // RVA: 0x537B60 VA: 0x180537B60
    public void SetTip(string tip, string action, float extraDelay = 0.0f)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.config == null)
            {
                var obj10 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 != null)
                {
                    if (saveManager1.config.cfGameSettings.show_tips == 0)
                    {
                        return;
                    }
                    Queue<InputTip> queue11 = this.tipQueue;
                    InputTip inputTip1 = new InputTip(tip, action, extraDelay);
                    if (queue11 != null)
                    {
                        queue11.Enqueue(inputTip1);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x537DD0 VA: 0x180537DD0
    public void Update()
    {
        if (MyTime.paused) return;
        if (!this.isShowingTip && this.tipQueue.Count > 0)
        {
            this.StartCoroutine(this.ShowTip(this.tipQueue.Dequeue()));
        }
        if (!this.skipping && this.isShowingTip)
        {
            if (MyInputManager.GetButtonDown(this.currentAction)) this.SkipTip();
            if (Mathf.Abs(MyInputManager.GetAxis(this.currentAction)) > 0.1f) this.SkipTip();
        }
        this.transform.localScale = Vector3.Lerp(this.transform.localScale, Vector3.one, Mathf.Clamp01(Time.deltaTime * 3f));
    }
    // RVA: 0x537D30 VA: 0x180537D30
    public void SkipTip()
    {
        this.skipping = true;
        Transform transform1 = this.transform;
        Vector3 vector31 = Vector3.one * 1.25f;
        float real1 = Vector3.one.y * 1.25f;
        float real2 = Vector3.one.z * 1.25f;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real5 = (Vector3.one * 1.25f).x;
        Vector3 vector32 = Vector3.one * 1.25f;
        transform1.localScale = new Vector3 { x = real5, y = real1, z = real2 };
    }
    // RVA: 0x537CA0 VA: 0x180537CA0
    public IEnumerator ShowTip(InputTip inputTip)
    {
        InputTipUi._ShowTip_d__17 obj5 = (global::InputTipUi._ShowTip_d__17)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InputTipUi._ShowTip_d__17));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        obj5.inputTip = inputTip;
        return obj5;
    }
    // RVA: 0x537A40 VA: 0x180537A40
    public void OnWeaponAdded(WeaponBase weaponBase)
    {
        if (weaponBase != null)
        {
            if (weaponBase.weaponData == null)
            {
                var obj3 = weaponBase.weaponData;
            }
            else
            {
                WeaponData weaponData1;
                if (!weaponBase.weaponData.hasCrosshair)
                {
                    weaponData1 = weaponBase.weaponData;
                    return;
                }
                if (weaponBase.level != 1)
                {
                    weaponData1 = weaponBase.weaponData;
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    if (saveManager1.config == null)
                    {
                        var obj6 = saveManager1.config;
                    }
                    else
                    {
                        string text1 = ConfigSettingsUtility.SettingNameToReadable("aim", saveManager1.config.cfControlSettings);
                        this.SetTip(text1, "Aim", 1.0f);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5377C0 VA: 0x1805377C0
    public void OnRunStarted()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.stats == null)
            {
                var obj4 = saveManager1.stats;
            }
            else
            {
                Type type1 = typeof(EMyStat);
                Dictionary<string, MyStat> dictionary21 = saveManager1.stats.stats;
                string text1 = (EMyStat.runs).ToString();
                if (dictionary21 != null)
                {
                    MyStat myStat1 = dictionary21[text1];
                    if (myStat1 != null)
                    {
                        if (((3.0f) > (myStat1.value)) == false)
                        {
                            return;
                        }
                        SaveManager saveManager2 = SaveManager.__field_Instance;
                        if (saveManager2 != null)
                        {
                            ConfigSaveFile configSaveFile1;
                            if (saveManager2.config == null)
                            {
                                configSaveFile1 = saveManager2.config;
                            }
                            else
                            {
                                string text2 = ConfigSettingsUtility.SettingNameToReadable("jump", saveManager2.config.cfControlSettings);
                                this.SetTip(text2, "Jump", 10.0f);
                                SaveManager saveManager3 = SaveManager.__field_Instance;
                                if (saveManager3 != null)
                                {
                                    if (saveManager3.config == null)
                                    {
                                        configSaveFile1 = saveManager3.config;
                                    }
                                    else
                                    {
                                        string text3 = ConfigSettingsUtility.SettingNameToReadable("slide", saveManager3.config.cfControlSettings);
                                        this.SetTip(text3, "Slide", 15.0f);
                                        return;
                                    }
                                }
                            }
                        }
                        throw new NullReferenceException();
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5380E0 VA: 0x1805380E0
    public InputTipUi() : base()
    {
        this.timeout = 5.0f;
        this.fadeTime = 0.6f;
        this.delay = 0.5f;
        Queue<InputTip> queue11 = new Queue<InputTip>();
        this.tipQueue = queue11;
        {} return;
    }

    // iterator state machine for ShowTip (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowTip_d__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public InputTipUi __4__this; // 0x20
        public InputTip inputTip; // 0x28
        public float _t_5__2; // 0x30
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
        public _ShowTip_d__17(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x5458C0 VA: 0x1805458C0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            InputTipUi self = this.__4__this;
            switch (state)
            {
                case 0:
                    this.__1__state = -1;
                    if (SaveManager.Instance.config.cfGameSettings.show_tips == 0) return false;
                    self.group.alpha = 0f;
                    self.isShowingTip = true;
                    self.skipping = false;
                    this._t_5__2 = 0f;
                    break;
                case 1:
                    this.__1__state = -1;
                    break;
                case 2:
                    this.__1__state = -1;
                    goto fadeInLoop;
                case 3:
                    this.__1__state = -1;
                    goto holdLoop;
                case 4:
                    this.__1__state = -1;
                    this._t_5__2 = 0f;
                    goto fadeOutLoop;
                case 5:
                    this.__1__state = -1;
                    goto fadeOutLoop;
                default:
                    return false;
            }

            // delay before showing
            while (this._t_5__2 < this.inputTip.extraDelay + self.delay)
            {
                this._t_5__2 += MyTime.deltaTime;
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }

            self.glyphContainer.SetAction(this.inputTip.action);
            self.t_tip.text = this.inputTip.tip;
            self.t_tip.color = Color.white;
            UiUtility.RebuildUi(self.transform);
            self.transform.localScale = Vector3.one * 0.4f;
            self.audio.Play();
            this._t_5__2 = 0f;

            fadeInLoop:
            while (this._t_5__2 < self.fadeTime)
            {
                this._t_5__2 += MyTime.deltaTime;
                float k = Mathf.Clamp01(this._t_5__2 / self.fadeTime);
                self.group.alpha = k;
                float ease = Mathf.Clamp01(Easing.OutCirc(this._t_5__2 / self.fadeTime));
                self.transform.localPosition = new Vector3(
                    self.defaultPosition.x,
                    self.defaultPosition.y + (ease * 100f - 100f),
                    self.defaultPosition.z);
                this.__2__current = null;
                this.__1__state = 2;
                return true;
            }
            self.group.alpha = 1f;
            self.currentAction = this.inputTip.action;
            this._t_5__2 = 0f;

            holdLoop:
            while (this._t_5__2 < self.timeout)
            {
                this._t_5__2 += MyTime.deltaTime;
                if (self.skipping)
                {
                    self.t_tip.color = Color.green;
                }
                this.__2__current = null;
                this.__1__state = 3;
                return true;
            }
            this._t_5__2 = 0f;

            fadeOutLoop:
            while (this._t_5__2 < self.fadeTime)
            {
                this._t_5__2 += MyTime.deltaTime;
                self.group.alpha = 1f - Mathf.Clamp01(this._t_5__2 / self.fadeTime);
                this.__2__current = null;
                this.__1__state = 5;
                return true;
            }
            self.currentAction = "";
            self.isShowingTip = false;
            return false;
        }
        // RVA: 0x545F50 VA: 0x180545F50 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
