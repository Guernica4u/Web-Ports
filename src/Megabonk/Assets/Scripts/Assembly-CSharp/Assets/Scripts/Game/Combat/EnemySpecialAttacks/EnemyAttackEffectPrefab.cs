// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5754

using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{

    public partial class EnemyAttackEffectPrefab : MonoBehaviour
    {
        public EEnemyAttack eAttack; // 0x20
        public float aliveTime; // 0x24
        [global::System.NonSerialized] public float returnTime; // 0x28
        // RVA: 0x4708C0 VA: 0x1804708C0
        public void OnEnable()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.returnTime = MyTime.time + this.aliveTime;
        }
        // RVA: 0x470920 VA: 0x180470920
        public void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (((MyTime.time) > (this.returnTime)) == false)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
            PoolManager poolManager1 = PoolManager.Instance;
            if (poolManager1 == null)
            {
                throw new NullReferenceException();
            }
            poolManager1.ReturnEnemyAttackFx(this); return;
        }
        // RVA: 0x4709D0 VA: 0x1804709D0
        public EnemyAttackEffectPrefab() : base()
        {
            this.aliveTime = 1.0f;
            {} return;
        }
    }
}
