using System;
using System.Collections.Generic;
using UnityEngine;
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

// Hand-ported from the recovered bodies; lost constants and operands were read from the machine code.
namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives
{
    public static partial class ActiveAbilityFactory
    {
        public static ActiveAbility CreateAbility(EAbiltiyActive ability)
        {
            if (ability == EAbiltiyActive.Dash)
            {
                AbilityDash abilityDash = new AbilityDash();
                abilityDash.dashDuration = 0.2f;
                abilityDash.dashSpeed = 40f;
                return abilityDash;
            }
            return null;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra
{
    public partial class BullseyeMarker
    {
        public void Update()
        {
            if (MyTime.time > this.doneAtTime)
            {
                this.Cleanup();
                return;
            }
            Transform t = this.transform;
            t.position = this.markedEnemy.GetCenterPosition();

            // face the marker away from the camera, then spin it around its forward axis
            Vector3 direction = t.position - PlayerCamera.Instance.transform.position;
            Quaternion look = Quaternion.LookRotation(direction, Vector3.up);
            Quaternion spin = Quaternion.AngleAxis(Time.time * 90f, Vector3.forward);
            t.rotation = look * spin;
        }

        public void Cleanup()
        {
            if (!this.gameObject.activeInHierarchy) return;
            this.gameObject.SetActive(false);
            PoolManager.Instance.bullseyePool.Release(this.gameObject);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{
    public partial class WeaponPassiveBloodMagic
    {
        public void OnEnemyDied(Enemy enemy, DamageContainer dc)
        {
            if (dc == null) return;
            if (this.nextReadyTime > MyTime.time) return;
            if (dc.damageSource != WeaponPassiveBloodMagic.bloodMagicDamageSource) return;
            if (this.stackChance > MyRandom.random.NextDouble())
            {
                this.stacks++;
                this.nextReadyTime = MyTime.time + this.rollCooldown;
                StatInventory statInventory = MyPlayer.Instance.inventory.statInventory;
                StatModifier statModifier = new StatModifier();
                statModifier.modifyType = EStatModifyType.Flat;
                statModifier.stat = EStat.MaxHealth;
                statModifier.modification = (float)this.stacks;
                statInventory.ChangeMovingStat(WeaponPassiveBloodMagic.bloodMagicDamageSource, statModifier);
                MyStats.AddValue(EMyStat.bloodMagicProcs, 1f);
            }
        }
    }

    public partial class WeaponPassiveFactory
    {
        public static WeaponPassive GetWeaponPassive(WeaponBase weaponBase)
        {
            EWeapon eWeapon = weaponBase.weaponData.eWeapon;
            if (eWeapon == EWeapon.Dice) return new WeaponPassiveDice(weaponBase);
            if (eWeapon == EWeapon.BloodMagic) return new WeaponPassiveBloodMagic(weaponBase);
            return null;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
    public partial class UpgradeData
    {
        public List<StatModifier> GetUpgradeOffer(ERarity rarity, EWeapon eWeapon)
        {
            List<StatModifier> result = new List<StatModifier>();
            float multiplier = Rarity.GetMultiplier(rarity);
            List<StatModifier> pool = new List<StatModifier>(this.upgradeModifiers);

            // The original looks the equipped weapon up here but never uses the result;
            // kept so a missing dictionary entry behaves the same.
            if (MyPlayer.Instance.inventory.weaponInventory.weapons.ContainsKey(eWeapon))
            {
                _ = MyPlayer.Instance.inventory.weaponInventory.weapons[eWeapon];
            }

            int offerCount;
            if (rarity == ERarity.Common)
            {
                if (UnityEngine.Random.Range(0, 2) == (int)rarity) offerCount = Math.Min(pool.Count, 1) + 1;
                else offerCount = (int)rarity;
            }
            else
            {
                offerCount = Math.Min(pool.Count, 1) + 1;
            }

            // one extra offer per copy of the "+1 choice" item, capped by the pool size
            int extra = 0;
            while (true)
            {
                int amount = MyPlayer.Instance.inventory.itemInventory.items.ContainsKey((EItem)41)
                    ? MyPlayer.Instance.inventory.itemInventory.items[(EItem)41].amount
                    : 0;
                if (extra >= amount) break;
                if (offerCount >= pool.Count) break;
                offerCount++;
                extra++;
            }

            for (int i = 0; i < offerCount; i++)
            {
                int index = MyRandom.random.Next(0, pool.Count);
                StatModifier source = pool[index];
                StatModifier statModifier = new StatModifier();
                statModifier.stat = source.stat;
                statModifier.modification = (float)Math.Round(source.modification * multiplier, 2, MidpointRounding.ToEven);
                statModifier.modifyType = source.modifyType;
                result.Add(statModifier);
                pool.RemoveAt(index);
            }
            return result;
        }
    }
}

public partial class ScalingEntry
{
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
}

namespace Assets.Scripts.UI.InGame.Rewards
{
    public partial class EffectStat
    {
        public string GetDescription()
        {
            string color = MyColorUtility.GetStatTextColor(this.isPositiveEffect);
            if (this.effectType == EEncounterEffect.StatChange)
            {
                if (this.permanent)
                {
                    string text = StatUtility.GetUpgradeDescriptionStat(this.statModifier, color);
                    return text ?? "";
                }
                return string.Format("{0} for {1} seconds", StatUtility.GetUpgradeDescriptionStat(this.statModifier, color), this.duration);
            }

            if (this.effectType == EEncounterEffect.EGold)
            {
                if (0f > this.value)
                {
                    string text = StatUtility.EncapsulateNumber(this.value, color);
                    return string.Concat("Lose ", text, " gold");
                }
                Dictionary<string, string> dictionary = new Dictionary<string, string>();
                dictionary.Add("gold_icon", "<size=110%><sprite name=gold></size>");
                float value = this.GetValue();
                dictionary.Add("gold_amount", value.ToString() ?? "");

                TableReference tableReference = "Game_Ui";
                StringTable table = LocalizationSettings.StringDatabase.GetTable(tableReference);
                if (table != null)
                {
                    StringTableEntry entry = table.GetEntry("SHRINE_GREEDY_GOLD");
                    if (entry != null)
                    {
                        string localized = entry.GetLocalizedString(new object[] { dictionary });
                        if (localized != null) return localized;
                    }
                }
                return string.Concat("Missing localization for ", "Game_Ui", ".", "SHRINE_GREEDY_GOLD");
            }

            if (this.effectType == EEncounterEffect.EHealth)
            {
                float percent = this.value * 100f;
                string percentText = StatUtility.EncapsulateNumber(string.Concat(percent.ToString(), "%"), color);
                if (0f > this.value) return string.Concat("Lose ", percentText, " HP of max HP");
                return string.Concat("Heal ", percentText, " HP of max HP");
            }

            if (this.effectType == EEncounterEffect.StatChangeBalanceShrine)
            {
                if (this.statModifier == null) throw new NullReferenceException();
                EStat stat = this.statModifier.stat;
                string statName = stat.ToString();
                string text = string.Concat(new string[]
                {
                    "<link=\"", statName, "\"><color=", "#ffe88a", ">", EnumUtility.EnumToReadable(stat), "</color></link>"
                });
                if (this.statModifier.modification >= 1f)
                    return string.Concat("Double ", text, " <color=green>(+2.0x)</color>");
                return string.Concat("Halve ", text, " <color=red>(-0.5x)</color>");
            }

            return "No description defined u oh";
        }

        public float GetValue()
        {
            if (this.effectType == EEncounterEffect.EGold)
                return Mathf.Max((float)MoneyUtility.GetChestPrice() * this.value);
            return this.value;
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public partial class DamageSource
    {
        public Texture GetIcon()
        {
            if (Enum.TryParse(typeof(EWeapon), this.damageSource, true, out object weapon))
            {
                WeaponData weaponData = DataManager.Instance.GetWeapon((EWeapon)weapon);
                if (weaponData != null) return weaponData.GetIcon();
            }
            else if (Enum.TryParse(typeof(EItem), this.damageSource, true, out object item))
            {
                ItemData itemData = DataManager.Instance.GetItem((EItem)item);
                if (itemData != null) return itemData.GetIcon();
            }
            else if (Enum.TryParse(typeof(EDebuff), this.damageSource, true, out object debuff))
            {
                return IconManager.Instance.GetDebuffIcon((EDebuff)debuff);
            }
            else if (this.damageSource == "Thorns")
            {
                return IconManager.Instance.thornsIcon;
            }
            else if (this.damageSource == "Zap")
            {
                return IconManager.Instance.zapIcon;
            }
            else if (this.damageSource == "Shadowstep")
            {
                return IconManager.Instance.shadowStepIcon;
            }
            else if (this.damageSource == PassiveAbilityBullseye.damageSource)
            {
                return IconManager.Instance.bullseyeIcon;
            }
            else
            {
                return IconManager.Instance.questionMark;
            }
            throw new NullReferenceException();
        }
    }

    public static partial class RunStats
    {
        public static void AddValue(string stat, int value)
        {
            if (!RunStats.stats.TryGetValue(stat, out float num))
            {
                num = 0f;
                RunStats.stats.Add(stat, num);
            }
            num += value;
            RunStats.stats[stat] = num;
            Action<string, float> action = RunStats.A_StatChange;
            if (action != null) action(stat, num);
        }

        public static void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
        {
            if (!RunStats.damageSources.TryGetValue(dc.damageSource, out DamageSource damageSource))
            {
                damageSource = new DamageSource(dc.damageSource, MyTime.time);
                RunStats.damageSources.Add(dc.damageSource, damageSource);
            }
            damageSource.damage += dc.damage;
        }
    }
}
