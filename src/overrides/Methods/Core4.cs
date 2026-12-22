using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Utility;

// Hand-ported: enemy scaling, spawning cards, gold, items, targeting and status effects.
namespace Assets.Scripts.Game.Combat
{
    public static partial class CombatScaling
    {
        private static float Base(float perMinute) => PlayerStats.GetStat(EStat.EnemyScalingMultiplier) * (perMinute * (MyTime.difficultyTimer / 60f));

        public static float GetStageDamageMultiplier()
        {
            int i = MapController.index;
            return i == 0 ? 0f : i == 1 ? 2f : i == 2 ? 4f : Mathf.Pow(20f, i) - 1f;
        }

        public static float GetStageHpMultiplier()
        {
            int i = MapController.index;
            float d = PlayerStats.GetStat(EStat.Difficulty) * 0.45f + 1f;
            return i == 0 ? 0f : i == 1 ? d * 27f : i == 2 ? d * 145f : Mathf.Pow(20f, i) - 1f;
        }

        public static float GetStageSpeedMultiplier()
        {
            int i = MapController.index;
            return i == 0 ? 0f : i == 1 ? 0.18f : i == 2 ? 0.46f : Mathf.Pow(5f, i) - 1f;
        }

        public static float GetDamageMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = Base(CombatScaling.damageMultiplicationPerMinute);
            swarmAddition = Mathf.Pow(2f, MyTime.finalSwarmTimer / 60f) - 1f;
            stageAddition = GetStageDamageMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }

        public static float GetHpMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = Base(CombatScaling.hpMultiplicationPerMinute);
            swarmAddition = Mathf.Pow(4f, MyTime.finalSwarmTimer / 60f) - 1f;
            stageAddition = GetStageHpMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }

        public static float GetSpeedMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = Base(CombatScaling.speedMultiplicationPerMinute);
            swarmAddition = Mathf.Clamp(CombatScaling.GetFinalSwarmMultiplier() * 0.5f, 0f, 20f);
            stageAddition = GetStageSpeedMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }
    }
}

namespace Assets.Scripts.Game.Spawning.New
{
    public partial class BaseSummoner
    {
        public virtual List<EnemyCard> GenerateCards(List<EEnemy> enemies)
        {
            var cards = new List<EnemyCard>();
            foreach (EEnemy e in enemies)
            {
                EnemyData d = DataManager.Instance.GetEnemyData(e);
                cards.Add(new EnemyCard(d, false));
                cards.Add(new EnemyCard(d, true));
            }
            cards.Sort((a, b) => a.cost.CompareTo(b.cost));
            return cards;
        }

        public EnemyCard GetRandomCard(bool useWeights)
        {
            var can = new List<EnemyCard>();
            foreach (EnemyCard c in this.isWaveMode ? this.waveModeCards : this.cards) if (this.credits >= c.cost) can.Add(c);
            if (can.Count == 0) return null;
            if (!useWeights) return can.OrderByDescending(c => c.cost).FirstOrDefault();
            float roll = (float)MyRandom.random.NextDouble() * can.Sum(c => c.weight), acc = 0f;
            foreach (EnemyCard c in can) { acc += c.weight; if (acc > roll) return c; }
            return null;
        }
    }

    public partial class SummonerController
    {
        public void Cleanup()
        {
            InteractableBossSpawner.A_BossDefeated -= this.OnBossDied;
            foreach (BaseSummoner s in this.summoners.ToArray()) { this.summoners.Remove(s); s.Cleanup(); }
        }

        public void TryAddNewEnemyCard()
        {
            this.lastAddedNewEnemyTime = Mathf.RoundToInt(MyTime.stageTimer);
            if (this.hadEventThisTick || this.isFinalSwarmStarted || this.swarmSummoner != null) return;
            if (!this.stageSummoner.AddEnemyToPoolAndPickNewCard(null, out EEnemy e)) return;
            this.stageSummoner.isWaveMode = true;
            this.stageSummoner.waveModeOverAtTime = this.timeline.checkNewEnemyInterval * 0.5f + MyTime.time;
            this.stageSummoner.waveModeCards = this.stageSummoner.GenerateCards(new List<EEnemy> { e });
        }
    }
}

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
    public partial class StageSummoner
    {
        public StageSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
        {
            this.enemyPool = new List<EEnemy>();
            this.capReduction = 0.25f;
            int map = (int)MapController.__field_currentMap.eMap;
            foreach (EnemyData d in DataManager.Instance.unsortedEnemies)
                if (((int)d.maps & map) == map && d.minStage <= MapController.index) this.enemyPool.Add(d.enemyName);
            if (defaultEnemies != null) foreach (EEnemy e in defaultEnemies) this.enemyPool.Remove(e);
        }

        public bool AddEnemyToPoolAndPickNewCard(List<EEnemy> eEnemy, out EEnemy selectedEnemy)
        {
            selectedEnemy = EEnemy.Skeleton;
            if (this.enemyPool.Count <= 0) return false;
            float budget = this.GetMultiplier() * this.GetBaseCreditsPerSecond() * this.GetSummonInterval();
            var can = new List<EEnemy>();
            foreach (EEnemy e in this.enemyPool)
            {
                EnemyData d = DataManager.Instance.GetEnemyData(e);
                if (budget >= d.creditCost && MyTime.stageTimer > d.canSpawnAfterTime) can.Add(e);
            }
            if (can.Count <= 0) return false;
            selectedEnemy = can[UnityEngine.Random.Range(0, can.Count)];
            this.enemyPool.Remove(selectedEnemy);
            this.currentEnemies.Add(selectedEnemy);
            this.cards = this.GenerateCards(this.GetEnemies());
            return true;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney
{
    public partial class MoneyUtility
    {
        public static List<int> Exchange(int amount)
        {
            coins.Clear();
            foreach (int tier in moneyTiers)
                while (amount >= tier) { coins.Add(tier); amount -= tier; }
            return coins;
        }

        public static int GetItemPriceShadyGuy(EItemRarity rarity)
        {
            float p = chestBasePrice * Mathf.Pow(chestPriceIncrease, chestsPurchased * 0.65f) * (MapController.index + 1);
            int price = Mathf.RoundToInt(PlayerStats.GetStat(EStat.ChestPriceMultiplier) * p);
            float m = (int)rarity == 1 ? 2f : (int)rarity == 2 ? 4f : (int)rarity == 3 ? 8f : 1f;
            return Mathf.RoundToInt(price * m);
        }

        public static int GetPotMoney(bool isBig)
        {
            float mult = isBig ? bigPotMultiplier : 1f;
            float money = Mathf.Clamp(GetChestPrice() * potMoneyFractionOfChest, 0f, 1000f);
            if (MyPlayer.Instance != null && MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin p)
                mult *= p.amount * p.rewardMultiplierPerAmount + 1f;
            return Mathf.RoundToInt(money * mult);
        }

        public static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            if (MyTime.time > nextSilverSpawnTime) SpawnSilver(enemy);
            int money = enemy.GetMoney();
            if (MyPlayer.Instance.inventory.itemInventory.items.TryGetValue((EItem)23, out ItemBase b) && b is ItemGoldenGlove g) money += g.GetExtraGold();
            if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(EStatusEffect.Stonks))
                money = Mathf.RoundToInt((float)PowerupConstants.GetStonksMultiplier() * money);
            SpawnMoney(money, enemy.GetCenterPosition());
        }

        public static void SpawnMoney(int amount, Vector3 pos)
        {
            foreach (int coin in Exchange(amount).ToArray())
            {
                GameObject o = PoolManager.Instance.goldPool.Get();
                if (o != null)
                {
                    if (!flyingMoneyDict.TryGetValue(o, out MoneyFlying m))
                    {
                        m = o.GetComponent<MoneyFlying>();
                        if (m != null) flyingMoneyDict.Add(o, m);
                    }
                    m.Set(coin, pos);
                    lastSpawnedMoney = m;
                }
                else if (lastSpawnedMoney != null) lastSpawnedMoney.AddValue(coin);
                else MyPlayer.Instance.inventory.ChangeGold(coin);
            }
        }

        private static void DropSilver(Vector3 pos)
        {
            GameObject o = PoolManager.Instance.silverPool.Get();
            if (o == null) return;
            o.transform.position = pos;
            o.SetActive(true);
            o.GetComponent<SilverFlying>().Set(pos);
        }

        public static void SpawnSilver(Enemy enemy) => SpawnSilver(enemy.GetCenterPosition());

        public static void SpawnSilver(Vector3 pos)
        {
            DropSilver(pos);
            nextSilverSpawnTime = MyTime.time + 60f / PlayerStats.GetStat(EStat.SilverIncreaseMultiplier);
        }

        public static void SpawnSilverNoTimerImpact(int amount, Vector3 pos)
        {
            for (int i = 0; i < amount; i++) DropSilver(pos);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
    public partial class ItemGoldenGlove
    {
        public override void OnInitOrAmountChanged()
        {
            this.chance = this.amount * this.chancePerAmount;
            if (this.chance <= 1f) return;
            this.extraGoldFromOverload = Mathf.FloorToInt(this.chance);
            this.chance -= this.extraGoldFromOverload;
        }

        public int GetExtraGold() => this.extraGoldFromOverload + (this.chance > MyRandom.random.NextDouble() ? 1 : 0);
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
    public partial class ItemInventory
    {
        public void AddItem(EItem eItem)
        {
            if (ChallengesTracker.HasChallengeModifier("no_items") && eItem != EItem.CageKey && eItem != EItem.CryptKey) return;
            if (!this.items.TryGetValue(eItem, out ItemBase item))
            {
                item = ItemFactory.CreateItem(eItem, this);
                item.Init();
                this.items.Add(eItem, item);
            }
            item.amount++;
            item.OnInitOrAmountChanged();
            ItemBase.A_ItemAdded?.Invoke(item);
            if (!this.itemsSorted.Contains(eItem)) { this.itemsSorted.Add(eItem); this.SortItems(); }
            if (item.HasOnHitEffectProc())
            {
                this.itemsWithOnHitProcs.Add(eItem);
                if (!this.itemsWithOnHitSorted.Contains(eItem)) { this.itemsWithOnHitSorted.Add(eItem); this.SortOnHitItems(); }
            }
            if (item.HasPreAttackProc()) this.itemsWithPreAttackProcs.Add(eItem);
            ItemInventory.A_ItemAdded?.Invoke(eItem);
        }

        public void AddItem(EItem eItem, int count) { for (int i = 0; i < count; i++) this.AddItem(eItem); }

        public void RemoveItem(EItem eItem, bool showEffect = true)
        {
            if (!this.items.TryGetValue(eItem, out ItemBase item)) return;
            item.amount--;
            item.OnInitOrAmountChanged();
            ItemBase.A_ItemRemoved?.Invoke(item);
            if (item.amount <= 0)
            {
                if (item.HasOnHitEffectProc())
                {
                    this.itemsWithOnHitProcs.Remove(eItem);
                    if (this.itemsWithOnHitSorted.Remove(eItem)) this.SortOnHitItems();
                }
                if (item.HasPreAttackProc()) this.itemsWithPreAttackProcs.Remove(eItem);
                item.Cleanup();
                this.items.Remove(eItem);
                if (this.itemsSorted.Remove(eItem)) this.SortItems();
            }
            ItemInventory.A_ItemRemoved?.Invoke(eItem, showEffect);
        }

        public void Tick()
        {
            if (MyTime.paused) return;
            for (int i = 0; i < this.itemsSorted.Count; i++) this.items[this.itemsSorted[i]].Tick();
        }

        public void OnLateFixedUpdate()
        {
            if (MyTime.paused) return;
            foreach (ItemBase i in this.items.Values) i.LateFixedUpdate();
        }

        public void PostDamage(DamageContainer dc)
        {
            if (dc.procCoefficient <= 0f) return;
            this.postDamageDc.Copy(dc);
            int times = this.items.TryGetValue((EItem)26, out ItemBase repeat) ? repeat.amount + 1 : 1;
            for (int n = 0; n < times; n++)
                for (int i = 0; i < this.itemsWithOnHitSorted.Count; i++)
                {
                    if (dc.enemy == null) return;
                    this.items[this.itemsWithOnHitSorted[i]].ProcOnHitEffects(this.postDamageDc);
                }
        }

        public StatComponents PreAttack(DamageContainer dc, StatComponents itemModifierStatComponents)
        {
            itemModifierStatComponents.__field_baseValue = 0f;
            itemModifierStatComponents.__field_additiveValue = 0f;
            itemModifierStatComponents.__field_multiplicativeValue = 1f;
            itemModifierStatComponents.hasModifications = false;
            foreach (EItem e in this.itemsWithPreAttackProcs) this.items[e].PreAttack(dc, itemModifierStatComponents);
            return itemModifierStatComponents;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Progression
{
    public partial class UnlockUtility
    {
        public static HashSet<TomeData> GetAvailableTomes()
        {
            var set = new HashSet<TomeData>();
            foreach (TomeData t in DataManager.Instance.GetAllTomes()) if (MyAchievements.IsAvailable(t)) set.Add(t);
            if (MyPlayer.Instance != null)
                foreach (ETome t in MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys) set.Add(DataManager.Instance.GetTome(t));
            foreach (UnlockableBase u in RunUnlockables.banishedUpgradables) if (u is TomeData t) set.Remove(t);
            return set;
        }

        public static List<WeaponData> GetAvailableWeapons()
        {
            if (ChallengesTracker.HasChallengeModifier("no_weapons")) return new List<WeaponData>();
            var set = new HashSet<WeaponData>();
            foreach (WeaponData w in DataManager.Instance.GetAllWeapons()) if (MyAchievements.IsAvailable(w)) set.Add(w);
            if (MyPlayer.Instance != null)
                foreach (WeaponBase w in MyPlayer.Instance.inventory.weaponInventory.weapons.Values) set.Add(w.weaponData);
            foreach (UnlockableBase u in RunUnlockables.banishedUpgradables) if (u is WeaponData w) set.Remove(w);
            return set.ToList();
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public static partial class RunUnlockables
    {
        public static void AddItemToPool(ItemData item)
        {
            if (!availableItems.ContainsKey(item.rarity)) availableItems.Add(item.rarity, new List<ItemData>());
            availableItems[item.rarity].Add(item);
        }

        public static void OnNewRunStarted()
        {
            banishedItems = new HashSet<ItemData>();
            banishedUpgradables = new HashSet<UnlockableBase>();
            numItemsPickedupThisRun = new Dictionary<EItem, int>();
            availableItems = new Dictionary<EItemRarity, List<ItemData>>();
            foreach (EItemRarity r in Enum.GetValues(typeof(EItemRarity))) availableItems[r] = new List<ItemData>();
            foreach (ItemData i in DataManager.Instance.unsortedItems) if (MyAchievements.IsAvailable(i) && i.inItemPool) AddItemToPool(i);
            A_Inited?.Invoke();
        }
    }

    public partial class TomeInventory
    {
        public void AddTome(TomeData tomeData, List<StatModifier> upgradeOffer, ERarity rarity)
        {
            ETome t = tomeData.eTome;
            EStat stat = tomeData.statModifier.stat;
            if (!this.tomeLevels.ContainsKey(t)) this.tomeLevels.Add(t, 0);
            if (this.tomeLevels[t] < tomeData.GetMaxLevel()) this.tomeLevels[t]++;
            else Debug.LogError("Tried to upgrade tome: " + t + " but it's already maxed!");
            if (!this.statToTomes.ContainsKey(stat)) this.statToTomes.Add(stat, new HashSet<ETome>());
            if (!this.tomeUpgrade.ContainsKey(t))
                this.tomeUpgrade.Add(t, new StatModifier
                {
                    stat = stat,
                    modifyType = tomeData.statModifier.modifyType,
                    modification = tomeData.statModifier.modifyType == EStatModifyType.Multiplication ? 1f : 0f
                });
            foreach (StatModifier m in upgradeOffer) this.tomeUpgrade[t].modification += m.modification;
            this.statToTomes[stat].Add(t);
            this.CheckMaxed();
            TomeUtility.CheckSpecialTomes(tomeData, rarity);
            TomeInventory.A_TomeUpgrade?.Invoke(t, stat);
        }

        public void CheckMaxed() { this.isMaxed = this.tomeLevels.Keys.All(t => this.IsMaxLevel(t)); }
        public bool IsMaxed() => this.tomeLevels.Count >= InventoryUtility.GetNumAvailableTomeSlots() && this.tomeLevels.Keys.All(t => this.IsMaxLevel(t));
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class PlayerStatusEffects
    {
        public void AddNewEffect(StatusEffect statusEffect, float statusLengthTime)
        {
            bool isNew = !this.statusEffects.TryGetValue(statusEffect.eStatusEffect, out StatusEffect old);
            if (isNew) this.statusEffects.Add(statusEffect.eStatusEffect, statusEffect);
            else old.expirationTime = statusLengthTime + MyTime.time;
            foreach (StatModifier m in statusEffect.modifiers) PlayerStatusEffects.A_StatusModifiedStat?.Invoke(m.stat);
            PlayerStatusEffects.A_StatusEffectAdded?.Invoke(statusEffect.eStatusEffect, isNew);
        }

        public void OnPickupTriggered(Pickup pickup) => this.OnPickupTriggered(pickup.ePickup);

        public void OnPickupTriggered(EPickup ePickup)
        {
            float boost = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            EStatusEffect e;
            float length;
            StatModifier[] mods = new StatModifier[0];
            switch (ePickup)
            {
                case EPickup.Time: e = EStatusEffect.TimeFreeze; length = 12f; break;
                case EPickup.Shield:
                    e = EStatusEffect.Shield; length = 15f;
                    mods = new[] { new StatModifier { stat = EStat.DamageReductionMultiplier, modification = 1f, modifyType = EStatModifyType.Flat } };
                    break;
                case EPickup.Rage:
                    e = EStatusEffect.Rage; length = 15f;
                    mods = new[]
                    {
                        new StatModifier { stat = EStat.DamageMultiplier, modification = boost * 1.5f, modifyType = EStatModifyType.Multiplication },
                        new StatModifier { stat = EStat.AttackSpeed, modification = boost * 2f, modifyType = EStatModifyType.Multiplication }
                    };
                    break;
                case EPickup.Haste:
                    e = EStatusEffect.Haste; length = 20f;
                    mods = new[] { new StatModifier { stat = EStat.MoveSpeedMultiplier, modification = boost * 1.75f, modifyType = EStatModifyType.Multiplication } };
                    break;
                case EPickup.Stonks: e = EStatusEffect.Stonks; length = 15f; break;
                default: return;
            }
            length *= boost;
            this.AddNewEffect(new StatusEffect(e, MyTime.time + length, mods), length);
        }

        public void RemoveStatusEffect(EStatusEffect eStatusEffect)
        {
            if (this.statusEffects.TryGetValue(eStatusEffect, out StatusEffect s))
            {
                this.statusEffects.Remove(eStatusEffect);
                foreach (StatModifier m in s.modifiers) PlayerStatusEffects.A_StatusModifiedStat?.Invoke(m.stat);
            }
            PlayerStatusEffects.A_StatusEffectRemoved?.Invoke(eStatusEffect);
        }

        public void Tick()
        {
            if (this.statusEffects.Count <= 0) return;
            var over = new List<EStatusEffect>();
            foreach (var kv in this.statusEffects) if (MyTime.time >= kv.Value.expirationTime) over.Add(kv.Key);
            foreach (EStatusEffect e in over) this.RemoveStatusEffect(e);
            this.TickEffects();
        }
    }

    public static partial class StatUtility
    {
        public static string GetModificationString(StatModifier modifier, bool addOneToMultiplication = true)
            => GetModificationString(modifier.modifyType, modifier.stat, modifier.modification, addOneToMultiplication, true);

        public static string GetModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true, bool usePrefix = true)
        {
            string suffix = "", prefix = "";
            float v = value;
            if (modifyType == EStatModifyType.Flat)
            {
                switch ((int)stat)
                {
                    case 4: case 5: case 17: case 18: case 19: case 27: case 30: case 38: suffix = "%"; v = value * 100f; break;
                    default: if (value >= 0f) prefix = "+"; break;
                }
            }
            else if (modifyType == EStatModifyType.Addition) { suffix = "%"; v = value * 100f; }
            else if (modifyType == EStatModifyType.Multiplication) { suffix = "x"; v = addOneToMultiplication ? value + 1f : value; }
            double r = Math.Round((double)v, 2, MidpointRounding.ToEven);
            if (!usePrefix) prefix = "";
            if (suffix == "x") return prefix + MyStringUtil.ShowOnlyDecimals((float)r) + suffix;
            bool whole = Math.Round(r, 1, MidpointRounding.ToEven) % 1.0 == 0.0;
            return string.Format(whole ? "{0}{1:N0}{2}" : "{0}{1:N1}{2}", prefix, (float)r, suffix);
        }

        public static EStatCategory GetStatCategory(EStat eStat)
        {
            int s = (int)eStat;
            if (s > 46)
            {
                Debug.LogWarning("Stat has not been categorized: " + eStat);
                return (EStatCategory)6;
            }
            if (s <= 8) return (EStatCategory)1;
            if (s <= 12 || s >= 15 && s <= 24 || s == 42 || s == 43 || s == 45) return 0;
            if (s >= 25 && s <= 28 || s == 46 || s == 13 || s == 14 || s == 44) return (EStatCategory)2;
            return (EStatCategory)3;
        }

        public static string GetUpgradeDescriptionTomeModifier(StatModifier modifier, TomeData tomeData, string color = "#ffffff")
        {
            float from = 0f, to = modifier.modification;
            bool addOne = true;
            if (tomeData != null && MyPlayer.Instance != null)
            {
                TomeInventory inv = MyPlayer.Instance.inventory.tomeInventory;
                if (inv.HasTome(tomeData.eTome))
                {
                    from = inv.tomeUpgrade[tomeData.eTome].modification;
                    to = from + modifier.modification;
                    addOne = false;
                }
            }
            return Tooltip.GetTooltipString(modifier.stat, "#ffe88a") + ": " + GetModificationString(modifier.modifyType, modifier.stat, from, addOne, false)
                + " <sprite name=arrow> <color=green>" + GetModificationString(modifier.modifyType, modifier.stat, to, addOne, false) + "</color>";
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public static partial class EnemyTargeting
    {
        static EnemyTargeting()
        {
            enemyBuffer = new Collider[EnemyManager.maxNumEnemiesPooled + 1];
            losBuf = new RaycastHit[1];
            currentBufferContainer = (EnemyScanContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(EnemyScanContainer));
            currentBufferContainer.position = Vector3.one * -9999f;
            currentBufferContainer.time = -9999f;
            currentBufferContainer.range = -1f;
            buffers = new Dictionary<Type, Collider[]>();
            nullType = typeof(int);
            raycastBuffer = new RaycastHit[1];
        }

        private static bool Usable(Collider c, GameObject except, out Enemy e)
        {
            e = null;
            return c && c.gameObject != except && EnemyManager.Instance.GetEnemy(c, out e) && !e.IsDeadOrDyingNextFrame();
        }

        private static bool Blocked(Vector3 pos, Vector3 d, float dist)
            => Physics.RaycastNonAlloc(pos, d / dist, raycastBuffer, dist, GameManager.Instance.whatIsProjectileObstruction, QueryTriggerInteraction.Ignore) > 0;

        public static Enemy GetClosestEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            Enemy best = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (!Usable(colliders[i], exceptObject, out Enemy e)) continue;
                Vector3 d = e.GetCenterPosition() - pos;
                float sqr = d.sqrMagnitude;
                if (sqr >= bestSqr) continue;
                if (useVision)
                {
                    float dist = Mathf.Sqrt(sqr);
                    if (dist < 0.001f || Blocked(pos, d, dist)) continue;
                }
                best = e;
                bestSqr = sqr;
            }
            return best;
        }

        public static int GetEnemiesInRadiusSafe(object owner, Vector3 pos, float range, out Collider[] buffer)
        {
            int n = GetEnemiesInRadius(pos, range, out Collider[] found);
            Type type = owner != null ? owner.GetType() : (Type)nullType;
            if (!buffers.TryGetValue(type, out buffer)) buffers[type] = buffer = new Collider[EnemyManager.maxNumEnemiesPooled + 1];
            if (n > 0) Array.Copy(found, buffer, n);
            return n;
        }

        public static Enemy GetRandomEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            if (count <= 0) return null;
            int start = UnityEngine.Random.Range(0, count);
            for (int i = 0; i < count; i++)
            {
                if (!Usable(colliders[(i + start) % count], exceptObject, out Enemy e)) continue;
                if (!useVision) return e;
                Vector3 d = e.GetCenterPosition() - pos;
                float dist = d.magnitude;
                if (dist >= 0.001f && !Blocked(pos, d, dist)) return e;
            }
            return null;
        }

        public static Enemy GetSmartEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            if (count <= 0) return null;
            Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward.normalized;
            Enemy best = null;
            float bestScore = float.NegativeInfinity;
            for (int i = 0; i < count; i++)
            {
                if (!Usable(colliders[i], exceptObject, out Enemy e)) continue;
                Vector3 d = e.GetCenterPosition() - pos;
                if (d.sqrMagnitude < 0.001f) continue;
                float dist = d.magnitude;
                float dot = Mathf.Max(0f, Vector3.Dot(forward, d / dist));
                float score = dot * 0.2f + 1f / (dist + 1f) + (dot < 0.2f && dist < 6f ? 2f : 0f) + (e.IsBoss() ? 0.5f : 0f);
                if (score <= bestScore || useVision && Blocked(pos, d, dist)) continue;
                best = e;
                bestScore = score;
            }
            return best;
        }
    }

    public partial class WeaponInventory
    {
        public void CheckMaxed() { this.isMaxed = this.weapons.Keys.All(w => this.IsMaxLevel(w)); }
        public bool IsMaxed() => this.weapons.Count >= InventoryUtility.GetNumAvailableWeaponSlots() && this.weapons.Keys.All(w => this.IsMaxLevel(w));
        public bool IsMaxLevel(EWeapon eWeapon) => this.weapons.TryGetValue(eWeapon, out WeaponBase w) && w.level >= w.weaponData.GetMaxLevel();
        public void Cleanup() { foreach (WeaponBase w in this.weapons.Values) w.passive?.Cleanup(); }
    }

    public static partial class WeaponUtility
    {
        public static float GetNewDamage(float baseDamage, StatComponents itemModifierStatComponents)
        {
            if (!itemModifierStatComponents.hasModifications) return PlayerStats.GetStat(EStat.DamageMultiplier) * baseDamage;
            if (GameManager.Instance.GetPlayerInventory() == null) throw new Exception("Failed to get stat: " + EStat.DamageMultiplier);
            return MyPlayer.Instance.inventory.playerStats.statValuesMap[EStat.DamageMultiplier].GetFinalValue(itemModifierStatComponents) * baseDamage;
        }

        public static void LightningStrike(Enemy enemy, int bounces, DamageContainer dc, float bounceRange, float bounceProcCoefficient)
        {
            GameObject o = PoolManager.Instance.lightningStrikePool.Get();
            if (o != null) o.transform.position = enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.25f;
            enemy.DamageFromPlayerWeapon(dc);
            if (bounces > 0) ChainLightning(enemy, bounces, bounceRange, dc, bounceProcCoefficient);
        }

        public static void ChainLightning(Enemy initialEnemy, int numBounces, float bounceRange, DamageContainer sourceDc, float bounceProcCoefficient)
        {
            float damage = sourceDc.damage;
            Vector3 at = initialEnemy.GetCenterPosition();
            var hit = new HashSet<GameObject> { initialEnemy.gameObject };
            var points = new List<Vector3> { at };
            for (int b = 0; b < numBounces; b++)
            {
                int n = EnemyTargeting.GetEnemiesInRadiusSafe(null, at, bounceRange, out Collider[] found);
                var can = new List<int>();
                for (int i = 0; i < n; i++) if (found[i] && !hit.Contains(found[i].gameObject)) can.Add(i);
                if (can.Count <= 0) break;
                if (!EnemyManager.Instance.GetEnemy(found[can[UnityEngine.Random.Range(0, can.Count)]], out Enemy e)) break;
                at = e.GetCenterPosition();
                e.DamageFromPlayerOther(new DamageContainer(bounceProcCoefficient, sourceDc.damageSource) { damage = damage * 0.5f, enemy = e, element = EElement.Lightning });
                hit.Add(e.gameObject);
                points.Add(at);
            }
            if (points.Count <= 1) return;
            GameObject o = PoolManager.Instance.chainLightningPool.Get();
            if (o != null) o.GetComponent<ChainLightning>().Set(points);
        }
    }
}

namespace Utility
{
    public partial class RaycastUtility
    {
        public static Vector3 RayToGround(Vector3 pos, float maxDistance = 9999.0f) => RayToGround(pos, GameManager.Instance.whatIsGround, maxDistance);

        public static Vector3 RayToGround(Vector3 pos, LayerMask layerMask, float maxDistance = 9999.0f)
            => Physics.Raycast(new Ray(pos, Vector3.down), out RaycastHit hit, maxDistance, layerMask) && hit.collider.gameObject.name != "WorldCollider" ? hit.point : pos;

        public static List<Collider> ConeCastAll(Vector3 origin, Vector3 direction, float maxDistance, float coneAngle)
        {
            Vector3 dir = VectorExtensions.XZVector(direction).normalized;
            var res = new List<Collider>();
            int n = EnemyTargeting.GetEnemiesInRadiusSafe(null, origin, maxDistance, out Collider[] found);
            for (int i = 0; i < n; i++)
                if (found[i] && Vector3.Angle(VectorExtensions.XZVector(found[i].transform.position - origin), dir) < coneAngle * 0.5f) res.Add(found[i]);
            return res;
        }

        public static HashSet<Collider> ConeCastNew(Vector3 origin, Vector3 direction, float distance, float coneAngle)
        {
            var res = new HashSet<Collider>();
            foreach (ConeSphere s in GetConecastPositions(origin, direction, distance, coneAngle))
            {
                int n = Physics.OverlapSphereNonAlloc(s.pos, s.radius, coneCastBuffer, GameManager.Instance.whatIsEnemy);
                for (int i = 0; i < n; i++) res.Add(coneCastBuffer[i]);
            }
            return res;
        }

        // spheres that touch each other and grow along the cone
        public static List<ConeSphere> GetConecastPositions(Vector3 pos, Vector3 dir, float dist, float coneAngle)
        {
            float end = Mathf.Tan(coneAngle * Mathf.Deg2Rad) * dist;
            float grow = Mathf.Min((end - 1f) / dist, 0.95f); // the original never ends for a cone of 45 degrees or more
            var res = new List<ConeSphere> { new ConeSphere(pos, 1f) };
            float d = 2f / (1f - grow);
            while (d < dist)
            {
                float r = d * grow + 1f;
                res.Add(new ConeSphere(pos + dir * d, r));
                d += Mathf.Max(0.1f, 2f * r / (1f - grow));
            }
            res.Add(new ConeSphere(pos + dir * dist, end));
            return res;
        }
    }
}
