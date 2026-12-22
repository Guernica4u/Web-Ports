using System.Collections.Generic;
using UnityEngine.Pool;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5065

using Actors.Enemies;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class EnemyDisplay : MonoBehaviour
{
    public AnimatedMesh animatedMesh; // 0x20
    public MeshRenderer meshRenderer; // 0x28
    public Camera camera; // 0x30
    public LayerMask layerMask; // 0x38
    [global::System.NonSerialized] public float cameraDistance; // 0x3c
    // RVA: 0x565DE0 VA: 0x180565DE0
    public void Awake()
    {
        Action<EEnemy> action11 = MyButtonLog.A_EnemySelected;
        Action<EEnemy> action12 = new Action<EEnemy>(this.SetEnemy);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<EEnemy> action13 = delegate1 as Action<EEnemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonLog.A_EnemySelected = action13;
            Action<EEnemy> action14 = delegate1 as Action<EEnemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonLog.A_EnemySelected = null;
        }
    }
    // RVA: 0x566190 VA: 0x180566190
    public void OnDestroy()
    {
        Action<EEnemy> action11 = MyButtonLog.A_EnemySelected;
        Action<EEnemy> action12 = new Action<EEnemy>(this.SetEnemy);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<EEnemy> action13 = delegate1 as Action<EEnemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonLog.A_EnemySelected = action13;
            Action<EEnemy> action14 = delegate1 as Action<EEnemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonLog.A_EnemySelected = null;
        }
    }
    // RVA: 0x5662C0 VA: 0x1805662C0
    public void SetEnemy(EEnemy eEnemy)
    {
        if (DataManager.Instance != null)
        {
            goto L_180566413;
        }
        var obj3 = DataManager.Instance;
        L_180566412:
        throw new NullReferenceException();
        L_180566413:
        EnemyData enemyData1 = DataManager.Instance.GetEnemyData(eEnemy);
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (enemyData1 == null);
        if (this.animatedMesh == null)
        {
            throw new NullReferenceException();
        }
        if (flag1)
        {
            GameObject gameObject1 = this.animatedMesh.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
        }
        else
        {
            GameObject gameObject2 = this.animatedMesh.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(true);
            if (enemyData1 == null)
            {
                throw new NullReferenceException();
            }
            if (this.animatedMesh == null)
            {
                throw new NullReferenceException();
            }
            this.animatedMesh.SetAnimation(enemyData1.animation);
            if (this.meshRenderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.meshRenderer)).material = (Material)(object)(enemyData1.material);
        }
        this.EncapsulateEnemyRenderer();
        if (this.animatedMesh == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject3 = this.animatedMesh.gameObject;
        int num1 = LayerMask.NameToLayer("UiCamera");
        if (gameObject3 == null)
        {
            throw new NullReferenceException();
        }
        gameObject3.layer = num1; return;
    }
    // RVA: 0x565F10 VA: 0x180565F10
    public void EncapsulateEnemyRenderer()
    {
        Bounds bounds = this.meshRenderer.bounds;
        float largest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        float distance = largest * this.cameraDistance / (Mathf.Tan(this.camera.fieldOfView * 0.008726646f) * 2f) + largest * 0.5f;
        this.camera.transform.position = bounds.center - this.camera.transform.forward * distance;
    }
    // RVA: 0x52FB00 VA: 0x18052FB00
    public EnemyDisplay() : base()
    {
        this.cameraDistance = 1.0f;
        {} return;
    }
}
