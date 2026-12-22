using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4970

using System;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ScoreUiPrefab : MonoBehaviour
{
    public TextMeshProUGUI t_score; // 0x20
    public TextMeshProUGUI t_desc; // 0x28
    [global::System.NonSerialized] public float desiredScale; // 0x30
    [global::System.NonSerialized] public float startFadeTime; // 0x34
    [global::System.NonSerialized] public float fadeTime; // 0x38
    public float bounceSpeed; // 0x3c
    public float scaleSpeed; // 0x40
    [global::System.NonSerialized] public float scaleMultiplier; // 0x44
    [global::System.NonSerialized] public bool moveDesc; // 0x48
    [global::System.NonSerialized] public bool isActive; // 0x49
    // RVA: 0x5402E0 VA: 0x1805402E0
    public void Update()
    {
        if (this.desiredScale > 1f)
        {
            this.desiredScale -= Time.deltaTime * this.bounceSpeed;
        }
        Transform scoreTransform = this.t_score.transform;
        Vector3 current = scoreTransform.localScale;
        float t = Mathf.Clamp01(Time.deltaTime * this.scaleSpeed);
        Vector3 target = this.desiredScale * Vector3.one;
        scoreTransform.localScale = new Vector3(
            (target.x - current.x) * t + current.x,
            (target.y - current.y) * t + current.y,
            (target.z - current.z) * t + current.z) * this.scaleMultiplier;
        if (!this.moveDesc) return;
        RectTransform descRect = this.t_desc.rectTransform;
        Vector2 pos = descRect.anchoredPosition;
        float t2 = Mathf.Clamp01(Time.deltaTime * this.scaleSpeed);
        descRect.anchoredPosition = new Vector2((0f - pos.x) * t2 + pos.x, (0f - pos.y) * t2 + pos.y);
    }
    // RVA: 0x53FF30 VA: 0x18053FF30
    public void SetScore(string description, string header, float sizeMultiplier)
    {
        this.gameObject.SetActive(true);
        this.transform.localScale = sizeMultiplier * Vector3.one;
        this.t_score.text = header ?? "";
        this.t_score.transform.localScale = Vector3.one * 0.2f;
        this.t_desc.text = description;
        RectTransform descRect = this.t_desc.rectTransform;
        descRect.anchoredPosition = new Vector2(0f, -descRect.sizeDelta.y);
        this.moveDesc = false;
        this.desiredScale = 2f;
        this.t_score.CrossFadeAlpha(1f, 0f, true);
        this.CancelInvoke();
        this.Invoke("ShowDesc", 0.25f);
        this.Invoke("StartFade", this.startFadeTime);
    }
    // RVA: 0x540240 VA: 0x180540240
    public void StartFade()
    {
        TextMeshProUGUI textMeshProUgui1;
        if (this.t_score == null)
        {
            textMeshProUgui1 = this.t_score;
        }
        else
        {
            this.t_score.CrossFadeAlpha(0f, this.fadeTime, true);
            if (this.t_desc == null)
            {
                textMeshProUgui1 = this.t_desc;
            }
            else
            {
                this.t_desc.CrossFadeAlpha(0f, this.fadeTime, true);
                this.Invoke("DisableObject", this.fadeTime); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x540200 VA: 0x180540200
    public void ShowDesc()
    {
        this.moveDesc = true;
        if (this.t_desc == null)
        {
            throw new NullReferenceException();
        }
        this.t_desc.CrossFadeAlpha(1.0f, 0f, true);
    }
    // RVA: 0x53FEF0 VA: 0x18053FEF0
    public void DisableObject()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false);
        this.isActive = false;
    }
    // RVA: 0x5405D0 VA: 0x1805405D0
    public ScoreUiPrefab() : base()
    {
        this.startFadeTime = 1.5f;
        this.fadeTime = 1.0f;
        this.bounceSpeed = 3.5f;
        this.scaleSpeed = 16.0f;
        this.scaleMultiplier = 1.0f;
        {} return;
    }
}
