using System.Collections.Generic;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4973

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class XpAndGoldText : MonoBehaviour
{
    public string prefix; // 0x20
    public TextMeshProUGUI text; // 0x28
    [global::System.NonSerialized] public float timeout; // 0x30
    [global::System.NonSerialized] public int amount; // 0x34
    [global::System.NonSerialized] public float startFadeTime; // 0x38
    [global::System.NonSerialized] public float fadeTime; // 0x3c
    [global::System.NonSerialized] public float timeToFade; // 0x40
    // RVA: 0x5471D0 VA: 0x1805471D0
    public void Add(int amount)
    {
        if (amount < 0) return;
        if (!this.gameObject.activeInHierarchy)
        {
            this.gameObject.SetActive(true);
            this.amount = 0;
        }
        Vector3 scale = this.transform.localScale;
        if (scale.x < 2f)
        {
            this.transform.localScale = new Vector3(scale.x * 1.3f, scale.y * 1.3f, scale.z * 1.3f);
        }
        this.amount += amount;
        this.text.text = this.prefix + this.amount.ToString();
        this.startFadeTime = MyTime.time + this.timeToFade;
    }
    // RVA: 0x547380 VA: 0x180547380
    public void Update()
    {
        TextMeshProUGUI textMeshProUgui1;
        float real14;
        Transform transform1 = this.transform;
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            goto L_18054761c;
        }
        L_18054761b:
        throw new NullReferenceException();
        L_18054761c:
        Vector3 vector31 = transform2.localScale;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        float real4 = Vector3.one.z;
        Vector3 vector32 = Vector3.one;
        float real5 = Vector3.one.y;
        float real6 = Time.deltaTime;
        float real7 = (0f > real6 * 6.0f) == true ? 0f : ((real6 * 6.0f) > (1.0f)) == false ? real6 * 6.0f : 1.0f;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real10 = (vector32.x - real3) * real7 + real3;
        transform1.localScale = new Vector3 { x = real10, y = (real5 - real2) * real7 + real2, z = (real4 - real1) * real7 + real1 };
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real11 = MyTime.time;
        if ((real11 > this.startFadeTime) == true)
        {
            float real12 = (MyTime.time - this.startFadeTime) / this.timeToFade;
            float real13 = (0f > real12) == true ? 0f : ((real12) > (1.0f)) == false ? real12 : 1.0f;
            if (this.text == null)
            {
                throw new NullReferenceException();
            }
            real14 = 1.0f - real13;
        }
        else
        {
            if (this.text == null)
            {
                throw new NullReferenceException();
            }
            real14 = 1.0f;
        }
        this.text.alpha = real14;
        float real15 = MyTime.time;
        float real16 = this.fadeTime + this.startFadeTime;
        if (((real15) > (real16)) == false)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false);
    }
    // RVA: 0x547630 VA: 0x180547630
    public XpAndGoldText() : base()
    {
        this.timeout = 1.0f;
        this.fadeTime = 0.75f;
        this.timeToFade = 0.75f;
        {} return;
    }
}
