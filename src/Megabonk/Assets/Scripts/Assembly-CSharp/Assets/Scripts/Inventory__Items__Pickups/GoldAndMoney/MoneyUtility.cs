using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5689

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney
{

    public partial class MoneyUtility
    {
        public static int[] moneyTiers; // static @0x0
        public const float spawnInterval = 60.0f;
        public static float nextSilverSpawnTime; // static @0x8
        public static List<int> coins; // static @0x10
        public static Dictionary<GameObject, MoneyFlying> flyingMoneyDict; // static @0x18
        public static MoneyFlying lastSpawnedMoney; // static @0x20
        public static int chestBasePrice; // static @0x28
        public static int priceIncreasePerChest; // static @0x2c
        public static int priceIncreasePerChestOver10; // static @0x30
        public static int priceIncreasePerChestOver20; // static @0x34
        public static int priceIncreasePerChestOver30; // static @0x38
        public static int priceIncreasePerChestOver40; // static @0x3c
        public static int priceIncreasePerChestOver50; // static @0x40
        public static float chestPriceIncrease; // static @0x44
        public static int chestsPurchased; // static @0x48
        public static float bigPotMultiplier; // static @0x4c
        public static float potMoneyFractionOfChest; // static @0x50
        public static Action A_ChestPriceIncreased; // static @0x58
        // RVA: 0x469ED0 VA: 0x180469ED0
        public static void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(MoneyUtility.OnEnemyDied);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
            }
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(MoneyUtility.OnNewRun);
            Delegate delegate2 = Delegate.Combine(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            Action action4 = GameManager.A_StageStarted;
            Action action5 = new Action(MoneyUtility.OnNewStage);
            Delegate delegate3 = Delegate.Combine(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
        }
        // RVA: 0x4692E0 VA: 0x1804692E0
        public static void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(MoneyUtility.OnEnemyDied);
            Delegate delegate1 = Delegate.Remove(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
            }
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(MoneyUtility.OnNewRun);
            Delegate delegate2 = Delegate.Remove(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            Action action4 = GameManager.A_StageStarted;
            Action action5 = new Action(MoneyUtility.OnNewStage);
            Delegate delegate3 = Delegate.Remove(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
        }
        // RVA: 0x46A1E0 VA: 0x18046A1E0
        public static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            if (MyTime.time > nextSilverSpawnTime) SpawnSilver(enemy);
            int money = enemy.GetMoney();
            if (MyPlayer.Instance.inventory.itemInventory.items.TryGetValue((EItem)23, out ItemBase b) && b is ItemGoldenGlove g) money += g.GetExtraGold();
            if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(EStatusEffect.Stonks))
                money = Mathf.RoundToInt((float)PowerupConstants.GetStonksMultiplier() * money);
            SpawnMoney(money, enemy.GetCenterPosition());
        }
        // RVA: 0x469230 VA: 0x180469230
        public static void CheckSilver(Enemy enemy)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            if (((real1) > (MoneyUtility.nextSilverSpawnTime)) != false)
            {
                MoneyUtility.SpawnSilver(enemy);
            }
        }
        // RVA: 0x46B070 VA: 0x18046B070
        public static void SpawnSilver(Enemy enemy) => SpawnSilver(enemy.GetCenterPosition());
        // RVA: 0x46B2D0 VA: 0x18046B2D0
        public static void SpawnSilver(Vector3 pos)
        {
            DropSilver(pos);
            nextSilverSpawnTime = MyTime.time + 60f / PlayerStats.GetStat(EStat.SilverIncreaseMultiplier);
        }
        // RVA: 0x46AE20 VA: 0x18046AE20
        public static void SpawnSilverNoTimerImpact(int amount, Vector3 pos)
        {
            for (int i = 0; i < amount; i++) DropSilver(pos);
        }
        // RVA: 0x46A580 VA: 0x18046A580
        public static void OnNewRun()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            MoneyUtility.chestsPurchased = 0;
            Dictionary<GameObject, MoneyFlying> dictionary21 = MoneyUtility.flyingMoneyDict;
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Clear();
            MoneyUtility.lastSpawnedMoney = null;
        }
        // RVA: 0x46A640 VA: 0x18046A640
        public static void OnNewStage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            Dictionary<GameObject, MoneyFlying> dictionary21 = MoneyUtility.flyingMoneyDict;
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Clear();
            MoneyUtility.lastSpawnedMoney = null;
        }
        // RVA: 0x4695F0 VA: 0x1804695F0
        public static List<int> Exchange(int amount)
        {
            coins.Clear();
            foreach (int tier in moneyTiers)
                while (amount >= tier) { coins.Add(tier); amount -= tier; }
            return coins;
        }
        // RVA: 0x46A6E0 VA: 0x18046A6E0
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
        // RVA: 0x4697A0 VA: 0x1804697A0
        public static int GetChestPrice()
        {
            int num2;
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            float real1 = Mathf.Pow(MoneyUtility.chestPriceIncrease, (float)(MoneyUtility.chestsPurchased));
            int num1 = MoneyUtility.chestsPurchased;
            if (MoneyUtility.chestsPurchased <= 10)
            {
                num2 = num1 * MoneyUtility.priceIncreasePerChest;
                int num3 = num1 * MoneyUtility.priceIncreasePerChest;
            }
            else
            {
                int num4;
                if (1 != 0)
                {
                    num4 = num1 * MoneyUtility.priceIncreasePerChest;
                }
                else
                {
                    int num5 = num1 * MoneyUtility.priceIncreasePerChest;
                    num4 = num5;
                }
                int num6 = MoneyUtility.chestsPurchased - 10;
                num2 = num6 * MoneyUtility.priceIncreasePerChestOver10 + num4;
            }
            int num7;
            if (MoneyUtility.chestsPurchased <= 20)
            {
                num7 = num2;
            }
            else
            {
                int num8 = MoneyUtility.chestsPurchased - 20;
                int num9 = num8 * MoneyUtility.priceIncreasePerChestOver20;
                num7 = num2 + num8 * MoneyUtility.priceIncreasePerChestOver20;
            }
            int num10;
            if (MoneyUtility.chestsPurchased <= 30)
            {
                num10 = num7;
            }
            else
            {
                int num11 = MoneyUtility.chestsPurchased - 30;
                int num12 = num11 * MoneyUtility.priceIncreasePerChestOver30;
                num10 = num7 + num11 * MoneyUtility.priceIncreasePerChestOver30;
            }
            int num13;
            if (MoneyUtility.chestsPurchased <= 40)
            {
                num13 = num10;
            }
            else
            {
                int num14 = MoneyUtility.chestsPurchased - 30;
                int num15 = num14 * MoneyUtility.priceIncreasePerChestOver40;
                num13 = num10 + num14 * MoneyUtility.priceIncreasePerChestOver40;
            }
            int num16;
            if (MoneyUtility.chestsPurchased <= 50)
            {
                num16 = num13;
            }
            else
            {
                int num17 = MoneyUtility.chestsPurchased - 30;
                int num18 = num17 * MoneyUtility.priceIncreasePerChestOver50;
                num16 = num13 + num17 * MoneyUtility.priceIncreasePerChestOver50;
            }
            int num19 = MoneyUtility.chestBasePrice;
            float real2 = PlayerStats.GetStat(EStat.ChestPriceMultiplier);
            float real3 = (float)(num19) * real1 + (float)(num16);
            return Mathf.RoundToInt(real2 * ((float)(num19) * real1 + (float)(num16))); /* tail */
        }
        // RVA: 0x469D40 VA: 0x180469D40
        public static int GetShadyguyPrice()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            int num1 = MoneyUtility.chestBasePrice;
            float real1 = Mathf.Pow(MoneyUtility.chestPriceIncrease, (float)(MoneyUtility.chestsPurchased) * 0.65f);
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            int num2 = MapController.index;
            float real2 = PlayerStats.GetStat(EStat.ChestPriceMultiplier);
            float real3 = (float)((num2 + 0x1));
            float real4 = (float)(num1) * real1 * (float)((num2 + 0x1));
            return Mathf.RoundToInt(real2 * ((float)(num1) * real1 * (float)((num2 + 0x1)))); /* tail */
        }
        // RVA: 0x469A00 VA: 0x180469A00
        public static int GetItemPriceShadyGuy(EItemRarity rarity)
        {
            float p = chestBasePrice * Mathf.Pow(chestPriceIncrease, chestsPurchased * 0.65f) * (MapController.index + 1);
            int price = Mathf.RoundToInt(PlayerStats.GetStat(EStat.ChestPriceMultiplier) * p);
            float m = (int)rarity == 1 ? 2f : (int)rarity == 2 ? 4f : (int)rarity == 3 ? 8f : 1f;
            return Mathf.RoundToInt(price * m);
        }
        // RVA: 0x469BA0 VA: 0x180469BA0
        public static int GetPotMoney(bool isBig)
        {
            float mult = isBig ? bigPotMultiplier : 1f;
            float money = Mathf.Clamp(GetChestPrice() * potMoneyFractionOfChest, 0f, 1000f);
            if (MyPlayer.Instance != null && MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin p)
                mult *= p.amount * p.rewardMultiplierPerAmount + 1f;
            return Mathf.RoundToInt(money * mult);
        }
        // RVA: 0x469E50 VA: 0x180469E50
        public static void IncreaseChestPrice()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
                MoneyUtility.chestsPurchased += 1;
                Action action1 = MoneyUtility.A_ChestPriceIncreased;
                if (action1 == null)
                {
                    return;
                }
                action1.Invoke();
                return;
            }
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public MoneyUtility() : base()
        {
        }
        // RVA: 0x46B4E0 VA: 0x18046B4E0
        static MoneyUtility()
        {
            int[] intArray1 = new int[3] { 20, 5, 1 };
            MoneyUtility.moneyTiers = intArray1;
            MoneyUtility.nextSilverSpawnTime = 60.0f;
            List<int> list11 = new List<int>();
            MoneyUtility.coins = list11;
            Dictionary<GameObject, MoneyFlying> dictionary21 = new Dictionary<GameObject, MoneyFlying>();
            MoneyUtility.flyingMoneyDict = dictionary21;
            MoneyUtility.chestBasePrice = 30;
            MoneyUtility.priceIncreasePerChest = 35;
            MoneyUtility.priceIncreasePerChestOver10 = 300;
            MoneyUtility.priceIncreasePerChestOver20 = 550;
            MoneyUtility.priceIncreasePerChestOver30 = 1200;
            MoneyUtility.priceIncreasePerChestOver40 = 2400;
            MoneyUtility.priceIncreasePerChestOver50 = 4500;
            MoneyUtility.chestPriceIncrease = 1.22f;
            MoneyUtility.bigPotMultiplier = 2.0f;
            MoneyUtility.potMoneyFractionOfChest = 0.3f;
        }
    }
}
