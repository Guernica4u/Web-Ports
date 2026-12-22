using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Pickups;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4714

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Borgar : MonoBehaviour
{
    [global::System.NonSerialized] public int flatHeal; // 0x20
    [global::System.NonSerialized] public float ratioHeal; // 0x24
    [global::System.NonSerialized] public float timeoutAtTime; // 0x28
    [global::System.NonSerialized] public float timeoutTime; // 0x2c
    // RVA: 0x48AEF0 VA: 0x18048AEF0
    public void Set(int flatHeal, float ratioHeal)
    {
        this.ratioHeal = ratioHeal;
        this.flatHeal = flatHeal;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.timeoutAtTime = MyTime.time + this.timeoutTime;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void FixedUpdate()
    {
    }
    // RVA: 0x48AC10 VA: 0x18048AC10
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
        int maxHp = playerHealth.GetCombinedMaxHp();
        float healAmount = Mathf.Max((float)this.flatHeal, (float)maxHp * this.ratioHeal);
        playerHealth.Heal((float)(int)healAmount, true);
        this.DestroyBorgar();
        GameObject go = PoolManager.Instance.eatPool.Get();
        if (go != null)
        {
            go.transform.position = this.transform.position;
            go.SetActive(true);
        }
    }
    // RVA: 0x48AF70 VA: 0x18048AF70
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) > (this.timeoutAtTime)) == false)
        {
            return;
        }
        this.DestroyBorgar(); return;
    }
    // RVA: 0x48AB30 VA: 0x18048AB30
    public void DestroyBorgar()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            if (!(gameObject1.activeInHierarchy))
            {
                return;
            }
            GameObject gameObject2 = this.gameObject;
            if (gameObject2 != null)
            {
                gameObject2.SetActive(false);
                RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                PoolManager poolManager1 = PoolManager.Instance;
                if (poolManager1 != null)
                {
                    ObjectPool<GameObject> objectPool11 = poolManager1.borgorPool;
                    GameObject gameObject3 = this.gameObject;
                    if (objectPool11 != null)
                    {
                        object obj8 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject3));
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48AFE0 VA: 0x18048AFE0
    public Borgar() : base()
    {
        this.timeoutTime = 30.0f;
        {} return;
    }
}
