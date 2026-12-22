using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5379

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Actors.Enemies
{

    public partial class EnemySpawnParticles : MonoBehaviour
    {
        public RandomSfx audio; // 0x20
        public ParticleSystem ps; // 0x28
        // RVA: 0x3C1CD0 VA: 0x1803C1CD0
        public void Set(Enemy enemy)
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                Transform transform1 = this.transform;
                if (enemy != null)
                {
                    Vector3 vector31 = enemy.GetFeetPosition();
                    if (transform1 == null)
                    {
                        float real1 = vector31.z;
                        float real2 = vector31.y;
                        float real3 = vector31.x;
                    }
                    else
                    {
                        object obj10;
                        float real4 = vector31.z;
                        float real5 = vector31.z;
                        float real6 = vector31.y;
                        float real7 = vector31.x;
                        float real8 = vector31.x;
                        float real9 = vector31.y;
                        transform1.position = new Vector3 { x = real7, y = real6, z = real5 };
                        if (this.ps == null)
                        {
                            obj10 = this.ps;
                        }
                        else
                        {
                            this.ps.Play();
                            if (this.audio == null)
                            {
                                obj10 = this.audio;
                            }
                            else
                            {
                                this.audio.Play(0f, 1.0f);
                                this.Invoke("Release", 2.0f); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3C1B00 VA: 0x1803C1B00
        public void Release()
        {
            this.gameObject.SetActive(false);
            Assets.Scripts.Objects.Pooling.PoolManager.Instance.enemySpawnFxPool.Release(this.gameObject);
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public EnemySpawnParticles() : base()
        {
            {} return;
        }
    }
}
