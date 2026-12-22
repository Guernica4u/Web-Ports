// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4774

using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InteractableShrineCursed : BaseInteractable
{
    public GameObject minimapIcon; // 0x58
    public GameObject alertIcon; // 0x60
    public bool done; // 0x68
    public GameObject impactFx; // 0x70
    public GameObject constantFx; // 0x78
    public static string debugName; // static @0x0
    // RVA: 0x4CEAF0 VA: 0x1804CEAF0 Slot: 4
    public override bool Interact()
    {
        object obj1;
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.impactFx == null)
        {
            obj1 = this.impactFx;
        }
        else
        {
            this.impactFx.SetActive(true);
            if (this.constantFx == null)
            {
                obj1 = this.constantFx;
            }
            else
            {
                this.constantFx.SetActive(true);
                if (GameManager.Instance == null)
                {
                    GameManager gameManager1 = GameManager.Instance;
                }
                else
                {
                    GameManager.Instance.bossCurses += 1;
                    GameObject gameObject1 = this.minimapIcon;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    UnityEngine.Object.Destroy(gameObject1);
                    UnityEngine.Object.Destroy(this.alertIcon);
                    UnityEngine.Object.Destroy(this);
                    return true;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CEAA0 VA: 0x1804CEAA0 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHRINE_CURSED"); /* tail */
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CEA50 VA: 0x1804CEA50 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineCursed).TypeHandle);
        return InteractableShrineCursed.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableShrineCursed() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CEBD0 VA: 0x1804CEBD0
    static InteractableShrineCursed()
    {
        InteractableShrineCursed.debugName = "Boss Curses";
    }
}
