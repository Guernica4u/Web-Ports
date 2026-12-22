// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5539

using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Managers
{

    public partial class ParticleSpawner : MonoBehaviour
    {
        // RVA: 0x4277E0 VA: 0x1804277E0
        public static GameObject SpawnParticles(GameObject particles, Vector3 position, Quaternion rotation)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(Object).TypeHandle);
                Quaternion quaternion1 = rotation;
                var obj6 = position.x;
                float real1 = position.z;
                float real2 = position.x;
                float real3 = position.y;
                float real4 = position.x;
                float real5 = position.y;
                GameObject gameObject1 = Object.Instantiate<GameObject>(particles, new Vector3 { x = real2, y = real3, z = real1 }, quaternion1);
                return gameObject1;
            }
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public ParticleSpawner() : base()
        {
            {} return;
        }
    }
}
