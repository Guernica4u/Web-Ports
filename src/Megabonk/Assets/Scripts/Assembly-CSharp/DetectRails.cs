// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4625

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DetectRails : MonoBehaviour
{
    public LayerMask whatIsRails; // 0x20
    [global::System.NonSerialized] public PlayerMovement playerMovement; // 0x28
    [global::System.NonSerialized] public Collider[] buffer; // 0x30
    [global::System.NonSerialized] public string railTag; // 0x38
    // RVA: 0x333BD0 VA: 0x180333BD0
    public void Awake()
    {
        PlayerMovement playerMovement1 = (((Component)this)).GetComponent<PlayerMovement>();
        this.playerMovement = playerMovement1;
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
    }
    // RVA: 0x334190 VA: 0x180334190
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
    }
    // RVA: 0x334170 VA: 0x180334170
    public void OnDamage(PlayerHealth arg1, DamageContainer arg2, bool arg3)
    {
        if (this.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        this.playerMovement.StopRail(); return;
    }
    // RVA: 0x333D40 VA: 0x180333D40
    public void FixedUpdate()
    {
        object obj18;
        float real5;
        float real6;
        float real7;
        float real11;
        float real12;
        object obj32;
        Rail rail3;
        PlayerMovement playerMovement1 = this.playerMovement;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(playerMovement1 == null))
        {
            goto L_180334166;
        }
        return;
        L_180334166:
        if (this.playerMovement != null)
        {
            goto L_180334168;
        }
        var obj16 = this.playerMovement;
        L_18033415f:
        throw new NullReferenceException();
        L_180334168:
        Rigidbody rigidbody1 = this.playerMovement.rb;
        bool flag2 = (rigidbody1 == null);
        if (flag2)
        {
            return;
        }
        if (this.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        if (true == flag2)
        {

        }
        Rail rail1 = this.playerMovement.rail;
        bool flag3 = (rail1 != null);
        if (flag3)
        {
            return;
        }
        if (this.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        if (true == flag3)
        {

        }
        Rail rail2 = this.playerMovement.rail;
        if (rail2 != null)
        {
            return;
        }
        if (this.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        if (this.playerMovement.rb == null)
        {
            throw new NullReferenceException();
        }
        PlayerMovement playerMovement2 = this.playerMovement;
        float real1 = this.playerMovement.__field_playerRadius;
        Vector3 vector31 = this.playerMovement.rb.position;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        GameObject gameObject1 = playerMovement2.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        if (gameObject1.activeInHierarchy)
        {
            real5 = real2;
            real6 = real3;
            real7 = real4;
        }
        else
        {
            Transform transform1 = playerMovement2.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform1.position;
            float real8 = vector31.z;
            float real9 = vector31.y;
            float real10 = vector31.x;
            real5 = vector31.x;
            real6 = vector31.y;
            real7 = vector31.z;
        }
        float real13;
        if (playerMovement2.__field_crouchState == PlayerMovement.CrouchState.None)
        {
            real11 = real5 - playerMovement2.standingFeetOffset.x;
            real12 = real6 - playerMovement2.standingFeetOffset.y;
            real13 = real7 - playerMovement2.standingFeetOffset.z;
        }
        else
        {
            real11 = real5 - playerMovement2.crouchingFeetOffset.x;
            real12 = real6 - playerMovement2.crouchingFeetOffset.y;
            real13 = real7 - playerMovement2.crouchingFeetOffset.z;
        }
        Collider[] colliderArray1 = this.buffer;
        float real14 = (real1 * 1.75f * 0.5f * Vector3.up).x + real11;
        float real15 = real1 * 1.75f * 0.5f * Vector3.up.z + real13;
        float real16 = real1 * 1.75f * 0.5f * Vector3.up.y + real12;
        int num1 = ((int)(this.whatIsRails));
        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
        int num3 = Physics.OverlapSphereNonAlloc(new Vector3 { x = real14, y = real16, z = real15 }, real1 * 1.75f, colliderArray1, num1);
        if (num3 <= 0)
        {
            return;
        }
        int num4 = num3;
        int num5 = 0;
        while (true)
        {
            if (this.buffer == null)
            {
                obj32 = this.buffer;
                break;
            }
            if (unchecked((uint)(num5)) >= unchecked((uint)(this.buffer.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Collider collider1 = this.buffer[num5];
            if (collider1 == null)
            {
                obj32 = this.buffer;
                break;
            }
            if (collider1.CompareTag(this.railTag))
            {
                rail3 = collider1.GetComponent<Rail>();
                if (!(rail3 == null))
                {
                    if (rail3 == null)
                    {
                        break;
                    }
                    if (!(rail3.IsOnCooldown()))
                    {
                        goto L_180334149;
                    }
                }
            }
            if (!(num5 + 1 < num4))
            {
                return;
            }
            num5 += 1;
        }
        throw new NullReferenceException();
        L_180334149:
        if (this.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        this.playerMovement.StartRail(rail3);
        return;
        L_180334165:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3342E0 VA: 0x1803342E0
    public DetectRails() : base()
    {
        Collider[] colliderArray1 = new Collider[10];
        this.buffer = colliderArray1;
        this.railTag = "Rail";
        {} return;
    }
}
