// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5551

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public partial class EnemyScanContainer
    {
        public float range; // 0x10
        public float time; // 0x14
        public Vector3 position; // 0x18
        public const float distThreshold = 2.0f;
        public const float distThresholdSqr = 4.0f;
        public const float timeThreshold = 0.04f;
        public const float rangeThreshold = 1.0f;
        // RVA: 0x41B000 VA: 0x18041B000
        public EnemyScanContainer(Vector3 position, float time, float range) : base()
        {
            float real1 = position.x;
            float real2 = position.y;
            this.position.x = real1;
            this.position.y = real2;
            this.time = time;
            this.range = range;
            float real3 = position.z;
            this.position.z = real3;
        }
        // RVA: 0x41AFE0 VA: 0x18041AFE0
        public void Set(Vector3 position, float time, float range)
        {
            float real1 = position.x;
            float real2 = position.y;
            this.position.x = real1;
            this.position.y = real2;
            float real3 = position.z;
            this.position.z = real3;
            this.time = time;
            this.range = range;
        }
        // RVA: 0x41AEB0 VA: 0x18041AEB0
        public bool IsEqual(Vector3 pos, float t, float range)
        {
            float real1 = (pos.x - this.position.x) * (pos.x - this.position.x);
            float real2 = (pos.y - this.position.y) * (pos.y - this.position.y) + (pos.x - this.position.x) * (pos.x - this.position.x) + (pos.z - this.position.z) * (pos.z - this.position.z);
            if (((4.0f) > ((pos.y - this.position.y) * (pos.y - this.position.y) + real1 + (pos.z - this.position.z) * (pos.z - this.position.z))) == false)
            {
                return false;
            }
            float real3 = this.time;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            if (((0.04f) > (global::WebPort.Raw.Abs(t - real3))) == false)
            {
                return false;
            }
            float real4;
            if (1 != 0)
            {
                real4 = this.range;
            }
            else
            {
                float real5 = this.range;
                real4 = real5;
            }
            return (1.0f > (global::WebPort.Raw.Abs(real4 - range))) == true;
        }
        // RVA: 0x41AE60 VA: 0x18041AE60
        public bool IsEqual(EnemyScanContainer other)
        {
            unsafe
            {
                if (other == null)
                {
                    throw new NullReferenceException();
                }
                var obj1 = other.position.x;
                float real1 = other.position.z;
                float real2 = other.position.x;
                float real3 = other.position.y;
                float real4 = other.position.x;
                float real5 = other.position.y;
                bool flag1 = this.IsEqual(new Vector3 { x = real2, y = real3, z = real1 }, other.time, other.range);
                return flag1;
            }
        }
    }
}
