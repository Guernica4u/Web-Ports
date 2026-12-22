// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5376

using Assets.Scripts.Actors.Enemies;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Actors.Enemies
{

    public static partial class EnemyBehaviour
    {
        // RVA: 0x3BE480 VA: 0x1803BE480
        public static void DeathBehaviour(Enemy enemy)
        {
            object obj2;
            if (enemy != null)
            {
                goto L_1803be549;
            }
            L_1803be548:
            throw new NullReferenceException();
            L_1803be549:
            EnemyData enemyData1 = enemy.__field_enemyData;
            if (enemyData1 == null)
            {
                throw new NullReferenceException();
            }
            if ((enemy.__field_enemyData).enemyName == EEnemy.BoomerSpider)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                HashSet<Enemy> hashSet11 = EffectManager.Instance.currentlyExplodingEnemy;
                if (hashSet11 == null)
                {
                    throw new NullReferenceException();
                }
                if (hashSet11.Contains(enemy))
                {
                    return;
                }
            }
            if (enemy.dissolve == null)
            {
                throw new NullReferenceException();
            }
            enemy.dissolve.enabled = true;
            if (enemy.dissolve == null)
            {
                throw new NullReferenceException();
            }
            enemy.dissolve.StartDissolve(); return;
        }
        // RVA: 0x3BE550 VA: 0x1803BE550
        public static void FixedUpdate(Enemy enemy)
        {
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    if ((enemy.__field_enemyData).enemyName != EEnemy.BoomerSpider)
                    {
                        return;
                    }
                    if (enemy.enemyMovement == null)
                    {
                        var obj2 = enemy.enemyMovement;
                    }
                    else
                    {
                        if (((5.0f) > (enemy.enemyMovement.distanceToTarget)) == false)
                        {
                            var obj3 = enemy.enemyMovement;
                            return;
                        }
                        if (enemy.IsDeadOrDyingNextFrame())
                        {
                            return;
                        }
                        enemy.DiedNextFrame();
                        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                        if (EffectManager.Instance == null)
                        {
                            var obj4 = EffectManager.Instance;
                        }
                        else
                        {
                            EffectManager.Instance.ExploderEnemy(enemy); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
}
