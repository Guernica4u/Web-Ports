// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4929

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class PhotosensWarning : MonoBehaviour
{
    public GameObject window; // 0x20
    public CanvasGroup cg; // 0x28
    public MyButton btn; // 0x30
    // RVA: 0x51DA30 VA: 0x18051DA30
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        if (SaveManager.loaded)
        {
            this.OnSavesLoaded();
        }
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.OnSavesLoaded);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
    }
    // RVA: 0x51D680 VA: 0x18051D680
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.OnSavesLoaded);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SaveManager.A_SavesLoaded = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SaveManager.A_SavesLoaded = null;
        }
    }
    // RVA: 0x51D7C0 VA: 0x18051D7C0
    public void OnSavesLoaded()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 == null)
        {
            return;
        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            if ((SaveManager.__field_Instance).config == null)
            {
                return;
            }
            SaveManager saveManager3 = SaveManager.__field_Instance;
            if (saveManager3 != null)
            {
                if (saveManager3.config == null)
                {
                    var obj6 = saveManager3.config;
                }
                else
                {
                    ConfigSettingsExtra configSettingsExtra1 = saveManager3.config.otherSettings;
                    if (configSettingsExtra1 != null)
                    {
                        if (saveManager3.config.otherSettings.hasAcceptedPhotoSensitivity)
                        {
                            return;
                        }
                        PhotosensWarning._ShowWarning_d__6 obj8 = (global::PhotosensWarning._ShowWarning_d__6)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::PhotosensWarning._ShowWarning_d__6));
                        obj8.__1__state = 0;
                        obj8.__4__this = this;
                        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj8)));
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x51D9C0 VA: 0x18051D9C0
    public IEnumerator ShowWarning()
    {
        PhotosensWarning._ShowWarning_d__6 obj3 = (global::PhotosensWarning._ShowWarning_d__6)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::PhotosensWarning._ShowWarning_d__6));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x51D5C0 VA: 0x18051D5C0
    public void Confirm()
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
                ConfigSettingsExtra configSettingsExtra1 = saveManager1.config.otherSettings;
                if (configSettingsExtra1 == null)
                {
                    obj2 = saveManager1.config;
                }
                else
                {
                    configSettingsExtra1.hasAcceptedPhotoSensitivity = true;
                    if (this.window == null)
                    {
                        obj2 = saveManager1.config;
                        var obj4 = this.window;
                    }
                    else
                    {
                        this.window.SetActive(false); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PhotosensWarning() : base()
    {
        {} return;
    }

    // iterator state machine for ShowWarning (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowWarning_d__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public PhotosensWarning __4__this; // 0x20
        public float _t_5__2; // 0x28
        public float _fadeOverTime_5__3; // 0x2c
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
        public _ShowWarning_d__6(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x52CC10 VA: 0x18052CC10 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int num1 = this.__1__state;
            if (num1 == 0)
            {
                this.__1__state = -1;
                PhotosensWarning photosensWarning1 = this.__4__this;
                WaitForSeconds waitForSeconds1 = new WaitForSeconds(0.5f);
                this.__2__current = waitForSeconds1;
                this.__1__state = 1;
                return true;
            }
            if (num1 != 1)
            {
                goto L_18052ceba;
            }
            this.__1__state = -1;
            PhotosensWarning photosensWarning2 = this.__4__this;
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            ButtonManager.SetNull();
            if (AlwaysUi.Instance != null)
            {
                goto L_18052cebc;
            }
            object obj10 = AlwaysUi.Instance;
            L_18052ceb9:
            throw new NullReferenceException();
            L_18052cebc:
            SelectionArrow selectionArrow1 = AlwaysUi.Instance.selectionArrow;
            if (selectionArrow1 != null)
            {
                goto L_18052cebe;
            }
            throw new NullReferenceException();
            L_18052cebe:
            selectionArrow1.Hide();
            if (photosensWarning2 != null)
            {
                goto L_18052cec0;
            }
            throw new NullReferenceException();
            L_18052cec0:
            if (photosensWarning2.window != null)
            {
                goto L_18052cec2;
            }
            obj10 = photosensWarning2.window;
            throw new NullReferenceException();
            L_18052cec2:
            photosensWarning2.window.SetActive(true);
            if (photosensWarning2.cg != null)
            {
                goto L_18052cec4;
            }
            obj10 = photosensWarning2.cg;
            throw new NullReferenceException();
            L_18052cec4:
            photosensWarning2.cg.alpha = 0f;
            this._t_5__2 = 0.0f;
            this._fadeOverTime_5__3 = 0.55f;
            PhotosensWarning photosensWarning3 = photosensWarning2;
            L_18052cd83:
            if (((this._fadeOverTime_5__3) > (this._t_5__2)) == false)
            {
                WaitForSeconds waitForSeconds2 = new WaitForSeconds(0.8f);
                this.__2__current = waitForSeconds2;
                this.__1__state = 3;
            }
            else
            {
                float real1 = this._t_5__2;
                float real2 = Time.unscaledDeltaTime;
                this._t_5__2 = real2 + real1;
                float real3 = (real2 + real1) / this._fadeOverTime_5__3;
                float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
                float real5 = Easing.InOutQuad(real4);
                if (photosensWarning3 == null)
                {
                    throw new NullReferenceException();
                }
                float real6 = (0f > real5) == true ? 0f : ((real5) > (1.0f)) == false ? real5 : 1.0f;
                if (photosensWarning3.cg == null)
                {
                    throw new NullReferenceException();
                }
                photosensWarning3.cg.alpha = real6;
                this.__2__current = null;
                this.__1__state = 2;
            }
            int num2 = 1;
            return unchecked((byte)(num2)) != 0;
            goto L_18052cebb;
            L_18052ceba:
            if (num1 == 2)
            {
                this.__1__state = -1;
                photosensWarning3 = this.__4__this;
                goto L_18052cd83;
            }
            if (num1 != 3)
            {
                var obj14 = this.__4__this;
            }
            else
            {
                PhotosensWarning photosensWarning4;
                this.__1__state = -1;
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                MyButton myButton1 = (this.__4__this).btn;
                if (myButton1 == null)
                {
                    throw new NullReferenceException();
                }
                PhotosensWarning photosensWarning5 = this.__4__this;
                GameObject gameObject1 = myButton1.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(true);
                MyButton myButton2 = photosensWarning5.btn;
                RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                ButtonManager.ForceHoverButton(myButton2);
            }
            num2 = 0;
            return unchecked((byte)(num2)) != 0;
            L_18052cebb: ;
        }
        // RVA: 0x52CEC0 VA: 0x18052CEC0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
