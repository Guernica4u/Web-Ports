using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5368

using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Utility
{

    public partial class RaycastUtility
    {
        public static Collider[] coneCastBuffer; // static @0x0
        // RVA: 0x3C6560 VA: 0x1803C6560
        public static Vector3 RayToGround(Vector3 pos, float maxDistance = 9999.0f) => RayToGround(pos, GameManager.Instance.whatIsGround, maxDistance);
        // RVA: 0x3C6380 VA: 0x1803C6380
        public static Vector3 RayToGround(Vector3 pos, LayerMask layerMask, float maxDistance = 9999.0f)
            => Physics.Raycast(new Ray(pos, Vector3.down), out RaycastHit hit, maxDistance, layerMask) && hit.collider.gameObject.name != "WorldCollider" ? hit.point : pos;
        // RVA: 0x3C56E0 VA: 0x1803C56E0
        public static List<Collider> ConeCastAll(Vector3 origin, Vector3 direction, float maxDistance, float coneAngle)
        {
            Vector3 dir = VectorExtensions.XZVector(direction).normalized;
            var res = new List<Collider>();
            int n = EnemyTargeting.GetEnemiesInRadiusSafe(null, origin, maxDistance, out Collider[] found);
            for (int i = 0; i < n; i++)
                if (found[i] && Vector3.Angle(VectorExtensions.XZVector(found[i].transform.position - origin), dir) < coneAngle * 0.5f) res.Add(found[i]);
            return res;
        }
        // RVA: 0x3C5C80 VA: 0x1803C5C80
        public static HashSet<Collider> ConeCastNew(Vector3 origin, Vector3 direction, float distance, float coneAngle)
        {
            var res = new HashSet<Collider>();
            foreach (ConeSphere s in GetConecastPositions(origin, direction, distance, coneAngle))
            {
                int n = Physics.OverlapSphereNonAlloc(s.pos, s.radius, coneCastBuffer, GameManager.Instance.whatIsEnemy);
                for (int i = 0; i < n; i++) res.Add(coneCastBuffer[i]);
            }
            return res;
        }
        // RVA: 0x3C5FD0 VA: 0x1803C5FD0
        public static List<ConeSphere> GetConecastPositions(Vector3 pos, Vector3 dir, float dist, float coneAngle)
        {
            float end = Mathf.Tan(coneAngle * Mathf.Deg2Rad) * dist;
            float grow = Mathf.Min((end - 1f) / dist, 0.95f); // the original never ends for a cone of 45 degrees or more
            var res = new List<ConeSphere> { new ConeSphere(pos, 1f) };
            float d = 2f / (1f - grow);
            while (d < dist)
            {
                float r = d * grow + 1f;
                res.Add(new ConeSphere(pos + dir * d, r));
                d += Mathf.Max(0.1f, 2f * r / (1f - grow));
            }
            res.Add(new ConeSphere(pos + dir * dist, end));
            return res;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public RaycastUtility() : base()
        {
        }
        // RVA: 0x3C67A0 VA: 0x1803C67A0
        static RaycastUtility()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            Collider[] colliderArray1 = new Collider[EnemyManager.maxNumEnemiesPooled];
            RaycastUtility.coneCastBuffer = colliderArray1;
        }

        public partial struct ConeSphere
        {
            public Vector3 pos; // 0x10
            public float radius; // 0x1c
            // RVA: 0x3BD1A0 VA: 0x1803BD1A0
            public ConeSphere(Vector3 position, float radius)
            {
                float real1 = position.x;
                float real2 = position.y;
                this.pos.x = real1;
                this.pos.y = real2;
                float real3 = position.z;
                this.pos.z = real3;
                this.radius = radius;
            }
        }
    }
}
