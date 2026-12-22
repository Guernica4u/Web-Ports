using System.Collections.Generic;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4941

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class ScalingEntry : MonoBehaviour
{
    public TextMeshProUGUI t_text; // 0x20
    public RawImage parentSquare; // 0x28
    public RawImage timeSquare; // 0x30
    public RawImage stageSquare; // 0x38
    public RawImage finalSwarmSquare; // 0x40
    // RVA: 0x525B90 VA: 0x180525B90
    public void Set(string text, float timeM, float stageM, float finalM)
    {
        this.t_text.text = text;
        Vector2 sizeDelta = this.parentSquare.rectTransform.sizeDelta;
        float total = timeM + stageM + finalM;

        this.timeSquare.rectTransform.sizeDelta = new Vector2(sizeDelta.x * timeM / total, sizeDelta.y);
        this.stageSquare.rectTransform.sizeDelta = new Vector2(sizeDelta.x * stageM / total, sizeDelta.y);
        this.stageSquare.rectTransform.anchoredPosition = new Vector2(
            this.timeSquare.rectTransform.sizeDelta.x,
            this.stageSquare.rectTransform.anchoredPosition.y);
        this.finalSwarmSquare.rectTransform.sizeDelta = new Vector2(sizeDelta.x * finalM / total, sizeDelta.y);
        this.finalSwarmSquare.rectTransform.anchoredPosition = new Vector2(
            this.timeSquare.rectTransform.sizeDelta.x + this.stageSquare.rectTransform.sizeDelta.x,
            this.finalSwarmSquare.rectTransform.anchoredPosition.y);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ScalingEntry() : base()
    {
        {} return;
    }
}
