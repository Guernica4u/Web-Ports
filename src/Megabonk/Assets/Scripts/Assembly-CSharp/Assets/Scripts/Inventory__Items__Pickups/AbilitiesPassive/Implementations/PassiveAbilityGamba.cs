// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5705

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Rewards;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityGamba : PassiveAbility
    {
        [global::System.NonSerialized] public float upgradeMultiplier; // 0x18
        [global::System.NonSerialized] public float minMultiplier; // 0x1c
        [global::System.NonSerialized] public float maxMultiplier; // 0x20
        [global::System.NonSerialized] public int currentLevel; // 0x24
        // RVA: 0x479680 VA: 0x180479680 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void Tick()
        {
        }
        // RVA: 0x4797D0 VA: 0x1804797D0
        public void OnLevelup(int level)
        {
            if (this.currentLevel >= level)
            {
                return;
            }
            float real1 = 1.5f;
            float real2 = 1.0f;
            float real3 = 50.0f;
            while (true)
            {
                float real8;
                object obj19;
                float real4 = this.minMultiplier;
                float real5 = Mathf.Pow((float)(this.currentLevel) / real3, real1);
                float real6 = real2 / (real5 + real2) * this.upgradeMultiplier;
                float real7;
                if ((real4 > real6) == true)
                {
                    real7 = real4;
                }
                else if (((real6) > (this.maxMultiplier)) == false)
                {
                    real8 = this.maxMultiplier;
                    real7 = real6;
                }
                else
                {
                    real8 = this.maxMultiplier;
                    real7 = this.maxMultiplier;
                }
                RuntimeHelpers.RunClassConstructor(typeof(EncounterUtility).TypeHandle);
                List<EncounterOffer> list11 = EncounterUtility.GetRandomStatOffers(1, false, false);
                if (list11 == null)
                {
                    throw new NullReferenceException();
                }
                EncounterOffer encounterOffer1 = list11[0];
                if (encounterOffer1 == null)
                {
                    throw new NullReferenceException();
                }
                if (encounterOffer1.effects == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(encounterOffer1.effects.Length)) <= 0)
                {
                    break;
                }
                EffectStat effectStat1 = encounterOffer1.effects[0x0];
                if (effectStat1 == null)
                {
                    throw new NullReferenceException();
                }
                if (effectStat1.statModifier == null)
                {
                    throw new NullReferenceException();
                }
                StatModifier statModifier2 = effectStat1.statModifier;
                float real9 = StatUtility.GetRarityValue(effectStat1.statModifier.modification, ERarity.Common, 3);
                statModifier2.modification = real9 * real7;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer1.inventory == null)
                {
                    throw new NullReferenceException();
                }
                StatInventory statInventory1 = myPlayer1.inventory.statInventory;
                if (statInventory1 == null)
                {
                    throw new NullReferenceException();
                }
                statInventory1.ChangeStat(statModifier2, true, 0f, false);
                if (UiManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
                if (scoreUi1 == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = scoreUi1.GetQueueCount();
                if (!(num2 >= 10))
                {
                    if (UiManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    ScoreUi scoreUi2 = UiManager.Instance.scoreUi;
                    if (scoreUi2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    scoreUi2.AddScore(statModifier2, true, true, real2);
                }
                int num3 = this.currentLevel;
                this.currentLevel = num3 + 1;
                if (!(num3 + 1 < level))
                {
                    return;
                }
            }
            throw new IndexOutOfRangeException();
            L_180479a7f:
            throw new NullReferenceException();
        }
        // RVA: 0x479500 VA: 0x180479500 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x479670 VA: 0x180479670 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(15));
        }
        // RVA: 0x479650 VA: 0x180479650 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            if (localizedString == null)
            {
                throw new NullReferenceException();
            }
            return localizedString.GetLocalizedString(); /* tail */
        }
        // RVA: 0x479A90 VA: 0x180479A90
        public PassiveAbilityGamba() : base()
        {
            this.upgradeMultiplier = 0.75f;
            this.minMultiplier = 0.06f;
            this.maxMultiplier = 1.0f;
        }
    }
}
