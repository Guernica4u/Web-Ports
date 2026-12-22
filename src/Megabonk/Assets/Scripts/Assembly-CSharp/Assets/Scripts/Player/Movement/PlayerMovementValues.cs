// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5789

using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using UnityEngine;

namespace Assets.Scripts.Player.Movement
{

    public partial class PlayerMovementValues
    {
        public const float defaultMoveSpeed = 2700.0f;
        public const float defaultSwimSpeed = 10.0f;
        public const float defaultMaxSpeed = 10.0f;
        public const float defaultSlideForce = 200.0f;
        public const float defaultAirDeceleration = 0.003f;
        public const float defaultExtraGravity = 11.0f;
        [global::System.NonSerialized] public float __field_moveSpeed; // 0x10
        [global::System.NonSerialized] public float __field_maxRunSpeed; // 0x14
        [global::System.NonSerialized] public float __field_airDeceleration; // 0x18
        [global::System.NonSerialized] public float __field_slideForce; // 0x1c
        [global::System.NonSerialized] public float __field_extraGravity; // 0x20
        [global::System.NonSerialized] public float __field_swimSpeed; // 0x24
        [global::System.NonSerialized] public bool inited; // 0x28
        [global::System.NonSerialized] public ECharacter currentCharacter; // 0x2c
        [global::System.NonSerialized] public float counterMovement; // 0x30
        public float moveSpeed
        {
            // RVA: 0x4B7D80 VA: 0x1804B7D80
            get
            {
                return this.__field_moveSpeed;
            }
            // RVA: 0x4B7D90 VA: 0x1804B7D90
            set
            {
                this.__field_moveSpeed = value;
            }
        }
        public float maxRunSpeed
        {
            // RVA: 0x3C7480 VA: 0x1803C7480
            get
            {
                return this.__field_maxRunSpeed;
            }
            // RVA: 0x3C74E0 VA: 0x1803C74E0
            set
            {
                this.__field_maxRunSpeed = value;
            }
        }
        public float airDeceleration
        {
            // RVA: 0x3C7470 VA: 0x1803C7470
            get
            {
                return this.__field_airDeceleration;
            }
            // RVA: 0x3C74D0 VA: 0x1803C74D0
            set
            {
                this.__field_airDeceleration = value;
            }
        }
        public float slideForce
        {
            // RVA: 0x3C7410 VA: 0x1803C7410
            get
            {
                return this.__field_slideForce;
            }
            // RVA: 0x3C7490 VA: 0x1803C7490
            set
            {
                this.__field_slideForce = value;
            }
        }
        public float extraGravity
        {
            // RVA: 0x3C7420 VA: 0x1803C7420
            get
            {
                return this.__field_extraGravity;
            }
            // RVA: 0x3C74A0 VA: 0x1803C74A0
            set
            {
                this.__field_extraGravity = value;
            }
        }
        public float swimSpeed
        {
            // RVA: 0x3C74F0 VA: 0x1803C74F0
            get
            {
                return this.__field_swimSpeed;
            }
            // RVA: 0x3C7550 VA: 0x1803C7550
            set
            {
                this.__field_swimSpeed = value;
            }
        }
        // RVA: 0x4B7D10 VA: 0x1804B7D10
        public void Init(Rigidbody rb)
        {
            if (rb == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.__field_slideForce;
            float real2 = rb.mass;
            this.inited = true;
            this.__field_slideForce = real2 * real1;
        }
        // RVA: 0x4B79F0 VA: 0x1804B79F0
        public void CreateMovement(Rigidbody rb, ECharacter character)
        {
            if (!(this.inited))
            {
                if (rb == null)
                {
                    throw new NullReferenceException();
                }
                float real1 = this.__field_slideForce;
                float real2 = rb.mass;
                this.inited = true;
                this.currentCharacter = character;
                this.__field_slideForce = real2 * real1;
            }
            else
            {
                if (unchecked((int)(character)) == unchecked((int)(this.currentCharacter)))
                {
                    return;
                }
                this.currentCharacter = character;
                if (rb == null)
                {
                    throw new NullReferenceException();
                }
            }
            float real3 = rb.mass;
            this.__field_moveSpeed = real3 * 2700.0f;
            float real4 = rb.mass;
            this.__field_maxRunSpeed = 10.0f;
            this.__field_airDeceleration = 0.003f;
            this.__field_slideForce = real4 * 200.0f;
            float real5 = character != ECharacter.Calcium ? character != ECharacter.TonyMcZoom ? 1.0f : 0.15f : 0.2f;
            this.counterMovement = real5;
            float real6 = rb.mass;
            this.__field_swimSpeed = real6 * 10.0f;
            if (character == ECharacter.Spaceman)
            {
                float real7 = rb.mass;
                this.__field_extraGravity = real7 * -11.0f * 0.75f;
                return;
            }
            if (character == ECharacter.Vlad)
            {
                this.__field_extraGravity = 0.0f;
                return;
            }
            float real8 = rb.mass;
            this.__field_extraGravity = real8 * 11.0f;
        }
        // RVA: 0x4B7B80 VA: 0x1804B7B80
        public static float GetCounterMovementMultiplier(ECharacter character)
        {
            if (character != ECharacter.Calcium)
            {
                if (character != ECharacter.TonyMcZoom)
                {
                    return 1.0f;
                }
                return 0.15f;
            }
            return 0.2f;
        }
        // RVA: 0x4B7C50 VA: 0x1804B7C50
        public static float GetMoveSpeedMultiplier(ECharacter character)
        {
            return 1.0f;
        }
        // RVA: 0x4B7B60 VA: 0x1804B7B60
        public float GetCounterMovementMultiplier(FrictionModifier.EFrictionSurface surface)
        {
            float real1 = unchecked((int)(surface)) == 0 ? this.counterMovement : surface != FrictionModifier.EFrictionSurface.Ice ? this.counterMovement : this.counterMovement * 0.75f;
            return real1;
        }
        // RVA: 0x4B7CD0 VA: 0x1804B7CD0
        public static float GetSlowdownMultiplier(FrictionModifier.EFrictionSurface surface, ECharacter character)
        {
            if (character != ECharacter.Calcium)
            {
                if (character == ECharacter.TonyMcZoom)
                {
                    return 0f;
                }
                if (unchecked((int)(surface)) != 0)
                {
                    if (surface != FrictionModifier.EFrictionSurface.Ice)
                    {
                        return 1.0f;
                    }
                    return 0.4f;
                }
                return 1.0f;
            }
            return 0.06f;
        }
        // RVA: 0x4B7C60 VA: 0x1804B7C60
        public float GetMoveSpeed(FrictionModifier.EFrictionSurface surface, bool grounded)
        {
            float real6;
            float real1 = PlayerStats.GetStat(EStat.MoveSpeedMultiplier);
            float real2 = (real1 - 1.5f) * 0.25f + 1.0f;
            float real3;
            if ((1.0f > real2) == true)
            {
                real6 = 1.0f;
                real3 = real6;
            }
            else if (((real2) > (4.0f)) == false)
            {
                real3 = real2;
            }
            else
            {
                real6 = 4.0f;
                real3 = real6;
            }
            float real4 = this.__field_moveSpeed;
            float real5 = surface != FrictionModifier.EFrictionSurface.Ice ? real4 : this.__field_moveSpeed * 0.4f;
            return real5 * real3;
        }
        // RVA: 0x4B7BB0 VA: 0x1804B7BB0
        public float GetGravity(Rigidbody rb, ECharacter character)
        {
            if (character != ECharacter.Spaceman)
            {
                if (character == ECharacter.Vlad)
                {
                    return 0f;
                }
                if (rb != null)
                {
                    float real2 = rb.mass;
                    return real2 * 11.0f;
                }
            }
            else if (rb != null)
            {
                float real1 = rb.mass;
                return real1 * -11.0f * 0.75f;
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B7C20 VA: 0x1804B7C20
        public float GetMaxSpeed()
        {
            float real1 = this.__field_maxRunSpeed;
            float real2 = PlayerStats.GetStat(EStat.MoveSpeedMultiplier);
            return real2 * real1;
        }
        // RVA: 0x3C7480 VA: 0x1803C7480
        public float GetMaxSpeedNoMultiplier()
        {
            return this.__field_maxRunSpeed;
        }
        // RVA: 0x4B7D60 VA: 0x1804B7D60
        public PlayerMovementValues() : base()
        {
            this.__field_slideForce = 200.0f;
            this.__field_extraGravity = 11.0f;
            this.__field_swimSpeed = 10.0f;
        }
    }
}
