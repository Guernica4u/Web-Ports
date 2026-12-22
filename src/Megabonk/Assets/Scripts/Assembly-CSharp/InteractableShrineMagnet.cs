// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4776

using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InteractableShrineMagnet : BaseInteractable
{
    public GameObject minimapIcon; // 0x58
    public GameObject shrineIcon; // 0x60
    [global::System.NonSerialized] public bool done; // 0x68
    public GameObject interactFx; // 0x70
    public static string debugName; // static @0x0
    // RVA: 0x4CEFC0 VA: 0x1804CEFC0 Slot: 4
    public override bool Interact()
    {
        object obj1;
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.interactFx == null)
        {
            obj1 = this.interactFx;
        }
        else
        {
            this.interactFx.SetActive(true);
            RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
            if (PickupManager.Instance == null)
            {
                obj1 = PickupManager.Instance;
            }
            else
            {
                PickupManager.Instance.PickupAllXp();
                GameObject gameObject1 = this.minimapIcon;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                UnityEngine.Object.Destroy(gameObject1);
                UnityEngine.Object.Destroy(this.shrineIcon);
                UnityEngine.Object.Destroy(this);
                return true;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CEF70 VA: 0x1804CEF70 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHRINE_MAGNET"); /* tail */
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CEF20 VA: 0x1804CEF20 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineMagnet).TypeHandle);
        return InteractableShrineMagnet.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableShrineMagnet() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CF0B0 VA: 0x1804CF0B0
    static InteractableShrineMagnet()
    {
        InteractableShrineMagnet.debugName = "Magnet Shrines";
    }
}
