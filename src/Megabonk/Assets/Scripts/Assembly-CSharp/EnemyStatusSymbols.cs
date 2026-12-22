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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4992

using System;
using System.Collections.Generic;
using UnityEngine;

using static __SharedBodyStubs;

public partial class EnemyStatusSymbols : MonoBehaviour
{
    public GameObject elite; // 0x20
    public GameObject boss; // 0x28
    public GameObject challenge; // 0x30
    public GameObject bossMinimapIcon; // 0x38
    public float size; // 0x40
    public float padding; // 0x44
    // RVA: 0x533700 VA: 0x180533700
    public void Set(bool isElite, bool isBoss, bool isChallenge)
    {
        this.elite.SetActive(isElite);
        this.boss.SetActive(isBoss);
        this.challenge.SetActive(isChallenge);
        this.bossMinimapIcon.SetActive(isBoss);
        List<Transform> list = new List<Transform>();
        if (isElite) list.Add(this.elite.transform);
        if (isBoss) list.Add(this.boss.transform);
        if (isChallenge) list.Add(this.challenge.transform);
        float step = this.padding + this.size;
        for (int i = 0; i < list.Count; i++)
        {
            list[i].localPosition = new Vector3(((float)i - (float)(list.Count - 1) * 0.5f) * step, 0f, 0f);
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public EnemyStatusSymbols() : base()
    {
        {} return;
    }
}
