// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4655

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class CameraFadeObject : MonoBehaviour
{
    public Renderer renderer; // 0x20
    [global::System.NonSerialized] public Material defaultMaterial; // 0x28
    public Material fadeMaterial; // 0x30
    [global::System.NonSerialized] public bool fading; // 0x38
    [global::System.NonSerialized] public float stopFadeTime; // 0x3c
    // RVA: 0x3509B0 VA: 0x1803509B0
    public void Start()
    {
        if (this.renderer == null)
        {
            throw new NullReferenceException();
        }
        Material material1 = (Material)(((Renderer)(object)(this.renderer)).sharedMaterial);
        this.defaultMaterial = material1;
        Action<GameObject> action11 = PlayerCamera.A_CameraFadeObjectEnter;
        Action<GameObject> action12 = new Action<GameObject>(this.OnFadeObject);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<GameObject> action13 = delegate1 as Action<GameObject>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerCamera.A_CameraFadeObjectEnter = action13;
            Action<GameObject> action14 = delegate1 as Action<GameObject>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerCamera.A_CameraFadeObjectEnter = null;
        }
    }
    // RVA: 0x3507A0 VA: 0x1803507A0
    public void OnDestroy()
    {
        Action<GameObject> action11 = PlayerCamera.A_CameraFadeObjectEnter;
        Action<GameObject> action12 = new Action<GameObject>(this.OnFadeObject);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<GameObject> action13 = delegate1 as Action<GameObject>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerCamera.A_CameraFadeObjectEnter = action13;
            Action<GameObject> action14 = delegate1 as Action<GameObject>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerCamera.A_CameraFadeObjectEnter = null;
        }
    }
    // RVA: 0x3508D0 VA: 0x1803508D0
    public void OnFadeObject(GameObject go)
    {
        GameObject gameObject1 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (go != gameObject1);
        if (flag1)
        {
            return;
        }
        if (this.fading == flag1)
        {
            if (this.renderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.renderer)).material = (Material)(object)(this.fadeMaterial);
        }
        this.fading = true;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time + 0.08f;
        this.stopFadeTime = real1;
    }
    // RVA: 0x350B40 VA: 0x180350B40
    public void Update()
    {
        if (!this.fading)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) >= (this.stopFadeTime)) == false)
        {
            return;
        }
        this.fading = false;
        if (this.renderer == null)
        {
            throw new NullReferenceException();
        }
        ((Renderer)(object)(this.renderer)).material = (Material)(object)(this.defaultMaterial); return;
    }
    // RVA: 0x350B10 VA: 0x180350B10
    public void StopFade()
    {
        this.fading = false;
        if (this.renderer == null)
        {
            throw new NullReferenceException();
        }
        ((Renderer)(object)(this.renderer)).material = (Material)(object)(this.defaultMaterial); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CameraFadeObject() : base()
    {
        {} return;
    }
}
