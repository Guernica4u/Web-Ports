using System.Collections.Generic;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4899

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ReturnToPool : MonoBehaviour
{
    [global::System.NonSerialized] public float timeout; // 0x20
    [global::System.NonSerialized] public float returnTime; // 0x24
    public ObjectPool<GameObject> pool; // 0x28
    // RVA: 0x522770 VA: 0x180522770
    public void SetTime(float timeout, ObjectPool<GameObject> pool)
    {
        this.timeout = timeout;
        this.pool = pool;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(true);
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.returnTime = timeout + MyTime.time;
    }
    // RVA: 0x522710 VA: 0x180522710
    public void OnEnable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.returnTime = MyTime.time + this.timeout;
    }
    // RVA: 0x522820 VA: 0x180522820
    public void Update()
    {
        if (MyTime.time < this.returnTime) return;
        this.gameObject.SetActive(false);
        this.pool.Release(this.gameObject);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ReturnToPool() : base()
    {
        {} return;
    }
}
