// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4777

using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InteractableShrineMoai : BaseInteractable
{
    public GameObject minimapIcon; // 0x58
    public GameObject alertIcon; // 0x60
    public bool done; // 0x68
    public static string debugName; // static @0x0
    // RVA: 0x4CF1C0 VA: 0x1804CF1C0 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (UiManager.Instance != null)
        {
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 != null)
            {
                encounterWindows1.AddEncounter(EEncounter.Moai);
                GameObject gameObject1 = this.minimapIcon;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                UnityEngine.Object.Destroy(gameObject1);
                UnityEngine.Object.Destroy(this.alertIcon);
                UnityEngine.Object.Destroy(this);
                return true;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CF170 VA: 0x1804CF170 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHRINE_MOAI"); /* tail */
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CF120 VA: 0x1804CF120 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineMoai).TypeHandle);
        return InteractableShrineMoai.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableShrineMoai() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CF280 VA: 0x1804CF280
    static InteractableShrineMoai()
    {
        InteractableShrineMoai.debugName = "Moais";
    }
}
