// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4639

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PlayerShieldEffects : MonoBehaviour
{
    public ParticleSystem shieldBreakFx; // 0x20
    public ParticleSystem shieldChargeFx; // 0x28
    public AudioSource shieldBreakSfx; // 0x30
    public AudioSource shieldChargeSfx; // 0x38
    [global::System.NonSerialized] public bool shieldBroken; // 0x40
    // RVA: 0x35E000 VA: 0x18035E000
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
        Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
        Delegate delegate2 = Delegate.Combine(action35, action36);
        if (delegate2 != null)
        {
            Action<PlayerHealth, float, bool> action37 = delegate2 as Action<PlayerHealth, float, bool>;
            if (action37 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Heal = action37;
            Action<PlayerHealth, float, bool> action38 = delegate2 as Action<PlayerHealth, float, bool>;
            if (action38 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Heal = null;
        }
    }
    // RVA: 0x35E290 VA: 0x18035E290
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
        Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
        Delegate delegate2 = Delegate.Remove(action35, action36);
        if (delegate2 != null)
        {
            Action<PlayerHealth, float, bool> action37 = delegate2 as Action<PlayerHealth, float, bool>;
            if (action37 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Heal = action37;
            Action<PlayerHealth, float, bool> action38 = delegate2 as Action<PlayerHealth, float, bool>;
            if (action38 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Heal = null;
        }
    }
    // RVA: 0x35E240 VA: 0x18035E240
    public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
    {
        if (!shieldDamage)
        {
            return;
        }
        if (ph != null)
        {
            object obj1;
            if (((0f) >= (ph.shield)) == false)
            {
                return;
            }
            if (this.shieldBreakFx == null)
            {
                obj1 = this.shieldBreakFx;
            }
            else
            {
                this.shieldBreakFx.Play();
                if (this.shieldBreakSfx == null)
                {
                    obj1 = this.shieldBreakSfx;
                }
                else
                {
                    this.shieldBreakSfx.Play();
                    this.shieldBroken = true;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35E4D0 VA: 0x18035E4D0
    public void OnHeal(PlayerHealth ph, float amount, bool isShield)
    {
        if (!(this.shieldBroken))
        {
            return;
        }
        if (ph != null)
        {
            object obj1;
            if (((ph.shield) > (0f)) == false)
            {
                float real1 = ph.shield;
                return;
            }
            if (this.shieldChargeFx == null)
            {
                obj1 = this.shieldChargeFx;
                float real2 = ph.shield;
            }
            else
            {
                this.shieldChargeFx.Play();
                if (this.shieldChargeSfx == null)
                {
                    obj1 = this.shieldChargeSfx;
                }
                else
                {
                    this.shieldChargeSfx.Play();
                    this.shieldBroken = false;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35E530 VA: 0x18035E530
    public PlayerShieldEffects() : base()
    {
        this.shieldBroken = true;
        {} return;
    }
}
