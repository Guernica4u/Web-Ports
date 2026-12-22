// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4753

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DungeonSnekSpawner : MonoBehaviour
{
    public GameObject snek; // 0x20
    public GameObject chest; // 0x28
    // RVA: 0x4C4410 VA: 0x1804C4410
    public void Start()
    {
        GameObject gameObject1;
        object obj4;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        bool flag1 = MyAchievements.IsAchievementDone("a_snek");
        RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
        if (!RsgController.isCurrentMapRandomSeed)
        {
            if (this.snek == null)
            {
                gameObject1 = this.snek;
            }
            else
            {
                this.snek.SetActive(false);
                if (this.chest == null)
                {
                    obj4 = this.chest;
                }
                else
                {
                    this.chest.SetActive(true); return;
                }
            }
        }
        else
        {
            if (!(flag1))
            {
                if (this.snek == null)
                {
                    gameObject1 = this.snek;
                }
                else
                {
                    this.snek.SetActive(true);
                    if (this.chest == null)
                    {
                        obj4 = this.chest;
                    }
                    else
                    {
                        this.chest.SetActive(false); return;
                    }
                }
            }
            else
            {
                if (this.snek == null)
                {
                    gameObject1 = this.snek;
                }
                else
                {
                    this.snek.SetActive(false);
                    if (this.chest == null)
                    {
                        obj4 = this.chest;
                    }
                    else
                    {
                        this.chest.SetActive(true); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DungeonSnekSpawner() : base()
    {
        {} return;
    }
}
