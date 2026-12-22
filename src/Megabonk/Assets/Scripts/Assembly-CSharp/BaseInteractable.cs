// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4756

using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public abstract partial class BaseInteractable : MonoBehaviour
{
    public bool isItemSource; // 0x20
    [global::System.NonSerialized] public Outline outline; // 0x28
    [global::System.NonSerialized] public DetectInteractables detectInteractables; // 0x30
    public Vector3 textOffset; // 0x38
    [global::System.NonSerialized] public Vector3 textOffsetCalculated; // 0x44
    public static Action<string> A_DebugSpawn; // static @0x0
    public static Action<string> A_DebugDisable; // static @0x8
    public bool showOutline; // 0x50
    // RVA: 0x4BFE00 VA: 0x1804BFE00
    public void Start()
    {
        unsafe
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                goto L_1804c0063;
            }
            L_1804c0062:
            throw new NullReferenceException();
            L_1804c0063:
            Vector3 vector31 = transform1.right;
            float real1 = this.textOffset.x * vector31.z;
            float real2 = this.textOffset.x * vector31.x;
            float real3 = this.textOffset.x * vector31.y;
            float real4 = vector31.x;
            float real5 = vector31.y;
            float real6 = vector31.z;
            Transform transform2 = this.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform2.up;
            float real7 = this.textOffset.y * vector31.x + real2;
            float real8 = this.textOffset.y * vector31.z + real1;
            float real9 = this.textOffset.y * vector31.y + real3;
            float real10 = vector31.x;
            float real11 = vector31.y;
            float real12 = vector31.z;
            Transform transform3 = this.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform3.forward;
            float real13 = vector31.x;
            float real14 = this.textOffset.z * vector31.x + real7;
            float real15 = vector31.y;
            float real16 = this.textOffset.z * vector31.y + real9;
            this.textOffsetCalculated.x = real14;
            this.textOffsetCalculated.y = real16;
            float real17 = vector31.z;
            float real18 = this.textOffset.z * vector31.z + real8;
            this.textOffsetCalculated.z = real18;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            bool flag1 = MapController.IsMainMenu();
            if (!(flag1))
            {
                if (this.isItemSource != flag1)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                    if (ChallengesTracker.HasChallengeModifier("no_items"))
                    {
                        Transform transform4 = this.transform;
                        if (transform4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Transform transform5 = (Transform)(transform4.root);
                        if (transform5 == null)
                        {
                            throw new NullReferenceException();
                        }
                        GameObject gameObject1 = transform5.gameObject;
                        if (gameObject1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        gameObject1.SetActive(false);
                    }
                }
            }
            if (this.ShowInDebug())
            {
                Action<string> action11 = BaseInteractable.A_DebugSpawn;
                if (action11 != null)
                {
                    Action<string> action12 = BaseInteractable.A_DebugSpawn;
                    string text1 = this.GetDebugName();
                    action12.Invoke(text1);
                }
            }
            return;
        }
    }
    // RVA: 0x4BFCC0 VA: 0x1804BFCC0
    public void StartHover(DetectInteractables detectInteractables)
    {
        Outline outline1 = this.outline;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (outline1 != null)
        {
            return;
        }
        this.detectInteractables = detectInteractables;
        if (!this.showOutline)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            Outline outline3;
            Outline outline2 = gameObject1.AddComponent<Outline>();
            this.outline = outline2;
            if (this.outline == null)
            {
                outline3 = this.outline;
            }
            else
            {
                this.outline.OutlineMode = Outline.Mode.OutlineVisible;
                Outline outline4 = this.outline;
                Color color1 = this.GetColor();
                if (outline4 == null)
                {
                    float real1 = color1.a;
                    float real2 = color1.b;
                    float real3 = color1.g;
                    float real4 = color1.r;
                }
                else
                {
                    float real5 = color1.r;
                    float real6 = color1.g;
                    float real7 = color1.b;
                    float real8 = color1.a;
                    float real9 = color1.r;
                    float real10 = color1.g;
                    float real11 = color1.b;
                    float real12 = color1.a;
                    outline4.OutlineColor = new Color { r = real5, g = real6, b = real7, a = real8 };
                    if (this.outline == null)
                    {
                        outline3 = this.outline;
                    }
                    else
                    {
                        this.outline.OutlineWidth = 5.0f;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4BFBE0 VA: 0x1804BFBE0
    public void RefreshInteractable()
    {
        DetectInteractables detectInteractables1 = this.detectInteractables;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (detectInteractables1 == null)
        {
            return;
        }
        DetectInteractables detectInteractables2 = this.detectInteractables;
        if (detectInteractables2 != null)
        {
            detectInteractables2.RefreshCurrentInteractable();
            Outline outline1 = this.outline;
            if (!(outline1 != null))
            {
                return;
            }
            Outline outline2 = this.outline;
            Color color1 = this.GetColor();
            if (outline2 == null)
            {
                float real1 = color1.a;
                float real2 = color1.b;
                float real3 = color1.g;
                float real4 = color1.r;
            }
            else
            {
                float real5 = color1.r;
                float real6 = color1.g;
                float real7 = color1.b;
                float real8 = color1.a;
                float real9 = color1.r;
                float real10 = color1.g;
                float real11 = color1.b;
                float real12 = color1.a;
                outline2.OutlineColor = new Color { r = real5, g = real6, b = real7, a = real8 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C0070 VA: 0x1804C0070
    public void StopHover()
    {
        this.detectInteractables = null;
        Outline outline1 = this.outline;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(outline1 == null))
        {
            Outline outline2 = this.outline;
            UnityEngine.Object.Destroy(outline2);
            this.outline = null;
        }
    }
    // RVA: 0x4BFAA0 VA: 0x1804BFAA0
    public void OnDestroy()
    {
        DetectInteractables detectInteractables1 = this.detectInteractables;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (detectInteractables1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                DetectInteractables detectInteractables2 = this.detectInteractables;
                if (detectInteractables2 == null)
                {
                    throw new NullReferenceException();
                }
                detectInteractables2.InteractableDestroyed();
            }
        }
        this.detectInteractables = null;
        Outline outline1 = this.outline;
        if (!(outline1 == null))
        {
            Outline outline2 = this.outline;
            UnityEngine.Object.Destroy(outline2);
            this.outline = null;
        }
    }
    public abstract bool Interact();
    public abstract string GetInteractString();
    // RVA: 0x3C84A0 VA: 0x1803C84A0 Slot: 6
    public virtual Color GetColor()
    {
        Color __ret = default;
        __ret.r = 1.0f;
        __ret.g = 1.0f;
        __ret.b = 1.0f;
        __ret.a = 1.0f;
        return __ret;
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 7
    public virtual bool CanInteract()
    {
        return true;
    }
    // RVA: 0x4BFA80 VA: 0x1804BFA80
    public Vector3 GetOffset()
    {
        Vector3 __ret = default;
        float real1 = this.textOffsetCalculated.x;
        float real2 = this.textOffsetCalculated.y;
        __ret.x = real1;
        __ret.y = real2;
        float real3 = this.textOffsetCalculated.z;
        __ret.z = real3;
        return __ret;
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 8
    public virtual bool ShowInDebug()
    {
        return false;
    }
    // RVA: 0x384460 VA: 0x180384460 Slot: 9
    public virtual string GetDebugName()
    {
        return string.Empty;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public BaseInteractable() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
