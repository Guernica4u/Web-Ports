// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4768

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InteractablePortal : BaseInteractable
{
    [global::System.NonSerialized] public bool done; // 0x58
    [global::System.NonSerialized] public bool restarted; // 0x59
    // RVA: 0x4CCBB0 VA: 0x1804CCBB0
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        Action action1 = MapController.A_NewRunStarted;
        Action action2 = new Action(this.OnNewRunStarted);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapController.A_NewRunStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapController.A_NewRunStarted = null;
        }
    }
    // RVA: 0x4CCE80 VA: 0x1804CCE80
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        Action action1 = MapController.A_NewRunStarted;
        Action action2 = new Action(this.OnNewRunStarted);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapController.A_NewRunStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapController.A_NewRunStarted = null;
        }
    }
    // RVA: 0x4CCFC0 VA: 0x1804CCFC0
    public void OnNewRunStarted()
    {
        this.restarted = true;
    }
    // RVA: 0x4CCDB0 VA: 0x1804CCDB0 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        InteractablePortal._DoLoadNextStage_d__6 obj3 = (global::InteractablePortal._DoLoadNextStage_d__6)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractablePortal._DoLoadNextStage_d__6));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)));
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.tag = "Untagged";
        return true;
    }
    // RVA: 0x4CCCF0 VA: 0x1804CCCF0
    public IEnumerator DoLoadNextStage()
    {
        InteractablePortal._DoLoadNextStage_d__6 obj3 = (global::InteractablePortal._DoLoadNextStage_d__6)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractablePortal._DoLoadNextStage_d__6));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x4CCD60 VA: 0x1804CCD60 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "ENTER_PORTAL"); /* tail */
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractablePortal() : base()
    {
        this.showOutline = true;
        {} return;
    }

    // iterator state machine for DoLoadNextStage (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoLoadNextStage_d__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public InteractablePortal __4__this; // 0x20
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
        public _DoLoadNextStage_d__6(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4D9480 VA: 0x1804D9480 Slot: 6
        bool IEnumerator.MoveNext()
        {
            object obj1;
            int num1 = this.__1__state;
            if (num1 != 0)
            {
                if (num1 != 1)
                {
                    return false;
                }
                this.__1__state = -1;
                if (this.__4__this == null)
                {
                    obj1 = this.__4__this;
                }
                else
                {
                    if ((this.__4__this).restarted)
                    {
                        var obj2 = this.__4__this;
                        return false;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        if (myPlayer1.IsDead())
                        {
                            return false;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                        MapController.LoadNextStage();
                        return false;
                    }
                }
            }
            else
            {
                this.__1__state = -1;
                if (GameManager.Instance == null)
                {
                    obj1 = GameManager.Instance;
                }
                else
                {
                    GameManager.Instance.cutscene = true;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        myPlayer2.TeleportPlayerNextStage();
                        WaitForSeconds waitForSeconds1 = new WaitForSeconds(2.0f);
                        this.__2__current = waitForSeconds1;
                        this.__1__state = 1;
                        return true;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4D9600 VA: 0x1804D9600 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
