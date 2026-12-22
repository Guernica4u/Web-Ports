using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4897

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class SlideEffect : MonoBehaviour
{
    public PlayerMovement playerMovement; // 0x20
    public GameObject parent; // 0x28
    public GameObject dirtParticles; // 0x30
    [global::System.NonSerialized] public float minSpeed; // 0x38
    // RVA: 0x527930 VA: 0x180527930
    public void Awake()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        global::WebPort.Raw.SetParent(transform1, null); return;
    }
    // RVA: 0x527960 VA: 0x180527960
    public void Update()
    {
        if (MyPlayer.Instance.playerMovement.rb == null)
        {
            this.gameObject.SetActive(false);
            return;
        }
        if (MyPlayer.Instance.character == ECharacter.TonyMcZoom)
        {
            this.gameObject.SetActive(false);
            return;
        }
        float speed = this.playerMovement.GetSpeed();
        if (!this.playerMovement.IsSliding() || this.minSpeed > speed)
        {
            if (this.parent.activeInHierarchy) this.parent.SetActive(false);
            return;
        }
        if (!this.parent.activeInHierarchy) this.parent.SetActive(true);
        this.transform.position = this.playerMovement.GetRbFeetPosition() + this.playerMovement.rb.velocity.normalized * 0.8f;
        this.transform.rotation = Quaternion.LookRotation(this.playerMovement.rb.velocity.normalized);
        if (this.playerMovement.grounded)
        {
            if (!this.dirtParticles.activeInHierarchy) this.dirtParticles.SetActive(true);
        }
        else if (this.dirtParticles.activeInHierarchy)
        {
            this.dirtParticles.SetActive(false);
        }
    }
    // RVA: 0x527D20 VA: 0x180527D20
    public SlideEffect() : base()
    {
        this.minSpeed = 8.0f;
        {} return;
    }
}
