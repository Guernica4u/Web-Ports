using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5374

using System;
using UnityEngine;

using static __SharedBodyStubs;

namespace Inventory__Items__Pickups.Pickups
{

    public partial class XpVisuals : MonoBehaviour
    {
        public ParticleSystem ps; // 0x20
        [global::System.NonSerialized] public ParticleSystem.MainModule psMain; // 0x28
        public Pickup pickup; // 0x30
        public Color c_low; // 0x38
        public Color c_mid; // 0x48
        public Color c_high; // 0x58
        public Color c_echo; // 0x68
        [global::System.NonSerialized] public XpVisuals.XpTier currentXpTier; // 0x78
        // RVA: 0x3D3ED0 VA: 0x1803D3ED0
        public void Awake()
        {
            if (this.pickup == null)
            {
                Pickup pickup1 = this.pickup;
            }
            else
            {
                Action<int> action11 = this.pickup.A_ValueUpdated;
                Pickup pickup2 = this.pickup;
                Action<int> action12 = new Action<int>(this.OnValueUpdated);
                Delegate delegate1 = Delegate.Combine(action11, action12);
                if (delegate1 != null)
                {
                    Action<int> action13 = delegate1 as Action<int>;
                    if (action13 == null)
                    {
                        throw new InvalidCastException();
                    }
                    pickup2.A_ValueUpdated = action13;
                    Action<int> action14 = delegate1 as Action<int>;
                    if (action14 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    pickup2.A_ValueUpdated = null;
                }
                if (this.ps == null)
                {
                    var obj14 = this.ps;
                }
                else
                {
                    ParticleSystem.MainModule mainModule1 = (ParticleSystem.MainModule)(this.ps.main);
                    this.psMain = mainModule1;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3D4010 VA: 0x1803D4010
        public void OnDestroy()
        {
            if (this.pickup == null)
            {
                throw new NullReferenceException();
            }
            Action<int> action11 = this.pickup.A_ValueUpdated;
            Pickup pickup1 = this.pickup;
            Action<int> action12 = new Action<int>(this.OnValueUpdated);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                pickup1.A_ValueUpdated = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                pickup1.A_ValueUpdated = null;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void Update()
        {
        }
        // RVA: 0x3D4370 VA: 0x1803D4370
        public void SetEchoXp()
        {
            this.psMain.startColor = new ParticleSystem.MinMaxGradient(this.c_echo);
        }
        // RVA: 0x3D4110 VA: 0x1803D4110
        public void OnValueUpdated(int newValue)
        {
            int tier = newValue < 10 ? (int)XpVisuals.XpTier.Low : (newValue >= 50 ? (int)XpVisuals.XpTier.High : (int)XpVisuals.XpTier.Medium);
            if ((int)this.currentXpTier == tier) return;

            Color color;
            float scale;
            if (newValue < 10)
            {
                this.currentXpTier = XpVisuals.XpTier.Low;
                color = this.c_low;
                scale = 1f;
            }
            else if (newValue < 50)
            {
                this.currentXpTier = XpVisuals.XpTier.Medium;
                color = this.c_mid;
                scale = 1.25f;
            }
            else
            {
                this.currentXpTier = XpVisuals.XpTier.High;
                color = this.c_high;
                scale = 1.5f;
            }
            this.psMain.startColor = new ParticleSystem.MinMaxGradient(color);
            this.transform.localScale = Vector3.one * scale;
        }
        // RVA: 0x3D3FF0 VA: 0x1803D3FF0
        public XpVisuals.XpTier GetXpTier(int value)
        {
            if (value < 10)
            {
                return 0;
            }
            return unchecked((XpVisuals.XpTier)(((value >= 50) ? 50 : 10)));
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public XpVisuals() : base()
        {
            {} return;
        }

        public enum XpTier
        {
            Low = 0,
            Medium = 10,
            High = 50,
        }
    }
}
