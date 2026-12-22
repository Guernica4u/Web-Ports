// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5744

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __RawAddr;

namespace Assets.Scripts.Game.MapGeneration
{

    [Serializable]
    public partial class RandomMapObject
    {
        public int amount = 10; // 0x10
        public int maxAmount; // 0x14
        public float checkRadius; // 0x18
        public float scaleMin; // 0x1c
        public float scaleMax; // 0x20
        public float maxSlopeAngle; // 0x24
        public float upOffset; // 0x28
        public GameObject[] prefabs; // 0x30
        public Vector3 randomRotationVector; // 0x38
        public bool alignWithNormal; // 0x44
        // RVA: 0x4810F0 VA: 0x1804810F0
        public int GetAmount()
        {
            if (this.maxAmount == 0)
            {
                int num1 = this.amount;
                return num1;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
            if (MyRandom.random == null)
            {
                throw new NullReferenceException();
            }
            int num2 = this.maxAmount;
            int num3 = this.amount;
            int num4 = MyRandom.random.Next(num3, num2 + 1);
            return num4;
        }
        // RVA: 0x481180 VA: 0x180481180
        public RandomMapObject() : base()
        {
            unsafe
            {
                this.randomRotationVector.x = 0.0f;
                this.checkRadius = 0.5f;
                this.scaleMin = 0.75f;
                this.scaleMax = 1.25f;
                this.maxSlopeAngle = 90.0f;
                { this.randomRotationVector.y = 1f; this.randomRotationVector.z = default; }
            }
        }
    }
}
