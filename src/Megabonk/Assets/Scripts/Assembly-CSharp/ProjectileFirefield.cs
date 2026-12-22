// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4819

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class ProjectileFirefield : ProjectileBase
{
    [global::System.NonSerialized] public float spawnTime; // 0x68
    [global::System.NonSerialized] public float aliveTime; // 0x6c
    [global::System.NonSerialized] public float spawnRadius; // 0x70
    [global::System.NonSerialized] public Vector3 normal; // 0x74
    public Firefield firefield; // 0x80
    [global::System.NonSerialized] public string damageSource; // 0x88
    // RVA: 0x4EBA30 VA: 0x1804EBA30 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        float real1 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
        Transform transform1 = this.transform;
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            Vector3 vector31 = transform2.position;
            float real2 = vector31.y;
            float real3 = vector31.x;
            float real4 = vector31.z;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.playerRenderer == null)
                {
                    var obj20 = myPlayer1.playerRenderer;
                }
                else
                {
                    Transform transform3 = myPlayer1.playerRenderer.transform;
                    if (transform3 != null)
                    {
                        vector31 = transform3.forward;
                        float real5 = real1 * 4.0f * vector31.y * 0.5f;
                        float real6 = real1 * 4.0f * vector31.z * 0.5f;
                        float real7 = real3 - real1 * 4.0f * vector31.x * 0.5f;
                        float real8 = real2 - real1 * 4.0f * vector31.y * 0.5f;
                        float real9 = real4 - real1 * 4.0f * vector31.z * 0.5f;
                        if (transform1 == null)
                        {
                            float real10 = vector31.y;
                            float real11 = vector31.x;
                            float real12 = vector31.z;
                        }
                        else
                        {
                            float real16 = vector31.y;
                            float real17 = vector31.x;
                            float real18 = vector31.z;
                            float real19 = real3 - real1 * 4.0f * vector31.x * 0.5f;
                            float real20 = real2 - real1 * 4.0f * vector31.y * 0.5f;
                            float real21 = real4 - real1 * 4.0f * vector31.z * 0.5f;
                            transform1.position = new Vector3 { x = real7, y = real8, z = real9 };
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                Firefield firefield1 = this.firefield;
                                vector31 = myPlayer2.GetFeetPosition();
                                float real22 = vector31.z;
                                float real23 = vector31.x;
                                float real24 = vector31.y;
                                float real25 = vector31.x;
                                float real26 = vector31.y;
                                float real27 = this.GetDuration();
                                if (firefield1 != null)
                                {
                                    string text1 = this.damageSource;
                                    WeaponBase weaponBase2 = this.weaponBase;
                                    float real28 = 0f;
                                    (firefield1).Set(new Vector3 { x = real19, y = real20, z = real21 }, new Vector3 { x = real23, y = real24, z = real22 }, real1 * 4.0f, real27, real28, weaponBase2, text1);
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x331AB0 VA: 0x180331AB0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Vector3 __ret = default;
        __ret.x = Vector3.zero.x;
        __ret.y = Vector3.zero.y;
        float real1 = Vector3.zero.z;
        Vector3 vector31 = Vector3.zero;
        __ret.z = real1;
        return __ret;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
    public override void MyFixedUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void CheckDamage()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
    public override void MyUpdate()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        return false;
    }
    // RVA: 0x4EBCC0 VA: 0x1804EBCC0
    public ProjectileFirefield() : base()
    {
        Type type1 = typeof(EWeapon);
        string text1 = (EWeapon.Flamewalker).ToString();
        this.damageSource = text1;
    }
}
