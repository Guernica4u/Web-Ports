using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4965

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MinimapArrow : MonoBehaviour
{
    public Transform target; // 0x20
    public MeshRenderer meshRenderer; // 0x28
    // RVA: 0x53D4F0 VA: 0x18053D4F0
    public void Update()
    {
        this.UpdateBossArrow(); return;
    }
    // RVA: 0x53CF70 VA: 0x18053CF70
    public void UpdateBossArrow()
    {
        Vector3 playerPos = VectorExtensions.XZVector(MyPlayer.Instance.transform.position);
        Vector3 targetPos = VectorExtensions.XZVector(this.target.position);
        float distance = (playerPos - targetPos).magnitude;

        if (!this.meshRenderer.enabled)
        {
            if (distance > MyPlayer.Instance.minimapCamera.orthographicSize * 0.95f)
            {
                this.meshRenderer.enabled = true;
            }
            return;
        }
        if (MyPlayer.Instance.minimapCamera.orthographicSize * 0.95f > distance)
        {
            this.meshRenderer.enabled = false;
            return;
        }

        Vector3 dir = VectorExtensions.XZVector(this.target.position - MyPlayer.Instance.transform.position);
        float angle = -Mathf.Atan2(dir.z, dir.x) * Mathf.Rad2Deg + 90f;
        this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, angle * Mathf.Deg2Rad, 0f));

        Vector3 cameraPos = MyPlayer.Instance.minimapCamera.transform.position;
        Vector3 normalized = dir.normalized;
        float orthoSize = MyPlayer.Instance.minimapCamera.orthographicSize;
        this.transform.position = cameraPos + normalized * orthoSize * 0.8f + Vector3.down * 20f;
    }
    // RVA: 0x53CF50 VA: 0x18053CF50
    public bool IsVisible()
    {
        if (this.meshRenderer == null)
        {
            throw new NullReferenceException();
        }
        return this.meshRenderer.enabled; /* tail */
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MinimapArrow() : base()
    {
        {} return;
    }
}
