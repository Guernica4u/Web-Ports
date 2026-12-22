using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5183

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ZapBar : MonoBehaviour
{
    public GameObject zapIcon; // 0x20
    public GameObject zapBar; // 0x28
    public Transform barFill; // 0x30
    [global::System.NonSerialized] public PassiveAbilityZooma zapAbility; // 0x38
    // RVA: 0x39EEB0 VA: 0x18039EEB0
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
            }
            else
            {
                if (!(myPlayer1.inventory.HasPassive(EPassive.Zap)))
                {
                    return;
                }
                if (this.zapIcon == null)
                {
                    obj2 = this.zapIcon;
                }
                else
                {
                    this.zapIcon.SetActive(true);
                    if (this.zapBar == null)
                    {
                        obj2 = this.zapBar;
                    }
                    else
                    {
                        this.zapBar.SetActive(true); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x39ED20 VA: 0x18039ED20
    public void FixedUpdate()
    {
        if (this.zapAbility != null)
        {
            this.barFill.transform.localScale = new Vector3(this.zapAbility.accumulatedCharge, 1f, 1f);
            return;
        }
        PassiveAbility passiveAbility = MyPlayer.Instance.inventory.passiveAbility;
        if (passiveAbility == null)
        {
            this.zapAbility = null;
            return;
        }
        this.zapAbility = passiveAbility as PassiveAbilityZooma;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ZapBar() : base()
    {
        {} return;
    }
}
