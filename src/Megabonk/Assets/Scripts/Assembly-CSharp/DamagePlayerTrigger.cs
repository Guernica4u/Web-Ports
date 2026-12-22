// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4695

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DamagePlayerTrigger : MonoBehaviour
{
    [global::System.NonSerialized] public Enemy enemy; // 0x20
    public float activeTime; // 0x28
    [global::System.NonSerialized] public float stopTime; // 0x2c
    [global::System.NonSerialized] public bool done; // 0x30
    // RVA: 0x48C000 VA: 0x18048C000
    public void Awake()
    {
    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
    this.stopTime = MyTime.time + this.activeTime;
    }
    // RVA: 0x3734A0 VA: 0x1803734A0
    public void Set(Enemy enemy)
    {
    this.enemy = enemy;
    }
    // RVA: 0x48C060 VA: 0x18048C060
    public void OnTriggerEnter(Collider other)
    {
    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
    float real1 = MyTime.time;
    if ((real1 >= this.stopTime) == true)
    {
        this.enabled = false;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(this); return;
    }
    else
    {
        if (this.done)
        {
            return;
        }
        if (other != null)
        {
            GameObject gameObject1 = other.gameObject;
            if (gameObject1 != null)
            {
                int num1 = gameObject1.layer;
                int num2 = LayerMask.NameToLayer("Player");
                if (num1 != num2)
                {
                    return;
                }
                this.done = true;
                DamageContainer damageContainer1 = new DamageContainer(0f, "Unknown");
                if (this.enemy == null)
                {
                    var obj17 = this.enemy;
                }
                else
                {
                    EnemyData enemyData1 = this.enemy.__field_enemyData;
                    if (enemyData1 != null)
                    {
                        float real2 = enemyData1.GetDamage();
                        if (damageContainer1 != null)
                        {
                            damageContainer1.damage = real2;
                            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                            MyPlayer myPlayer1 = MyPlayer.Instance;
                            if (myPlayer1 != null)
                            {
                                Transform transform1 = myPlayer1.transform;
                                if (transform1 != null)
                                {
                                    Vector3 vector31 = transform1.position;
                                    float real3 = vector31.y;
                                    float real4 = vector31.z;
                                    float real5 = vector31.x;
                                    Transform transform2 = this.transform;
                                    if (transform2 != null)
                                    {
                                        vector31 = transform2.position;
                                        if (this.enemy == null)
                                        {
                                            float real6 = vector31.z;
                                            float real7 = vector31.y;
                                            float real8 = vector31.x;
                                            Enemy enemy1 = this.enemy;
                                            float real9 = vector31.x;
                                            float real10 = vector31.y;
                                            float real11 = vector31.z;
                                        }
                                        else
                                        {
                                            float real12 = this.enemy.__field_meshHeight;
                                            float real13 = real12 * Vector3.up.y * 0.5f;
                                            float real14 = real12 * Vector3.up.z * 0.5f;
                                            float real15 = real5 - (vector31.x - (this.enemy.__field_meshHeight * Vector3.up * 0.5f).x);
                                            float real16 = real3 - (vector31.y - real13);
                                            float real17 = real4 - (vector31.z - real14);
                                            float real18 = real3 - (vector31.y - real12 * Vector3.up.y * 0.5f);
                                            float real19 = real4 - (vector31.z - real12 * Vector3.up.z * 0.5f);
                                            float real20 = vector31.x - (this.enemy.__field_meshHeight * Vector3.up * 0.5f).x;
                                            float real21 = vector31.y - real12 * Vector3.up.y * 0.5f;
                                            float real22 = vector31.z - real12 * Vector3.up.z * 0.5f;
                                            float real23 = real5 - (vector31.x - (this.enemy.__field_meshHeight * Vector3.up * 0.5f).x);
                                            Vector3 vector32 = new Vector3 { x = real15, y = real16, z = real17 };
                                            Vector3 vector33 = vector32.normalized;
                                            real15 = vector33.x + Vector3.up.x;
                                            real16 = vector33.y + Vector3.up.y;
                                            real17 = vector33.z + Vector3.up.z;
                                            float real24 = vector33.z;
                                            float real25 = vector33.y;
                                            float real26 = vector33.x;
                                            float real27 = vector33.x + Vector3.up.x;
                                            float real28 = vector33.y + Vector3.up.y;
                                            float real29 = vector33.z + Vector3.up.z;
                                            Vector3 vector34 = new Vector3 { x = real15, y = real16, z = real17 };
                                            vector33 = vector34.normalized;
                                            float real30 = vector33.x;
                                            float real31 = vector33.x;
                                            float real32 = vector33.y;
                                            float real33 = vector33.y;
                                            damageContainer1.direction.x = real31;
                                            damageContainer1.direction.y = real33;
                                            float real34 = vector33.z;
                                            damageContainer1.direction.z = real34;
                                            damageContainer1.knockback = 35.0f;
                                            object obj27 = null;
                                            RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                                            Debug.Break();
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    }
    // RVA: 0x35EAB0 VA: 0x18035EAB0
    public DamagePlayerTrigger() : base()
    {
    this.activeTime = 0.4f;
    {} return;
    }
}
