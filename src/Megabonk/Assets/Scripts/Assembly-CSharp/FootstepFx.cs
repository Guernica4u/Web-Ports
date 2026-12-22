// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4891

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class FootstepFx : MonoBehaviour
{
    public RandomSfx sfx; // 0x20
    public ParticleSystem ps; // 0x28
    [global::System.NonSerialized] public bool inited; // 0x30
    // RVA: 0x518C20 VA: 0x180518C20
    public void Awake()
    {
        if (this.inited)
        {
            return;
        }
        this.inited = true;
        RandomSfx randomSfx1 = this.sfx;
        DataManager dataManager1 = DataManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (dataManager1 != null)
            {
                CharacterData characterData1 = dataManager1.GetCharacterData(myPlayer1.character);
                if (characterData1 != null)
                {
                    if (randomSfx1 != null)
                    {
                        randomSfx1.sounds = characterData1.audioFootsteps;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x518CF0 VA: 0x180518CF0
    public void OnEnable()
    {
        object obj1;
        if (this.sfx == null)
        {
            obj1 = this.sfx;
        }
        else
        {
            this.sfx.Play(0f, 1.0f);
            if (this.ps == null)
            {
                obj1 = this.ps;
            }
            else
            {
                this.ps.Play(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public FootstepFx() : base()
    {
        {} return;
    }
}
