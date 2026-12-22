using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5162

using System;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UiTextPopup : MonoBehaviour
{
    public TextMeshProUGUI t_text; // 0x20
    public GameObject parent; // 0x28
    public CanvasGroup canvasGroup; // 0x30
    [global::System.NonSerialized] public float startFadeTime; // 0x38
    [global::System.NonSerialized] public float fadeTime; // 0x3c
    [global::System.NonSerialized] public float upSpeed; // 0x40
    [global::System.NonSerialized] public float scaleSpeed; // 0x44
    [global::System.NonSerialized] public Vector3 desiredScale; // 0x48
    public RandomSfx sfx; // 0x58
    public RectTransform overlayCanvas; // 0x60
    [global::System.NonSerialized] public bool fading; // 0x68
    [global::System.NonSerialized] public float fadeTimer; // 0x6c
    // RVA: 0x393C20 VA: 0x180393C20
    public Vector2 TransformCameraToOverlaySpace(Vector3 position) => new Vector2(position.x, position.y);
    // RVA: 0x393980 VA: 0x180393980
    public void SetTextCameraSpace(string text, Vector3 position, Color color, float desiredScale = 1.0f)
    {
        Color color1 = color;
        float real2 = position.x;
        float real3 = position.y;
        float real4 = position.x;
        float real5 = position.y;
        this.SetText(text, new Vector3 { x = real2, y = real3, z = 0.0f }, color1, desiredScale);
    }
    // RVA: 0x3939E0 VA: 0x1803939E0
    public void SetText(string text, Vector3 position, Color color, float desiredScale = 1.0f)
    {
        this.parent.SetActive(true);
        this.sfx.Play(0f, 1.0f);
        this.upSpeed = 70f;
        this.parent.transform.position = position;
        this.t_text.color = color;
        this.t_text.text = text;
        this.fadeTimer = 0f;
        this.fading = false;
        this.desiredScale = desiredScale * Vector3.one;
        this.parent.transform.localScale = Vector3.zero;
        this.CancelInvoke();
        this.Invoke("StartFade", this.startFadeTime);
    }
    // RVA: 0x393BD0 VA: 0x180393BD0
    public void StartFade()
    {
        this.fading = true;
        this.fadeTimer = 0.0f;
        this.Invoke("HideObject", this.fadeTime); return;
    }
    // RVA: 0x393C40 VA: 0x180393C40
    public void Update()
    {
        if (this.fadeTimer < 1f)
        {
            if (!this.fading)
            {
                this.fadeTimer = Mathf.Clamp01(this.fadeTimer + Time.deltaTime / (this.fadeTime * 0.5f));
                this.canvasGroup.alpha = this.fadeTimer;
            }
            else
            {
                this.fadeTimer = Mathf.Clamp01(this.fadeTimer + Time.deltaTime / this.fadeTime);
                this.canvasGroup.alpha = 1f - this.fadeTimer;
            }
        }
        this.upSpeed = Mathf.Lerp(this.upSpeed, 0f, Mathf.Clamp01(Time.deltaTime * 2.5f));
        Transform t = this.parent.transform;
        t.position += Vector3.up * Time.deltaTime * this.upSpeed;
        t.localScale = Vector3.Lerp(t.localScale, this.desiredScale, Mathf.Clamp01(Time.deltaTime * this.scaleSpeed));
    }
    // RVA: 0x393950 VA: 0x180393950
    public void HideObject()
    {
        if (this.parent == null)
        {
            throw new NullReferenceException();
        }
        this.parent.SetActive(false); return;
    }
    // RVA: 0x393FA0 VA: 0x180393FA0
    public UiTextPopup() : base()
    {
        this.startFadeTime = 1.0f;
        this.fadeTime = 0.5f;
        this.upSpeed = 100.0f;
        this.scaleSpeed = 30.0f;
        {} return;
    }
}
