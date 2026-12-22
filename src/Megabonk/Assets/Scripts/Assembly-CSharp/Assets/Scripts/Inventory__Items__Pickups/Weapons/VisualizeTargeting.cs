// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5553

using Assets.Scripts.Actors.Enemies;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public partial class VisualizeTargeting : MonoBehaviour
    {
        [global::System.NonSerialized] public Enemy target; // 0x20
        // RVA: 0x430D50 VA: 0x180430D50
        public void FixedUpdate()
        {
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real1 = vector31.z;
            float real2 = vector31.y;
            float real3 = vector31.x;
            float real4 = vector31.x;
            float real5 = vector31.y;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
            Enemy enemy1 = EnemyTargeting.GetEnemy(new Vector3 { x = real4, y = real5, z = real1 }, 100.0f, 0, true, null);
            this.target = enemy1;
        }
        // RVA: 0x430E20 VA: 0x180430E20
        public void Update()
        {
            Enemy enemy1 = this.target;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemy1 == null)
            {
                return;
            }
            if (this.target == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.target.IsDead()))
            {
                return;
            }
            this.target = null;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public VisualizeTargeting() : base()
        {
            {} return;
        }
    }
}
