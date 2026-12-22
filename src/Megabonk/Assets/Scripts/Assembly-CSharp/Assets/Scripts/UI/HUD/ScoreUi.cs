using System.Linq;
using TMPro;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5442

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.UI.HUD
{

    public partial class ScoreUi : MonoBehaviour
    {
        public RandomSfx scoreSound; // 0x20
        public RandomSfx negativeSound; // 0x28
        [global::System.NonSerialized] public bool moveDesc; // 0x30
        [global::System.NonSerialized] public Queue<ScoreContainer> scoreQueue; // 0x38
        [global::System.NonSerialized] public List<ScoreUiPrefab> prefabs; // 0x40
        public GameObject prefab; // 0x48
        [global::System.NonSerialized] public bool isActive; // 0x50
        [global::System.NonSerialized] public float readyTime; // 0x54
        // RVA: 0x3EAF70 VA: 0x1803EAF70
        public void AddScore(string description, string header, bool isPositive = true, bool useSfx = true, float sizeMultiplier = 1.0f)
        {
            this.scoreQueue.Enqueue(new ScoreContainer(header: header, description: description, isPositive: isPositive, useSfx: useSfx, sizeMultiplier: sizeMultiplier));
            if (MyTime.time >= this.readyTime) this.readyTime = Time.deltaTime + MyTime.time;
        }
        // RVA: 0x3EB0D0 VA: 0x1803EB0D0
        public void AddScore(StatModifier statModifier, bool isPositive, bool useSfx = true, float sizeMultiplier = 1.0f)
        {
            string value = StatUtility.EncapsulateNumber(StatUtility.GetModificationString(statModifier, true), MyColorUtility.GetStatTextColor(isPositive));
            string stat = EnumUtility.EnumToReadable(statModifier.stat) ?? "";
            if (!isPositive) stat = "<color=#" + MyColorUtility.ColorToHex(new Color(1f, 0.9f, 0.9f, 1f)) + ">" + stat;
            this.AddScore(value ?? "", stat, isPositive, useSfx, sizeMultiplier);
        }
        // RVA: 0x3EB5F0 VA: 0x1803EB5F0
        public void Update() { if (MyTime.time >= this.readyTime && this.scoreQueue.Count > 0) this.SetScore(); }
        // RVA: 0x3EB270 VA: 0x1803EB270
        public void SetScore()
        {
            this.readyTime = MyTime.time + 0.5f;
            ScoreContainer s = this.scoreQueue.Dequeue();
            if (s.useSfx) (s.isPositive ? this.scoreSound : this.negativeSound).Play(0f, 1f);
            ScoreUiPrefab ui = this.prefabs.FirstOrDefault(p => !p.gameObject.activeInHierarchy);
            if (ui == null)
            {
                ui = UnityEngine.Object.Instantiate(this.prefab, this.prefab.transform.parent).GetComponent<ScoreUiPrefab>();
                this.prefabs.Add(ui);
            }
            ui.SetScore(s.description, s.header, s.sizeMultiplier);
        }
        // RVA: 0x3EB230 VA: 0x1803EB230
        public int GetQueueCount() => this.scoreQueue.Count;
        // RVA: 0x3EB680 VA: 0x1803EB680
        public ScoreUi() : base()
        {
            Queue<ScoreContainer> queue11 = new Queue<ScoreContainer>();
            this.scoreQueue = queue11;
            List<ScoreUiPrefab> list11 = new List<ScoreUiPrefab>();
            this.prefabs = list11;
            {} return;
        }
    }
}
