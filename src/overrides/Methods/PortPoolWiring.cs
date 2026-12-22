using System;
using UnityEngine;
using UnityEngine.Pool;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;

// Hand-ported pool factory lambdas of PoolManager.
// Each body was compared with the machine code (prefab field, pool field, max size and
// timeout constant); the earlier pool round covered _Start_b__107_4/5/6/9/11/12/15/17/24/25/30/31/38.
namespace Assets.Scripts.Objects.Pooling
{
    public partial class PoolManager
    {
        // RVA: 0x40D890 VA: 0x18040D890
        public GameObject _Start_b__107_0()
        {
            if (this.xpPool == null) throw new NullReferenceException();
            if (this.xpPool.CountAll >= PickupManager.maxXpObjects) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.xpPrefab);
        }

        // RVA: 0x40DE70 VA: 0x18040DE70
        public GameObject _Start_b__107_1()
        {
            if (this.goldPool == null) throw new NullReferenceException();
            if (this.goldPool.CountAll >= MoneyFlying.maxMoneyObjects) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.goldPrefab);
        }

        // RVA: 0x40E310 VA: 0x18040E310
        public GameObject _Start_b__107_2()
        {
            if (this.silverPool == null) throw new NullReferenceException();
            if (this.silverPool.CountAll >= MoneyFlying.maxMoneyObjects) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.silverPrefab);
        }

        // RVA: 0x40E8D0 VA: 0x18040E8D0
        public GameObject _Start_b__107_3()
        {
            if (this.enemyPool == null) throw new NullReferenceException();
            if (this.enemyPool.CountAll >= EnemyManager.maxNumEnemiesPooled) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.enemyPrefab);
        }

        // RVA: 0x40EBF0 VA: 0x18040EBF0
        public GameObject _Start_b__107_7()
        {
            return this.CreatePooledItemTimeout(this.goldBurstPrefab, this.goldBurstPool, 10, 1f);
        }

        // RVA: 0x40EC30 VA: 0x18040EC30
        public GameObject _Start_b__107_8()
        {
            return this.CreatePooledItemTimeout(this.critEffectPrefab, this.critEffectPool, PoolManager.maxCritPrefabs, 0.5f);
        }

        // RVA: 0x40D980 VA: 0x18040D980
        public GameObject _Start_b__107_10()
        {
            if (this.powerupPool == null) throw new NullReferenceException();
            if (this.powerupPool.CountAll >= PickupManager.maxPowerupsOnMap * 2) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.powerupPrefab);
        }

        // RVA: 0x40DBE0 VA: 0x18040DBE0
        public GameObject _Start_b__107_13()
        {
            return this.CreatePooledItemTimeout(this.lightningStrikePrefab, this.lightningStrikePool, this.maxLightningStrikes, 0.4f);
        }

        // RVA: 0x40DC20 VA: 0x18040DC20
        public GameObject _Start_b__107_14()
        {
            return this.CreatePooledItemTimeout(this.chainLightningFx, this.chainLightningPool, this.maxLightningStrikes, 0.18f);
        }

        // RVA: 0x40DD10 VA: 0x18040DD10
        public GameObject _Start_b__107_16()
        {
            return this.CreatePooledItemTimeout(this.footstepPrefab, this.footstepPool, 10, 0.6f);
        }

        // RVA: 0x40DDF0 VA: 0x18040DDF0
        public GameObject _Start_b__107_18()
        {
            return this.CreatePooledItemTimeout(this.poisonCloud, this.poisonPool, 20, 1f);
        }

        // RVA: 0x40DE30 VA: 0x18040DE30
        public GameObject _Start_b__107_19()
        {
            return this.CreatePooledItemTimeout(this.grandmaTonicFx, this.grandmaTonicPool, this.itemFxPoolSizes, 0.5f);
        }

        // RVA: 0x40DF60 VA: 0x18040DF60
        public GameObject _Start_b__107_20()
        {
            return this.CreatePooledItemTimeout(this.megaCritFx, this.megaCritPool, this.itemFxPoolSizes, 0.5f);
        }

        // RVA: 0x40DFA0 VA: 0x18040DFA0
        public GameObject _Start_b__107_21()
        {
            return this.CreatePooledItemTimeout(this.executeFx, this.executePool, this.itemFxPoolSizes, 0.5f);
        }

        // RVA: 0x40DFE0 VA: 0x18040DFE0
        public GameObject _Start_b__107_22()
        {
            return this.CreatePooledItemTimeout(this.spicyMeatballFx, this.spicyMeatballPool, this.itemFxPoolSizes, 0.5f);
        }

        // RVA: 0x40E020 VA: 0x18040E020
        public GameObject _Start_b__107_23()
        {
            return this.CreatePooledItemTimeout(this.freezeFx, this.freezeFxPool, this.itemFxPoolSizes, 1f);
        }

        // RVA: 0x40E1B0 VA: 0x18040E1B0
        public GameObject _Start_b__107_26()
        {
            return this.CreatePooledItemTimeout(this.explosionFx, this.explosionPool, this.explosionPoolSize, 1f);
        }

        // RVA: 0x40E1F0 VA: 0x18040E1F0
        public GameObject _Start_b__107_27()
        {
            return this.CreatePooledItemTimeout(this.bonkFx, this.bonkPool, this.maxBonkPrefabs, 1f);
        }

        // RVA: 0x40E230 VA: 0x18040E230
        public GameObject _Start_b__107_28()
        {
            return this.CreatePooledItemTimeout(this.bulletHit, this.bulletHitPool, this.maxBulletHitPrefabs, 1.5f);
        }

        // RVA: 0x40E270 VA: 0x18040E270
        public GameObject _Start_b__107_29()
        {
            return this.CreatePooledItemTimeout(this.cursedHit, this.cursedHitPool, PoolManager.cursedHitsPoolSize, 0.5f);
        }

        // RVA: 0x40E540 VA: 0x18040E540
        public GameObject _Start_b__107_32()
        {
            return this.CreatePooledItemTimeout(this.charmFx, this.charmPool, PoolManager.charmPoolSize, 0.5f);
        }

        // RVA: 0x40E5E0 VA: 0x18040E5E0
        public GameObject _Start_b__107_33()
        {
            if (this.borgorPool == null) throw new NullReferenceException();
            if (this.borgorPool.CountAll >= ItemBorgor.GetMaxAmount()) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.borgor);
        }

        // RVA: 0x40E690 VA: 0x18040E690
        public GameObject _Start_b__107_34()
        {
            return this.CreatePooledItemTimeout(this.eat, this.eatPool, PoolManager.eatPoolSize, 0.7f);
        }

        // RVA: 0x40E730 VA: 0x18040E730
        public GameObject _Start_b__107_35()
        {
            return this.CreatePooledItemTimeout(this.bloodmark, this.bloodmarkPool, this.maxBonkPrefabs, 0.7f);
        }

        // RVA: 0x40E770 VA: 0x18040E770
        public GameObject _Start_b__107_36()
        {
            return this.CreatePooledItemTimeout(this.cactusFx, this.cactusPool, this.maxBonkPrefabs, 0.35f);
        }

        // RVA: 0x40E7B0 VA: 0x18040E7B0
        public GameObject _Start_b__107_37()
        {
            return this.CreatePooledItemTimeout(this.tumbleweedBreak, this.tumbleweedBreakPool, this.maxBonkPrefabs, 0.6f);
        }

        // RVA: 0x40E890 VA: 0x18040E890
        public GameObject _Start_b__107_39()
        {
            return this.CreatePooledItemTimeout(this.quinMaskFx, this.quinMaskPool, this.itemFxPoolSizes, 0.5f);
        }

        // RVA: 0x40E9C0 VA: 0x18040E9C0
        public GameObject _Start_b__107_40()
        {
            return this.CreatePooledItemTimeout(this.snekFx, this.snekPool, this.itemFxPoolSizes, 0.8f);
        }
    }
}
