using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4955

using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class GoldFilterUI : MonoBehaviour
{
    public CanvasGroup canvas; // 0x20
    public RawImage goldenUi; // 0x28
    public Transform lines1; // 0x30
    public Transform lines2; // 0x38
    [global::System.NonSerialized] public float timeLeft; // 0x40
    // RVA: 0x536BD0 VA: 0x180536BD0
    public void Awake()
    {
        Action<Pickup> action11 = Pickup.A_PickupTriggered;
        Action<Pickup> action12 = new Action<Pickup>(this.OnPickup);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<Pickup> action13 = delegate1 as Action<Pickup>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Pickup.A_PickupTriggered = action13;
            Action<Pickup> action14 = delegate1 as Action<Pickup>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Pickup.A_PickupTriggered = null;
        }
    }
    // RVA: 0x536D00 VA: 0x180536D00
    public void OnDestroy()
    {
        Action<Pickup> action11 = Pickup.A_PickupTriggered;
        Action<Pickup> action12 = new Action<Pickup>(this.OnPickup);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Pickup> action13 = delegate1 as Action<Pickup>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Pickup.A_PickupTriggered = action13;
            Action<Pickup> action14 = delegate1 as Action<Pickup>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Pickup.A_PickupTriggered = null;
        }
    }
    // RVA: 0x536E30 VA: 0x180536E30
    public void OnPickup(Pickup pickup)
    {
        if (pickup == null)
        {
            throw new NullReferenceException();
        }
        if (pickup.ePickup == EPickup.Stonks)
        {
            float real1 = (float)(global::Assets.Scripts.Inventory__Items__Pickups.Pickups.PowerupConstants.GetRageTime());
            this.timeLeft = real1;
        }
    }
    // RVA: 0x536E60 VA: 0x180536E60
    public void Update()
    {
        if (this.timeLeft <= 0f) return;
        this.timeLeft = Mathf.Max(0f, this.timeLeft - MyTime.deltaTime);
        this.canvas.alpha = this.timeLeft > 1f ? Mathf.Lerp(this.canvas.alpha, 1f, MyTime.deltaTime * 5f) : this.timeLeft;
        Color c = this.goldenUi.color;
        c.a = Mathf.PingPong(MyTime.time * 0.25f, 0.1f) + 0.15f;
        this.goldenUi.color = c;
        // fmod(time * 0.1, 1)
        float e = UnityEngine.UIElements.Experimental.Easing.InOutQuad((MyTime.time * 0.1f) % 1f);
        this.lines1.Rotate(Vector3.forward, MyTime.deltaTime * 20f);
        this.lines2.Rotate(Vector3.forward, MyTime.deltaTime * -20f);
        this.lines1.localScale = Mathf.Lerp(this.lines1.localScale.x, Mathf.PingPong(MyTime.time, 0.5f) + 2f, e) * Vector3.one;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GoldFilterUI() : base()
    {
        {} return;
    }
}
