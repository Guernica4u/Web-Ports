// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5755

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{

    public partial class EnemyAttackPrefabAnimation : MonoBehaviour
    {
        public AnimationCurve animationCurveScale; // 0x20
        public float animationDuration; // 0x28
        [global::System.NonSerialized] public Vector3 defaultSize; // 0x2c
        [global::System.NonSerialized] public float animationTime; // 0x38
        // RVA: 0x4709E0 VA: 0x1804709E0
        public void Awake()
        {
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.localScale;
            float real1 = vector31.x;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.y;
            this.defaultSize.x = real2;
            this.defaultSize.y = real4;
            float real5 = vector31.z;
            this.defaultSize.z = real5;
        }
        // RVA: 0x470A20 VA: 0x180470A20
        public void Update()
        {
            float real1 = this.animationTime;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real2 = MyTime.deltaTime / this.animationDuration + real1;
            AnimationCurve animationCurve1 = this.animationCurveScale;
            this.animationTime = real2;
            float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
            if (animationCurve1 != null)
            {
                float real4 = animationCurve1.Evaluate(real3);
                Transform transform1 = this.transform;
                float real5 = real4 * this.defaultSize.x;
                float real6 = real4 * this.defaultSize.y;
                float real7 = real4 * this.defaultSize.z;
                if (transform1 != null)
                {
                    float real11 = real4 * this.defaultSize.z;
                    transform1.localScale = new Vector3 { x = real5, y = real6, z = real7 };
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x470B10 VA: 0x180470B10
        public EnemyAttackPrefabAnimation() : base()
        {
            this.animationDuration = 1.0f;
            {} return;
        }
    }
}
