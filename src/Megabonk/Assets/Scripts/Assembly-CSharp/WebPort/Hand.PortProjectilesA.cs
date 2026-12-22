using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
public partial class ProjectileBanana : ProjectileBase
{
}

public partial class ProjectileBluetooth : ProjectileBase
{
}

public partial class ProjectileCringeSword : ProjectileBase
{
}

public partial class ProjectileWhirlwind : ProjectileBase
{
}

public partial class ProjectileSniper : ProjectileBase
{
}

public partial class ProjectileDragonsBreath : ConstantAttack
{
}

public partial class ProjectilePoisonFlask : ProjectileBase
{

    private bool PjA_InitBallistic(int projectileIndex)
    {
        this.transform.localScale = Vector3.one;
        this.projectileRadius = this.defaultProjectileRadius;
        Vector3 playerPosition = MyPlayer.Instance.transform.position;
        this.transform.position = playerPosition;
        this.rb.MovePosition(playerPosition);

        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        float speed = Mathf.Min(this.projectileSpeed, this.maxProjectileSpeed);
        float gravity = Mathf.Abs(Physics.gravity.y);

        Vector3 targetPosition = enemy.GetCenterPosition();
        Vector3 enemyVelocity = enemy.enemyMovement.rb.velocity;
        Vector3 toTarget = targetPosition - this.transform.position;
        float distance = toTarget.magnitude;
        float travelTime = distance / speed;

        Vector3 horizontal = new Vector3(travelTime * enemyVelocity.x + toTarget.x, 0f, travelTime * enemyVelocity.z + toTarget.z);
        float horizontalDistance = horizontal.magnitude;
        Vector3 horizontalDir = horizontal.normalized;

        float verticalOffset = travelTime * enemyVelocity.y + toTarget.y;
        float discriminant = speed * speed * (speed * speed) - ((verticalOffset + verticalOffset) * (speed * speed) + gravity * horizontalDistance * horizontalDistance) * gravity;

        float angle;
        if (discriminant >= 0f)
        {
            float root = Mathf.Sqrt(discriminant);
            float angle1 = Mathf.Atan((root + speed * speed) / (gravity * horizontalDistance));
            float angle2 = Mathf.Atan((speed * speed - root) / (gravity * horizontalDistance));
            angle = Mathf.Min(angle1, angle2);
        }
        else
        {
            angle = 0.17453292f;
        }

        float cos = Mathf.Cos(angle);
        this.rb.velocity = new Vector3(horizontalDir.x * (cos * speed), Mathf.Sin(angle) * speed, horizontalDir.z * (cos * speed));
        return true;
    }
}

public partial class ProjectileDice : ProjectileBasic
{
}

public partial class ProjectileHeroSword : ProjectileBase
{
}

public partial class ProjectileShotgun : ProjectileBase
{
}

public partial class ProjectileScythe : ProjectileBase
{
}

public partial class ProjectileExploding : ProjectileBasic
{
}

public partial class ProjectileBlackHole : ProjectileBase
{
}

public partial class RotatingProjectiles : MonoBehaviour
{
}
