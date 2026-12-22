// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5097

using Assets.Scripts.Saves___Serialization.Progression;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MenuAlerts : MonoBehaviour
{
    public GameObject alertUnlocks; // 0x20
    public GameObject alertQuests; // 0x28
    public GameObject alertShop; // 0x30
    // RVA: 0x573460 VA: 0x180573460
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.Refresh);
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
    // RVA: 0x5735A0 VA: 0x1805735A0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        Action action1 = SaveManager.A_SavesLoaded;
        Action action2 = new Action(this.Refresh);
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
    // RVA: 0x5736E0 VA: 0x1805736E0
    public void OnEnable()
    {
        this.Refresh(); return;
    }
    // RVA: 0x5736F0 VA: 0x1805736F0
    public void Refresh()
    {
        object obj5;
        GameObject gameObject2;
        int num2;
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
            goto L_180573b2f;
        }
        L_180573b2e:
        throw new NullReferenceException();
        L_180573b2f:
        if (saveManager2.progression == null)
        {
            throw new NullReferenceException();
        }
        HashSet<string> hashSet11 = saveManager2.progression.newUnlockables;
        if (hashSet11 == null)
        {
            throw new NullReferenceException();
        }
        if (!(saveManager2.progression.newUnlockables.Count > 0))
        {
            goto L_180573b31;
        }
        L_1805738c3:
        if (this.alertUnlocks != null)
        {
            goto L_180573b33;
        }
        var obj7 = this.alertUnlocks;
        throw new NullReferenceException();
        L_180573b33:
        GameObject gameObject1 = this.alertUnlocks;
        int num1 = 1;
        L_1805738d2:
        gameObject1.SetActive(((num1) != 0));
        SaveManager saveManager3 = SaveManager.__field_Instance;
        if (saveManager3 == null)
        {
            throw new NullReferenceException();
        }
        if (saveManager3.progression == null)
        {
            throw new NullReferenceException();
        }
        if (!(saveManager3.progression.HasUnclaimedQuests()))
        {
            goto L_180573b35;
        }
        L_1805739e9:
        if (this.alertQuests == null)
        {
            throw new NullReferenceException();
        }
        gameObject2 = this.alertQuests;
        num2 = 1;
        goto L_180573b36;
        L_180573b35:
        SaveManager saveManager4 = SaveManager.__field_Instance;
        if (saveManager4 == null)
        {
            throw new NullReferenceException();
        }
        if (saveManager4.progression == null)
        {
            throw new NullReferenceException();
        }
        MenuMeta menuMeta1 = saveManager4.progression.menuMeta;
        if (menuMeta1 == null)
        {
            throw new NullReferenceException();
        }
        if (!saveManager4.progression.menuMeta.hasVisitedQuests)
        {
            goto L_1805739e9;
        }
        if (this.alertQuests == null)
        {
            throw new NullReferenceException();
        }
        gameObject2 = this.alertQuests;
        num2 = 0;
        L_180573b36:
        gameObject2.SetActive(((num2) != 0));
        SaveManager saveManager5 = SaveManager.__field_Instance;
        if (saveManager5 == null)
        {
            throw new NullReferenceException();
        }
        if (saveManager5.progression == null)
        {
            throw new NullReferenceException();
        }
        HashSet<string> hashSet12 = saveManager5.progression.newShopItems;
        if (hashSet12 == null)
        {
            throw new NullReferenceException();
        }
        if (!(saveManager5.progression.newShopItems.Count > 0))
        {
            SaveManager saveManager6 = SaveManager.__field_Instance;
            if (saveManager6 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager6.progression == null)
            {
                throw new NullReferenceException();
            }
            MenuMeta menuMeta2 = saveManager6.progression.menuMeta;
            if (menuMeta2 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager6.progression.menuMeta.hasVisitedShop)
            {
                if (this.alertShop == null)
                {
                    throw new NullReferenceException();
                }
                this.alertShop.SetActive(false);
                return;
            }
        }
        if (this.alertShop == null)
        {
            throw new NullReferenceException();
        }
        this.alertShop.SetActive(true); return;
        goto L_180573b32;
        L_180573b31:
        SaveManager saveManager7 = SaveManager.__field_Instance;
        if (saveManager7 == null)
        {
            throw new NullReferenceException();
        }
        if (saveManager7.progression == null)
        {
            throw new NullReferenceException();
        }
        MenuMeta menuMeta3 = saveManager7.progression.menuMeta;
        if (menuMeta3 == null)
        {
            throw new NullReferenceException();
        }
        if (!saveManager7.progression.menuMeta.hasVisitedUnlocks)
        {
            goto L_1805738c3;
        }
        if (this.alertUnlocks == null)
        {
            throw new NullReferenceException();
        }
        gameObject1 = this.alertUnlocks;
        num1 = 0;
        goto L_1805738d2;
        L_180573b32: ;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MenuAlerts() : base()
    {
        {} return;
    }
}
