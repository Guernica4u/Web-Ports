using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5615

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemCactus : ItemBase
    {
        [global::System.NonSerialized] public float damagePerAmount; // 0x30
        [global::System.NonSerialized] public int numProjectilesPerAmount; // 0x34
        [global::System.NonSerialized] public float damage; // 0x38
        [global::System.NonSerialized] public int numProjectiles; // 0x3c
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public List<Vector3> projectileDirections; // 0x40
        public static RaycastHit[] raycastBuffer; // static @0x8
        // RVA: 0x43C730 VA: 0x18043C730 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.numProjectilesPerAmount;
            int num2 = this.amount;
            this.numProjectiles = num1 * num2 + 1;
            float real1 = (float)(this.amount) * this.damagePerAmount;
            this.damage = real1;
        }
        // RVA: 0x43C5E0 VA: 0x18043C5E0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnTakeDamage);
            Delegate delegate1 = Delegate.Combine(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
        }
        // RVA: 0x43C350 VA: 0x18043C350 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnTakeDamage);
            Delegate delegate1 = Delegate.Remove(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
        }
        // RVA: 0x43C750 VA: 0x18043C750
        public void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool isShieldDamage)
        {
            float damage = this.damage;
            float thorns = PlayerStats.GetStat(EStat.Thorns);
            GameObject fx = PoolManager.Instance.cactusPool.Get();
            if (fx != null)
            {
                fx.transform.position = MyPlayer.Instance.transform.position;
                fx.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
                ParticleSystem ps = fx.GetComponent<ParticleSystem>();
                ParticleSystem.EmissionModule emission = ps.emission;
                int burstCount = Mathf.Clamp(this.numProjectiles, 3, 40);
                ParticleSystem.Burst burst = emission.GetBurst(0);
                burst.count = new ParticleSystem.MinMaxCurve((float)burstCount);
                emission.SetBurst(0, burst);
            }
            this.projectileDirections.Clear();
            Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward;
            Vector3 up = MyPlayer.Instance.playerRenderer.transform.up;
            int count = Mathf.Clamp(this.numProjectiles, 2, 50);
            float angleStep = 360f / (float)count;
            for (int i = 0; i < count; i++)
            {
                this.projectileDirections.Add(Quaternion.AngleAxis((float)i * angleStep, up) * forward);
            }
            float procDamage = damage + thorns;
            foreach (Vector3 direction in this.projectileDirections)
            {
                Vector3 origin = MyPlayer.Instance.transform.position;
                int layerMask = (int)GameManager.Instance.whatIsEnemy;
                int hitCount = Physics.SphereCastNonAlloc(origin, 0.5f, direction, ItemCactus.raycastBuffer, 15f, layerMask);
                for (int j = 0; j < hitCount; j++)
                {
                    RaycastHit hit = ItemCactus.raycastBuffer[j];
                    if (!EnemyManager.Instance.GetEnemy(hit.collider, out Enemy enemy)) continue;
                    DamageContainer procDc = WeaponUtility.GetDamageContainer(null, procDamage, 0.5f, ItemCactus.damageSource, direction, enemy);
                    enemy.DamageFromPlayerOther(procDc);
                    EffectManager.Instance.EnemyHitEffect(enemy.GetCenterPosition(), Vector3.zero, true, ItemCactus.damageSource, null, true);
                }
            }
        }
        // RVA: 0x43D2D0 VA: 0x18043D2D0
        public ItemCactus(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damagePerAmount = 5.0f;
            this.numProjectilesPerAmount = 2;
            List<Vector3> list11 = new List<Vector3>();
            this.projectileDirections = list11;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x43C4A0 VA: 0x18043C4A0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.Thorns);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj9 = dictionary21;
                        if (obj9 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary21;
                        if (localizedString != null)
                        {
                            return localizedString.GetLocalizedString(objectArray1); /* tail */
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x43D200 VA: 0x18043D200
        static ItemCactus()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.Cactus).ToString();
            ItemCactus.damageSource = text1;
            RaycastHit[] raycastHitArray1 = new RaycastHit[1];
            ItemCactus.raycastBuffer = raycastHitArray1;
        }
    }
}
