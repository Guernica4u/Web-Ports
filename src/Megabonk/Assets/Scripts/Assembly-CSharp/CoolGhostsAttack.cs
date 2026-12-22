using UnityEngine.Pool;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4692

using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class CoolGhostsAttack : ConstantAttack
{
    public GameObject projectilePrefab; // 0x28
    [global::System.NonSerialized] public List<GameObject> projectiles; // 0x30
    [global::System.NonSerialized] public int maxProjectiles = 50; // 0x38
    [global::System.NonSerialized] public List<float> angles; // 0x40
    [global::System.NonSerialized] public float radius; // 0x48
    // RVA: 0x354630 VA: 0x180354630 Slot: 4
    public override void Init()
    {
        this.RefreshProjectiles(); return;
    }
    // RVA: 0x354690 VA: 0x180354690
    public void RefreshProjectiles()
    {
        if (this.projectiles == null)
        {
            List<GameObject> list11 = new List<GameObject>();
            this.projectiles = list11;
        }
        WeaponBase weaponBase1 = this.weaponBase;
        RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
        int num1 = WeaponUtility.GetAttackQuantity(weaponBase1);
        int num2;
        if (num1 < 1)
        {
            num2 = 1;
        }
        else
        {
            int num3 = this.maxProjectiles;
            int num4 = this.maxProjectiles;
            num2 = ((num1 > num3) ? num4 : num1);
        }
        if (this.projectiles != null)
        {
            goto L_1803548fe;
        }
        object obj11 = this.projectiles;
        L_1803548fd:
        throw new NullReferenceException();
        L_1803548fe:
        int num5 = global::WebPort.Raw.L(this.projectiles)._size;
        if (num5 > num2)
        {
            int num6 = num5;
            List<GameObject> list12 = this.projectiles;
            while (this.projectiles != null)
            {
                GameObject gameObject1 = this.projectiles[num6];
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                UnityEngine.Object.Destroy(gameObject1);
                if (!(num6 + 1 > num2))
                {
                    return;
                }
                num6 += 1;
            }
            obj11 = this.projectiles;
            throw new NullReferenceException();
        }
        if (num5 >= num2)
        {
            List<GameObject> list13 = this.projectiles;
            return;
        }
        int num8 = num5;
        List<GameObject> list14 = this.projectiles;
        int num9 = num2;
        do
        {
            if (this.projectilePrefab == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.projectilePrefab;
            Transform transform1 = this.projectilePrefab.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, transform2);
            if (this.projectiles == null)
            {
                throw new NullReferenceException();
            }
            object obj20 = null;
            global::WebPort.Raw.L(this.projectiles)._version += 1;
            if (global::WebPort.Raw.L(this.projectiles)._items == null)
            {
                throw new NullReferenceException();
            }
            int num10 = global::WebPort.Raw.L(this.projectiles)._size;
            long num11 = unchecked((long)(int)(num10));
            if (unchecked((uint)(unchecked((int)(num11)))) < unchecked((uint)(global::WebPort.Raw.L(this.projectiles)._items.Length)))
            {
                global::WebPort.Raw.L(this.projectiles)._size = unchecked((int)(num11)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num11)))) >= unchecked((uint)(global::WebPort.Raw.L(this.projectiles)._items.Length)))
                {
                    break;
                }
                global::WebPort.Raw.L(this.projectiles)._items[num11] = gameObject3;
            }
            else
            {
                this.projectiles.Add(gameObject3);
            }
            if (!(num8 + 1 < num9))
            {
                return;
            }
            num8 += 1;
        }
        while (true);
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3542D0 VA: 0x1803542D0
    public void FixedUpdate()
    {
        object obj14;
        if (this.projectiles == null)
        {
            return;
        }
        if (global::WebPort.Raw.L(this.projectiles)._size <= 0)
        {
            List<GameObject> list11 = this.projectiles;
            return;
        }
        int num1 = global::WebPort.Raw.L(this.projectiles)._size;
        this.EnsureAngles(num1);
        if (this.projectiles == null)
        {
            obj14 = this.projectiles;
        }
        else
        {
            List<GameObject> list12 = this.projectiles;
            int num2 = 0;
            float real1 = 0.017453292f;
            while (true)
            {
                object obj16;
                if (num2 >= global::WebPort.Raw.L(list12)._size)
                {
                    return;
                }
                if (this.projectiles == null)
                {
                    obj16 = this.projectiles;
                    break;
                }
                GameObject gameObject1 = this.projectiles[num2];
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(gameObject1 == null))
                {
                    if (this.angles == null)
                    {
                        obj16 = this.angles;
                        break;
                    }
                    float real2 = this.angles[num2];
                    Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = 0.0f, y = real2 * real1, z = 0.0f });
                    Vector3 vector31 = Vector3.forward;
                    float real4 = vector31.z;
                    float real5 = quaternion1.w;
                    float real6 = quaternion1.z;
                    float real7 = quaternion1.y;
                    float real8 = quaternion1.x;
                    float real9 = quaternion1.x;
                    float real10 = quaternion1.y;
                    float real11 = quaternion1.z;
                    float real12 = quaternion1.w;
                    float real13 = quaternion1.x;
                    float real14 = quaternion1.y;
                    float real15 = quaternion1.z;
                    float real16 = quaternion1.w;
                    float real17 = Vector3.forward.x;
                    float real18 = Vector3.forward.y;
                    Vector3 vector32 = Vector3.forward;
                    Vector3 vector33 = new Quaternion { x = real13, y = real14, z = real15, w = real16 } * new Vector3 { x = real17, y = real18, z = real4 };
                    if (this.projectiles == null)
                    {
                        float real19 = vector33.z;
                        float real20 = vector33.y;
                        float real21 = vector33.x;
                        obj16 = this.projectiles;
                        break;
                    }
                    float real22 = vector33.z;
                    float real23 = vector33.y;
                    float real24 = vector33.x;
                    GameObject gameObject2 = this.projectiles[num2];
                    if (gameObject2 == null)
                    {
                        break;
                    }
                    Transform transform1 = gameObject2.transform;
                    Transform transform2 = this.transform;
                    if (transform2 == null)
                    {
                        break;
                    }
                    Vector3 vector34 = transform2.position;
                    float real25 = real24 * this.radius + vector34.x;
                    float real26 = real23 * this.radius + vector34.y;
                    float real27 = real22 * this.radius + vector34.z;
                    if (transform1 == null)
                    {
                        float real28 = vector34.z;
                        float real29 = vector34.y;
                        float real30 = vector34.x;
                        float real31 = this.radius;
                        break;
                    }
                    float real35 = vector34.z;
                    float real36 = vector34.y;
                    float real37 = vector34.x;
                    float real38 = real24 * this.radius + vector34.x;
                    float real39 = real23 * this.radius + vector34.y;
                    float real40 = real22 * this.radius + vector34.z;
                    transform1.position = new Vector3 { x = real25, y = real26, z = real27 };
                }
                if (this.projectiles == null)
                {
                    obj14 = this.projectiles;
                    break;
                }
                list12 = this.projectiles;
                num2 += 1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x354040 VA: 0x180354040
    public void EnsureAngles(int count)
    {
        if (count <= this.angles.Count) return;
        if (this.angles.Count == 0)
        {
            if (count >= 1) this.angles.Add(0f);
            if (count >= 2) this.angles.Add(180f);
        }
        while (this.angles.Count < count)
        {
            this.angles.Sort();
            int index = -1;
            float maxGap = -1f;
            for (int i = 0; i < this.angles.Count; i++)
            {
                float a = this.angles[i];
                float b = i + 1 >= this.angles.Count ? this.angles[0] + 360f : this.angles[i + 1];
                float gap = b - a;
                if (gap > maxGap)
                {
                    maxGap = gap;
                    index = i;
                }
            }
            float start = this.angles[index];
            float end = index + 1 >= this.angles.Count ? this.angles[0] + 360f : this.angles[index + 1];
            this.angles.Add(Mathf.Repeat((end - start) * 0.5f + start, 360f));
            this.angles.Sort();
        }
    }
    // RVA: 0x354650 VA: 0x180354650 Slot: 5
    public override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
    {
        if (this.weaponBase == null)
        {
            var obj1 = this.weaponBase;
        }
        else
        {
            WeaponData weaponData1 = this.weaponBase.weaponData;
            if (weaponData1 != null)
            {
                if (unchecked((int)(weapon)) != unchecked((int)(this.weaponBase.weaponData.eWeapon)))
                {
                    return;
                }
                if (stat != EStat.Projectiles)
                {
                    return;
                }
                this.RefreshProjectiles(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x354640 VA: 0x180354640 Slot: 6
    public override void OnStatUpdate(EStat stat)
    {
        if (stat != EStat.Projectiles)
        {
            return;
        }
        this.RefreshProjectiles(); return;
    }
    // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 7
    public override float GetAuraRotationSpeed()
    {
        return 0f;
    }
    // RVA: 0x354590 VA: 0x180354590
    public GameObject GetNewProjectile()
    {
        if (this.projectilePrefab == null)
        {
            GameObject gameObject1 = this.projectilePrefab;
        }
        else
        {
            GameObject gameObject2 = this.projectilePrefab;
            Transform transform1 = this.projectilePrefab.transform;
            if (transform1 != null)
            {
                Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                return UnityEngine.Object.Instantiate<GameObject>(gameObject2, transform2);
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x354910 VA: 0x180354910
    public void RemoveProjectile(GameObject projectile)
    {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(projectile); return;
    }
    // RVA: 0x354960 VA: 0x180354960
    public CoolGhostsAttack() : base()
    {
        List<float> list11 = new List<float>();
        this.angles = list11;
        this.radius = 5.0f;
    }
}
