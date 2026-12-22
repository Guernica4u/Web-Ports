using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5225

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class CameraFollowBean : MonoBehaviour
{
    public Transform target; // 0x20
    public Rigidbody[] rbs; // 0x28
    public float speed; // 0x30
    public float rotationSpeed; // 0x34
    public Camera camera; // 0x38
    [global::System.NonSerialized] public bool falling; // 0x40
    [global::System.NonSerialized] public float upOffset; // 0x44
    [global::System.NonSerialized] public float rightOffset; // 0x48
    public Animator animator; // 0x50
    public float force; // 0x58
    public float rotationForce; // 0x5c
    public GameObject animation; // 0x60
    public GameObject ragdoll; // 0x68
    // RVA: 0x37F970 VA: 0x18037F970
    public void Update()
    {
        if (this.falling)
        {
            this.upOffset = Mathf.Lerp(this.upOffset, 10f, Time.deltaTime * 0.35f);
            this.rightOffset = Mathf.Lerp(this.rightOffset, 0f, Time.deltaTime * 0.2f);
            Camera camera = this.camera;
            camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 90f, Time.deltaTime * 0.5f);
        }
        Vector3 vector = Vector3.up * this.upOffset + Vector3.right * this.rightOffset;
        Transform transform = this.transform;
        Vector3 position = transform.position;
        Vector3 position2 = this.target.position;
        float num = Mathf.Clamp01(Time.time * this.speed);
        transform.position = Vector3.Lerp(position, vector + position2, num);
        Quaternion rotation = this.transform.rotation;
        Vector3 forward = this.target.position - this.transform.position;
        Quaternion quaternion = Quaternion.LookRotation(forward);
        this.transform.rotation = Quaternion.Lerp(rotation, quaternion, Time.deltaTime * this.rotationSpeed);
    }
    // RVA: 0x37FD80 VA: 0x18037FD80
    public CameraFollowBean() : base()
    {
        this.speed = 2.0f;
        this.rotationSpeed = 2.0f;
        this.upOffset = 2.0f;
        this.rightOffset = 14.0f;
        this.force = 200.0f;
        this.rotationForce = 200.0f;
        {} return;
    }
}
