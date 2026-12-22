using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; lost values and conditions were read from the machine code.
namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponBase
    {
        // asm 0x432110..: the offer is appended first, level is always incremented (also for a null or
        // empty offer), then every modifier of the offer updates its stat.
        public void Upgrade(List<StatModifier> upgradeOffer)
        {
            if (upgradeOffer != null && upgradeOffer.Count > 0)
            {
                this.upgrades.Add(upgradeOffer);
            }
            this.level += 1;
            if (upgradeOffer == null)
            {
                return;
            }
            foreach (StatModifier statModifier in upgradeOffer)
            {
                this.UpdateStat(statModifier.stat);
            }
        }
    }

    public static partial class WeaponUtility
    {
        // asm 0x4353C0: weaponStats[12] * PlayerStats.GetStat(12); the loop over the already spent
        // bounces is an idempotent Mathf.Max(..., 1), kept to mirror the original control flow.
        public static float GetDamageProjectile(ProjectileBase projectile)
        {
            float num = projectile.weaponBase.weaponStats[EStat.DamageMultiplier] * PlayerStats.GetStat(EStat.DamageMultiplier);
            for (int i = 0; i < projectile.bounces; i++)
            {
                num = Mathf.Max(num, 1f);
            }
            return num;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks
{
    public partial class WeaponAttack
    {
        // asm 0x4506F0: spawn range check against the *player* position, then place the pooled
        // projectile at player position + Vector3.up * spawnOffset.y (only the y offset is used here;
        // the x/z offsets are applied by the projectile's own TryInit).
        public virtual void SpawnProjectile(int projectileIndex)
        {
            float weaponRange = WeaponUtility.GetWeaponRange(this.weaponBase);
            if (this.weaponBase.weaponData.onlySpawnWhenCloseEnemies)
            {
                this.reuseContainer.Set(this.transform.position, MyTime.time, weaponRange);
                if (!this.reuseContainer.IsEqual(this.lastCheckSphere))
                {
                    this.lastCheckSphere.Set(this.reuseContainer.position, this.reuseContainer.time, this.reuseContainer.range);
                    int enemiesInRadius = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, weaponRange, out Collider[] _);
                    this.lastWasSkip = enemiesInRadius == 0;
                    if (enemiesInRadius == 0)
                    {
                        return;
                    }
                }
                else if (this.lastWasSkip)
                {
                    return;
                }
            }

            ProjectileBase projectile = PoolManager.Instance.GetProjectile(this);
            if (projectile == null)
            {
                return;
            }

            projectile.gameObject.SetActive(true);
            Vector3 prefabScale = this.prefabProjectile.transform.localScale;
            float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * this.projectileSizeMultiplier - this.projectileSizeMultiplier + 1f;
            projectile.transform.localScale = prefabScale * sizeMultiplier;
            projectile.transform.rotation = this.player.playerMovement.orientation.rotation;
            projectile.transform.position = this.player.transform.position + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;

            projectile.Set(this.weaponBase, this, projectileIndex);
            this.A_SpawnedProjectile?.Invoke();
        }
    }
}
