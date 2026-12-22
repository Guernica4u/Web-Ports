// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4775

using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Rewards;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableShrineGreed : BaseInteractable
{
    public LocalizedString localizationName; // 0x58
    public GameObject minimapIcon; // 0x60
    public GameObject alertIcon; // 0x68
    [global::System.NonSerialized] public bool done; // 0x70
    public GameObject fx; // 0x78
    public GameObject fxLoop; // 0x80
    public EffectStat statEffect; // 0x88
    public static string debugName; // static @0x0
    // RVA: 0x4CEC90 VA: 0x1804CEC90 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.fx != null)
        {
            goto L_1804cee9d;
        }
        var obj5 = this.fx;
        L_1804cee9c:
        throw new NullReferenceException();
        L_1804cee9d:
        this.fx.SetActive(true);
        if (this.fxLoop == null)
        {
            throw new NullReferenceException();
        }
        this.fxLoop.SetActive(true);
        if (this.statEffect == null)
        {
            throw new NullReferenceException();
        }
        this.statEffect.ApplyEffect();
        if (this.statEffect == null)
        {
            throw new NullReferenceException();
        }
        string text1 = this.statEffect.GetEffectName();
        if (this.statEffect == null)
        {
            throw new NullReferenceException();
        }
        string text2 = this.statEffect.GetEffectNumber();
        if (!(string.IsNullOrEmpty(text2)))
        {
            if (!(string.IsNullOrEmpty(text1)))
            {
                object obj8;
                if (UiManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
                if (scoreUi1 == null)
                {
                    throw new NullReferenceException();
                }
                float real9 = 1.0f;
                scoreUi1.AddScore(text1, text2, true, true, real9);
            }
        }
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        int num3 = MoneyUtility.GetChestPrice();
        float real1 = (float)(num3) * 0.1f;
        float real2 = (float)(num3) * 0.1f;
        int num4 = (((real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue) > 25) ? (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue) : 25);
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real3 = vector31.z;
        float real4 = vector31.x;
        float real5 = vector31.y;
        float real6 = vector31.z;
        float real7 = vector31.x;
        float real8 = vector31.y;
        MoneyUtility.SpawnMoney(num4, new Vector3 { x = real4, y = real5, z = real6 });
        GameObject gameObject1 = this.minimapIcon;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(gameObject1);
        UnityEngine.Object.Destroy(this.alertIcon);
        this.OnDestroy();
        return true;
    }
    // RVA: 0x4C8D10 VA: 0x1804C8D10 Slot: 7
    public override bool CanInteract()
    {
        return !this.done;
    }
    // RVA: 0x4C5070 VA: 0x1804C5070 Slot: 5
    public override string GetInteractString()
    {
        if (this.localizationName == null)
        {
            throw new NullReferenceException();
        }
        return this.localizationName.GetLocalizedString(); /* tail */
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CEC40 VA: 0x1804CEC40 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineGreed).TypeHandle);
        return InteractableShrineGreed.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableShrineGreed() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CEEB0 VA: 0x1804CEEB0
    static InteractableShrineGreed()
    {
        InteractableShrineGreed.debugName = "Greed Shrines";
    }
}
