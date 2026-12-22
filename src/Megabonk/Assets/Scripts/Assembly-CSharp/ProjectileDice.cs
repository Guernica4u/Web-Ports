using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4816

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileDice : ProjectileBasic
{
    public float explosionRadius; // 0x70
    public GameObject diceFx; // 0x78
    public GameObject diceFx6; // 0x80
    public RotateObjectRandomly rotator; // 0x88
    [global::System.NonSerialized] public float fxCooldown; // 0x90
    [global::System.NonSerialized] public float maxScale; // 0x94
    [global::System.NonSerialized] public int diceRoll; // 0x98
    public static Action A_RollSix; // static @0x0
    [global::System.NonSerialized] public string explosionFxName; // 0xa0
    [global::System.NonSerialized] public string explosionFxName6; // 0xa8
    // RVA: 0x4E8C30 VA: 0x1804E8C30 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        this.currentTarget = null;
        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.direction = (enemy.GetCenterPosition() - this.transform.position).normalized;
        this.rotator.FindNewRotation();
        this.diceRoll = MyRandom.random.Next(1, 7);
        if (this.transform.localScale.x > this.maxScale)
            this.transform.localScale = this.maxScale * Vector3.one;
        return true;
    }
    // RVA: 0x4E83A0 VA: 0x1804E83A0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        if (collider != null && collider.gameObject != null)
        {
            int layer = collider.gameObject.layer;
            if (((int)GameManager.Instance.whatIsProjectileRaycast & (1 << layer)) == 0) return false;
            this.Hitscan(collider);
            this.ProjectileDone();
            return true;
        }
        return false;
    }
    // RVA: 0x4E8460 VA: 0x1804E8460
    public void Hitscan(Collider collider)
    {
        int diceRoll = this.diceRoll;
        float damage = this.weaponBase.GetValue(EStat.DamageMultiplier);
        float radius = this.explosionRadius * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
        float forcedDamage = damage + (float)diceRoll;
        bool first = true;
        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, forcedDamage);
            damageContainer.element = EElement.Neutral;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(colliders[i].ClosestPoint(this.transform.position), damageContainer.direction, true, first);
            first = false;
        }

        if (!FxUtility.weaponCooldowns.ContainsKey(this.weaponBase.weaponData.eWeapon))
            FxUtility.weaponCooldowns.Add(this.weaponBase.weaponData.eWeapon, 0f);
        if (MyTime.time > FxUtility.weaponCooldowns[this.weaponBase.weaponData.eWeapon])
        {
            FxUtility.weaponCooldowns[this.weaponBase.weaponData.eWeapon] = MyTime.time + this.fxCooldown;
            GameObject prefab = this.diceRoll == 6 ? this.diceFx6 : this.diceFx;
            string fxName = this.diceRoll == 6 ? this.explosionFxName : this.explosionFxName6;
            GameObject fx = PoolManager.Instance.GetProjectileDoneFx(fxName, prefab);
            if (fx != null) fx.transform.position = this.transform.position;
        }

        if (this.diceRoll == 6)
        {
            Action action = ProjectileDice.A_RollSix;
            if (action != null) action.Invoke();
        }
    }
    // RVA: 0x4E8F90 VA: 0x1804E8F90
    public ProjectileDice() : base()
    {
        this.explosionRadius = 5.0f;
        this.fxCooldown = 0.06f;
        this.maxScale = 2.5f;
        this.explosionFxName = "diceFx";
        this.explosionFxName6 = "diceFx6";
    }
}
