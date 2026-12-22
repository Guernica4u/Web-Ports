using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4633

using Assets.Scripts.Managers;
using MilkShake;
using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PlayerFx : MonoBehaviour
{
    public GameObject jumpFx; // 0x20
    public GameObject landFx; // 0x28
    public PlayerMovement playerMovement; // 0x30
    public ShakePreset landingShake; // 0x38
    // RVA: 0x338A20 VA: 0x180338A20
    public void Awake()
    {
        Action<float> action11 = PlayerMovement.A_Landed;
        Action<float> action12 = new Action<float>(this.OnLanded);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<float> action13 = delegate1 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_Landed = action13;
            Action<float> action14 = delegate1 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_Landed = null;
        }
        Action<PlayerMovement> action15 = PlayerMovement.A_Jumped;
        Action<PlayerMovement> action16 = new Action<PlayerMovement>(this.OnJumped);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<PlayerMovement> action17 = delegate2 as Action<PlayerMovement>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_Jumped = action17;
            Action<PlayerMovement> action18 = delegate2 as Action<PlayerMovement>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_Jumped = null;
        }
    }
    // RVA: 0x338C40 VA: 0x180338C40
    public void OnDestroy()
    {
        Action<float> action11 = PlayerMovement.A_Landed;
        Action<float> action12 = new Action<float>(this.OnLanded);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<float> action13 = delegate1 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_Landed = action13;
            Action<float> action14 = delegate1 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_Landed = null;
        }
        Action<PlayerMovement> action15 = PlayerMovement.A_Jumped;
        Action<PlayerMovement> action16 = new Action<PlayerMovement>(this.OnJumped);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<PlayerMovement> action17 = delegate2 as Action<PlayerMovement>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_Jumped = action17;
            Action<PlayerMovement> action18 = delegate2 as Action<PlayerMovement>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_Jumped = null;
        }
    }
    // RVA: 0x338E60 VA: 0x180338E60
    public void OnJumped(PlayerMovement obj) { this.Burst(this.jumpFx, this.jumpFx.transform.rotation, 0.5f); }
    // RVA: 0x339040 VA: 0x180339040
    public void OnLanded(float fallSpeed)
    {
        if (fallSpeed < 8f) return;
        this.Burst(this.landFx, Quaternion.LookRotation(Vector3.up), 1.4f);
        if (PlayerCamera.Instance.shaker != null) PlayerCamera.Instance.shaker.Shake(this.landingShake, null);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PlayerFx() : base()
    {
        {} return;
    }
}
