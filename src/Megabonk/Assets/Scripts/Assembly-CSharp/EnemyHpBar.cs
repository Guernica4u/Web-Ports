// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4991

using Assets.Scripts.Actors.Enemies;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class EnemyHpBar : MonoBehaviour
{
    public Transform hpBar; // 0x20
    [global::System.NonSerialized] public Enemy enemy; // 0x28
    // RVA: 0x375D60 VA: 0x180375D60
    public void Set(Enemy enemy)
    {
        this.enemy = enemy;
    }
    // RVA: 0x533520 VA: 0x180533520
    public void Update()
    {
        Enemy enemy1 = this.enemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemy1 == null))
        {
            object obj4;
            if (this.enemy == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.enemy.IsDeadOrDyingNextFrame()))
            {
                Enemy enemy2;
                Transform transform1 = this.transform;
                if (this.enemy == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = this.enemy.GetHeadPosition();
                float real1 = (Vector3.up * 1.2f).x + vector31.x;
                float real2 = Vector3.up.y * 1.2f + vector31.y;
                float real3 = Vector3.up.z * 1.2f + vector31.z;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                float real10 = (Vector3.up * 1.2f).x + vector31.x;
                float real11 = (Vector3.up * 1.2f).x + vector31.x;
                float real12 = (Vector3.up * 1.2f).y;
                float real13 = (Vector3.up * 1.2f).z;
                transform1.position = new Vector3 { x = real10, y = real2, z = real3 };
                if (this.enemy == null)
                {
                    throw new NullReferenceException();
                }
                float real14 = this.enemy.__field_hp / this.enemy.maxHp;
                if (this.hpBar == null)
                {
                    throw new NullReferenceException();
                }
                this.hpBar.localScale = new Vector3 { x = real14, y = 1.0f, z = 1.0f };
                return;
            }
        }
        GameObject gameObject1 = this.gameObject;
        UnityEngine.Object.Destroy(gameObject1); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public EnemyHpBar() : base()
    {
        {} return;
    }
}
