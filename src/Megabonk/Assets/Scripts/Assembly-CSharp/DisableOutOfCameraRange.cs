using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4659

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DisableOutOfCameraRange : MonoBehaviour
{
    [global::System.NonSerialized] public float repeatTime; // 0x20
    public float range; // 0x24
    [global::System.NonSerialized] public float sqrRange; // 0x28
    [global::System.NonSerialized] public bool isVisible; // 0x2c
    public bool useXZVector; // 0x2d
    public GameObject[] objectsToUse; // 0x30
    // RVA: 0x354D50 VA: 0x180354D50
    public void Start()
    {
        this.isVisible = false;
        if (this.objectsToUse != null)
        {
            goto L_180354e0c;
        }
        GameObject[] gameObjectArray1 = this.objectsToUse;
        L_180354e05:
        throw new NullReferenceException();
        L_180354e0c:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.objectsToUse;
        while (!(num1 >= gameObjectArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray2[unchecked((long)(int)(num1))];
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            num1 += 1;
        }
        this.sqrRange = this.range * this.range;
        float real1 = UnityEngine.Random.Range(0f, this.repeatTime);
        this.InvokeRepeating("SlowUpdate", real1, this.repeatTime);
        return;
        L_180354e0b:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x354D40 VA: 0x180354D40
    public void SlowUpdate()
    {
        this.CheckVisibility(); return;
    }
    // RVA: 0x354A30 VA: 0x180354A30
    public void CheckVisibility()
    {
        Vector3 position = MyPlayer.Instance.transform.position;
        Vector3 position2 = this.transform.position;
        if (this.useXZVector)
        {
            position = VectorExtensions.XZVector(position);
            position2 = VectorExtensions.XZVector(position2);
        }
        Vector3 vector = position - position2;
        float num = vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
        if (!this.isVisible)
        {
            if (this.sqrRange > num) this.Show();
            return;
        }
        if (num > this.sqrRange) this.Hide();
    }
    // RVA: 0x354C80 VA: 0x180354C80
    public void Hide()
    {
        this.isVisible = false;
        if (this.objectsToUse != null)
        {
            goto L_180354cd9;
        }
        GameObject[] gameObjectArray1 = this.objectsToUse;
        L_180354cd8:
        throw new NullReferenceException();
        L_180354cd9:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.objectsToUse;
        while (!(num1 >= gameObjectArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray2[unchecked((long)(int)(num1))];
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            num1 += 1;
        }
        return;
        L_180354cd2:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x354CE0 VA: 0x180354CE0
    public void Show()
    {
        this.isVisible = true;
        if (this.objectsToUse != null)
        {
            goto L_180354d39;
        }
        GameObject[] gameObjectArray1 = this.objectsToUse;
        L_180354d38:
        throw new NullReferenceException();
        L_180354d39:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.objectsToUse;
        while (!(num1 >= gameObjectArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray2[unchecked((long)(int)(num1))];
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(true);
            num1 += 1;
        }
        return;
        L_180354d32:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x354E20 VA: 0x180354E20
    public DisableOutOfCameraRange() : base()
    {
        this.repeatTime = 0.5f;
        this.range = 50.0f;
        {} return;
    }
}
