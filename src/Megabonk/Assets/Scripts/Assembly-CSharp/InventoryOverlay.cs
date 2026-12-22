// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5019

using Assets.Scripts.UI.InGame.Levelup;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InventoryOverlay : MonoBehaviour
{
    public GameObject[] windows; // 0x20
    public UpgradeInventoryUI inventoryUi; // 0x28
    [global::System.NonSerialized] public bool active; // 0x30
    // RVA: 0x54E240 VA: 0x18054E240
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EncounterWindows).TypeHandle);
        Action action1 = EncounterWindows.A_WindowOpened;
        Action action2 = new Action(this.OnWindowOpened);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            EncounterWindows.A_WindowOpened = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            EncounterWindows.A_WindowOpened = null;
        }
        Action action4 = EncounterWindows.A_WindowClosed;
        Action action5 = new Action(this.OnWindowClosed);
        Delegate delegate2 = Delegate.Combine(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            EncounterWindows.A_WindowClosed = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            EncounterWindows.A_WindowClosed = null;
        }
    }
    // RVA: 0x54E470 VA: 0x18054E470
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EncounterWindows).TypeHandle);
        Action action1 = EncounterWindows.A_WindowOpened;
        Action action2 = new Action(this.OnWindowOpened);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            EncounterWindows.A_WindowOpened = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            EncounterWindows.A_WindowOpened = null;
        }
        Action action4 = EncounterWindows.A_WindowClosed;
        Action action5 = new Action(this.OnWindowClosed);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            EncounterWindows.A_WindowClosed = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            EncounterWindows.A_WindowClosed = null;
        }
    }
    // RVA: 0x54E710 VA: 0x18054E710
    public void OnWindowOpened()
    {
        if (this.windows != null)
        {
            goto L_18054e781;
        }
        GameObject[] gameObjectArray1 = this.windows;
        L_18054e77a:
        throw new NullReferenceException();
        L_18054e781:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.windows;
        while (!(num1 >= gameObjectArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray2[unchecked((long)(int)(num1))];
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(true);
            this.active = true;
            num1 += 1;
        }
        if (this.inventoryUi == null)
        {
            throw new NullReferenceException();
        }
        this.inventoryUi.Refresh(); return;
        L_18054e780:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x54E6A0 VA: 0x18054E6A0
    public void OnWindowClosed()
    {
        if (this.windows != null)
        {
            goto L_18054e702;
        }
        GameObject[] gameObjectArray1 = this.windows;
        L_18054e701:
        throw new NullReferenceException();
        L_18054e702:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.windows;
        while (!(num1 >= gameObjectArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray2[unchecked((long)(int)(num1))];
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            this.active = false;
            num1 += 1;
        }
        return;
        L_18054e6fb:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x54E790 VA: 0x18054E790
    public void Update()
    {
        UiManager uiManager1 = UiManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (uiManager1 != null)
        {
            if (!this.active)
            {
                return;
            }
            if (UiManager.Instance != null)
            {
                goto L_18054e882;
            }
            var obj6 = UiManager.Instance;
            L_18054e881:
            throw new NullReferenceException();
            L_18054e882:
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 == null)
            {
                throw new NullReferenceException();
            }
            if (encounterWindows1.HasEncounter())
            {
                return;
            }
            if (this.windows == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            GameObject[] gameObjectArray2 = this.windows;
            while (!(num1 >= gameObjectArray2.Length))
            {
                if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                long num2 = unchecked((long)(int)(num1));
                GameObject gameObject1 = gameObjectArray2[num2];
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(false);
                this.active = false;
                num1 += 1;
            }
        }
        return;
        L_18054e87b:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public InventoryOverlay() : base()
    {
        {} return;
    }
}
