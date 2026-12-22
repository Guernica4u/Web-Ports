using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5433

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.UI.InGame.Rewards
{

    [Serializable]
    public partial class EncounterOffer
    {
        public ERarity rarity; // 0x10
        public EffectStat[] effects; // 0x18
        // RVA: 0x3DF5B0 VA: 0x1803DF5B0
        public string GetEffectsDescription()
        {
            if (this.effects != null)
            {
                goto L_1803df6ef;
            }
            var obj5 = this.effects;
            L_1803df6e8:
            throw new NullReferenceException();
            L_1803df6ef:
            if (!(unchecked((uint)(this.effects.Length)) <= 0))
            {
                goto L_1803df6f1;
            }
            var obj6 = this.effects;
            L_1803df6ee:
            throw new IndexOutOfRangeException();
            L_1803df6f1:
            EffectStat effectStat1 = this.effects[0x0];
            if (effectStat1 == null)
            {
                throw new NullReferenceException();
            }
            string obj9;
            if (effectStat1.effectType != EEncounterEffect.StatChangeBalanceShrine)
            {
                var obj8 = this.effects;
                obj9 = "";
            }
            else
            {
                string text1 = LocalizationUtility.GetLocalizedString("Game_Ui", "BALANCE_SHRINE_TEXT");
                string text2 = string.Concat(text1, "\n\n");
                obj9 = text2;
            }
            if (this.effects == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            EffectStat[] effectStatArray1 = this.effects;
            int num2 = 1;
            string text3 = obj9;
            while (!(num1 >= effectStatArray1.Length))
            {
                string text5;
                if (unchecked((uint)(num1)) >= unchecked((uint)(effectStatArray1.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                long num3 = unchecked((long)(int)(num1));
                EffectStat effectStat2 = effectStatArray1[num3];
                if (effectStat2 == null)
                {
                    throw new NullReferenceException();
                }
                string obj18;
                if (unchecked((sbyte)(num2)) != 0)
                {
                    string text4 = effectStat2.GetDescription();
                    text5 = "\n";
                    obj18 = text4;
                }
                else
                {
                    string text6 = effectStat2.GetDescription();
                    text5 = text6;
                    obj18 = "\n";
                }
                string text7 = string.Concat(text3, obj18, text5);
                num1 += 1;
                num2 = 0;
                text3 = text7;
            }
            return text3;
        }
        // RVA: 0x3DF050 VA: 0x1803DF050
        public void ApplyEffects(bool showInScoreUi = true)
        {
            if (this.effects != null)
            {
                goto L_1803df28f;
            }
            EffectStat[] effectStatArray1 = this.effects;
            L_1803df28e:
            throw new NullReferenceException();
            L_1803df28f:
            int num1 = 0;
            EffectStat[] effectStatArray2 = this.effects;
            float real1 = 1.0f;
            while (!(num1 >= effectStatArray2.Length))
            {
                if (unchecked((uint)(num1)) >= unchecked((uint)(effectStatArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                long num2 = unchecked((long)(int)(num1));
                EffectStat effectStat1 = effectStatArray2[num2];
                if (effectStat1 == null)
                {
                    throw new NullReferenceException();
                }
                effectStat1.ApplyEffect();
                if (unchecked((int)(effectStat1.effectType)) != 0)
                {
                    goto L_1803df291;
                }
                if (effectStat1.statModifier == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = EnumUtility.EnumToReadable(effectStat1.statModifier.stat);
                string text2 = ((text1 != null) ? text1 : "");
                L_1803df14d:
                bool flag1 = effectStat1.isPositiveEffect;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                string text3 = MyColorUtility.GetStatTextColor(flag1);
                string obj22;
                if (unchecked((int)(effectStat1.effectType)) == 0)
                {
                    string text4 = StatUtility.GetModificationString(effectStat1.statModifier, true);
                    string text5 = StatUtility.EncapsulateNumber(text4, text3);
                    obj22 = ((text5 != null) ? text5 : "");
                }
                else
                {
                    obj22 = "";
                }
                if (obj22 == "")
                {
                    goto L_1803df293;
                }
                L_1803df211:
                if (!(showInScoreUi))
                {
                    num1 += 1;
                }
                else
                {
                    object obj23;
                    if (UiManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
                    if (scoreUi1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    scoreUi1.AddScore(text2, obj22, true, true, real1);
                    num1 += 1;
                }
                goto L_1803df294;
                L_1803df293:
                if (text2 == "")
                {
                    num1 += 1;
                }
                else
                {
                    goto L_1803df211;
                }
                L_1803df294:
                goto L_1803df292;
                L_1803df291:
                text2 = "";
                goto L_1803df14d;
                L_1803df292: ;
            }
            return;
            L_1803df288:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3DF2A0 VA: 0x1803DF2A0
        public bool CanAccept(out string reason)
        {
            reason = "";
            bool ok = true;
            foreach (EffectStat e in this.effects)
            {
                if (e.value >= 0f) continue;
                if (e.effectType == EEncounterEffect.EHealth)
                {
                    PlayerHealth h = MyPlayer.Instance.inventory.playerHealth;
                    if (h.hp > h.maxHp * Mathf.Abs(e.value)) continue;
                    reason = "Not enough HP";
                    ok = false;
                }
                else if (e.effectType == EEncounterEffect.EGold && MyPlayer.Instance.inventory.__field_gold < -e.value)
                {
                    reason = "Not enough gold";
                    ok = false;
                }
            }
            return ok;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public EncounterOffer() : base()
        {
        }
    }
}
