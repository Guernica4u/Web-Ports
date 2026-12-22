using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4677

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class FlipAnimationFox : MonoBehaviour
{
    public Animator animator; // 0x20
    [global::System.NonSerialized] public bool isJumping; // 0x28
    public Transform flipTransform; // 0x30
    [global::System.NonSerialized] public float lastAnimationTime; // 0x38
    [global::System.NonSerialized] public int jumpCount; // 0x3c
    public GameObject[] defaultHandhelds; // 0x40
    public GameObject[] flippedHandhelds; // 0x48
    // RVA: 0x3556E0 VA: 0x1803556E0
    public void Update()
    {
        AnimatorStateInfo currentAnimatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(0);
        if (currentAnimatorStateInfo.IsName("Jump"))
        {
            float normalizedTime = currentAnimatorStateInfo.normalizedTime;
            if (!this.isJumping)
            {
                this.isJumping = true;
                this.OnJumpAnimationStart();
            }
            else if (this.lastAnimationTime > normalizedTime)
            {
                this.OnJumpAnimationFinishOrInterrupted();
                this.OnJumpAnimationStart();
            }
            this.lastAnimationTime = normalizedTime;
        }
        else if (this.isJumping)
        {
            this.isJumping = false;
            this.OnJumpAnimationFinishOrInterrupted();
        }
    }
    // RVA: 0x355600 VA: 0x180355600
    public void OnJumpAnimationStart()
    {
        float real1;
        int num1 = this.jumpCount;
        this.jumpCount = num1 + 1;
        if ((unchecked((sbyte)(num1 + 1)) & 1) == 0)
        {
            if (this.flipTransform != null)
            {
                real1 = (1f);
                Transform transform1 = this.flipTransform;
                this.flipTransform.localScale = new Vector3 { x = -1.0f, y = 1.0f, z = 1.0f };
                this.FlipHandhelds(true); return;
            }
        }
        else
        {
            if (this.flipTransform != null)
            {
                Vector3 vector31 = Vector3.one;
                real1 = vector31.z;
                Transform transform2 = this.flipTransform;
                float real2 = Vector3.one.x;
                float real3 = Vector3.one.y;
                Vector3 vector32 = Vector3.one;
                this.flipTransform.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                this.FlipHandhelds(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x355580 VA: 0x180355580
    public void OnJumpAnimationFinishOrInterrupted()
    {
        if (this.flipTransform == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = Vector3.one;
        float real1 = vector31.z;
        Transform transform1 = this.flipTransform;
        float real2 = Vector3.one.x;
        float real3 = Vector3.one.y;
        Vector3 vector32 = Vector3.one;
        this.flipTransform.localScale = new Vector3 { x = real2, y = real3, z = real1 };
        this.FlipHandhelds(false); return;
    }
    // RVA: 0x3554E0 VA: 0x1803554E0
    public void FlipHandhelds(bool flip)
    {
        if (this.defaultHandhelds != null)
        {
            goto L_180355579;
        }
        GameObject[] gameObjectArray1 = this.defaultHandhelds;
        L_180355578:
        throw new NullReferenceException();
        L_180355579:
        int num1 = 0;
        GameObject[] gameObjectArray2 = this.defaultHandhelds;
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
            gameObject1.SetActive(!(flip));
            num1 += 1;
        }
        if (this.flippedHandhelds == null)
        {
            throw new NullReferenceException();
        }
        int num2 = 0;
        GameObject[] gameObjectArray3 = this.flippedHandhelds;
        while (!(num2 >= gameObjectArray3.Length))
        {
            if (unchecked((uint)(num2)) >= unchecked((uint)(gameObjectArray3.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject2 = gameObjectArray3[unchecked((long)(int)(num2))];
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(flip);
            num2 += 1;
        }
        return;
        L_180355572:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public FlipAnimationFox() : base()
    {
        {} return;
    }
}
