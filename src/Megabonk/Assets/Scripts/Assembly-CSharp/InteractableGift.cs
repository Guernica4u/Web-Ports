// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4788

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableGift : BaseInteractable
{
    public LocalizedString localizationOpenGift; // 0x58
    public GameObject hatFloating; // 0x60
    public GameObject fx; // 0x68
    [global::System.NonSerialized] public bool done; // 0x70
    // RVA: 0x4CB730 VA: 0x1804CB730 Slot: 4
    public override bool Interact()
    {
        GameObject gameObject1;
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.fx == null)
        {
            gameObject1 = this.fx;
        }
        else
        {
            Transform transform1 = this.fx.transform;
            if (transform1 != null)
            {
                global::WebPort.Raw.SetParent(transform1, null);
                if (this.hatFloating == null)
                {
                    gameObject1 = this.hatFloating;
                }
                else
                {
                    Transform transform2 = this.hatFloating.transform;
                    if (transform2 != null)
                    {
                        global::WebPort.Raw.SetParent(transform2, null);
                        if (this.fx == null)
                        {
                            gameObject1 = this.fx;
                        }
                        else
                        {
                            this.fx.SetActive(true);
                            if (this.hatFloating == null)
                            {
                                gameObject1 = this.hatFloating;
                            }
                            else
                            {
                                this.hatFloating.SetActive(true);
                                GameObject gameObject2 = this.gameObject;
                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                UnityEngine.Object.Destroy(gameObject2);
                                return true;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C5070 VA: 0x1804C5070 Slot: 5
    public override string GetInteractString()
    {
        LocalizedString localizedString1 = this.localizationOpenGift;
        if (localizedString1 == null)
        {
            throw new NullReferenceException();
        }
        return localizedString1.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableGift() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
