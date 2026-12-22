using System.Collections;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5728

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Spawning
{

    public static partial class SpawnPositions
    {
        public static Vector3 INVALID_POS; // static @0x0
        public static RaycastHit[] spherecastBuffer; // static @0x10
        public static float nextFindBoundsTime; // static @0x18
        public static float minX; // static @0x1c
        public static float minZ; // static @0x20
        public static float maxX; // static @0x24
        public static float maxZ; // static @0x28
        public static List<RaycastHit> myRaycastAllBuffer; // static @0x30
        public static RaycastHit[] myRaycastAllArrayBuffer; // static @0x38
        public static string layerNoSpawnArea; // static @0x40
        public static string layerCameraIgnore; // static @0x48
        public static string layerWater; // static @0x50
        public static string layerObject; // static @0x58
        public static string layerGround; // static @0x60
        public static string tagIgnore; // static @0x68
        // RVA: 0x483380 VA: 0x180483380
        public static Vector3 GetEnemySpawnPosition(EnemyData enemyData, int attempts = 50, bool useDirectionBias = true, float maxDistance = 3.4028235e+38f)
        {
            Vector3 __ret = default;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = myPlayer1.GetSpawnDirectionBias();
            float real2 = (useDirectionBias) ? real1 : 0f;
            RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
            Vector3 vector31 = SpawnPositions.GetEnemySpawnPositionBiased(enemyData, real2, attempts, maxDistance);
            float real4 = vector31.x;
            float real5 = vector31.x;
            float real6 = vector31.y;
            float real7 = vector31.y;
            __ret.x = real5;
            __ret.y = real7;
            float real8 = vector31.z;
            __ret.z = real8;
            return __ret;
        }
        // RVA: 0x483BA0 VA: 0x180483BA0
        public static Vector3 GetPositionAroundPlayer(float maxDistance)
        {
            Vector3 __ret = default;
            RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
            Vector3 vector31 = SpawnPositions.GetEnemySpawnPositionBiased(null, 0f, 50, maxDistance);
            float real2 = vector31.x;
            float real3 = vector31.x;
            float real4 = vector31.y;
            float real5 = vector31.y;
            __ret.x = real3;
            __ret.y = real5;
            float real6 = vector31.z;
            __ret.z = real6;
            return __ret;
        }
        // RVA: 0x482E60 VA: 0x180482E60
        public static Vector3 GetEnemySpawnPositionTest(EnemyData enemyData, int attempts = 50)
        {
            Vector3 center = MyPlayer.Instance.transform.position;
            for (int i = 0; i < attempts; i++)
            {
                Vector3 from = center + RandomFlatDirection() * UnityEngine.Random.Range(10f, 30f) + Vector3.up * 999f;
                int n = Physics.SphereCastNonAlloc(from, 0.5f, Vector3.down, spherecastBuffer, 9999f, GameManager.Instance.whatIsGround);
                for (int h = 0; h < n; h++)
                    if (spherecastBuffer[h].collider.gameObject.layer == LayerMask.NameToLayer(layerGround)) return spherecastBuffer[h].point;
            }
            return INVALID_POS;
        }
        // RVA: 0x484150 VA: 0x180484150
        public static void GetSpawnDistances(out float min, out float max)
        {
            float real3;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.runTimer / 60.0f * 0.04f + 1.0f;
            float real2;
            if ((1.0f > real1) == true)
            {
                real3 = 1.0f;
                real2 = real3;
            }
            else if (((real1) > (2.0f)) == false)
            {
                real2 = real1;
            }
            else
            {
                real3 = 2.0f;
                real2 = real3;
            }
            min = real2 * 20.0f;
            max = real2 * 40.0f;
        }
        // RVA: 0x4815B0 VA: 0x1804815B0
        public static void FindBounds()
        {
            RsgController rsg = RsgController.Instance;
            if (GameManager.Instance.__field_isCrypt || (rsg != null && rsg.roomBoss.gameObject.activeInHierarchy))
            {
                maxX = maxZ = 9999f;
                minX = minZ = -9999f;
                return;
            }
            Vector3 p = MyPlayer.Instance.transform.position;
            maxX = Mathf.Max(MapInfo.mapBoundsUpper.x - 2f, p.x - 25f);
            minX = Mathf.Min(MapInfo.mapBoundsLower.x + 2f, p.x + 25f);
            maxZ = Mathf.Max(MapInfo.mapBoundsUpper.z - 2f, p.z - 25f);
            minZ = Mathf.Min(MapInfo.mapBoundsLower.z + 2f, p.z + 25f);
        }
        // RVA: 0x482390 VA: 0x180482390
        public static Vector3 GetEnemySpawnPositionBiased(EnemyData enemyData, float playerDirectionBias, int attempts = 50, float maxDistance = 3.4028235e+38f)
        {
            if (MyTime.time > nextFindBoundsTime)
            {
                nextFindBoundsTime = MyTime.time + 0.1f;
                FindBounds();
            }
            float bias = Mathf.Clamp(playerDirectionBias, 0f, 0.96f);
            GetSpawnDistances(out float min, out float max);
            min = Mathf.Min(min, maxDistance);
            max = Mathf.Min(max, maxDistance);
            Rigidbody rb = MyPlayer.Instance.playerMovement.rb;
            Vector3 center = rb.position + rb.velocity * Enemy.defaultTeleportTime;
            Vector3 dir = MyPlayer.Instance.averageMovingDirection.normalized;
            dir.y = 0f;
            if (dir == Vector3.zero)
            {
                dir = UnityEngine.Random.onUnitSphere;
                dir.y = 0f;
                dir = dir.normalized;
            }
            for (int i = 0; i < attempts; i++)
            {
                Vector3 d = VectorExtensions.XZVector(SampleBiasedDirection(dir, bias)).normalized;
                Vector3 p = center + d * UnityEngine.Random.Range(min, max) + Vector3.up * 999f;
                p.x = Mathf.Clamp(p.x, minX, maxX);
                p.z = Mathf.Clamp(p.z, minZ, maxZ);
                RaycastHit hit = FindHitClosestToPlayerY(MyRaycastAll(p, Vector3.down, GameManager.Instance.whatIsGroundAndObjects, 9999f, 10), out bool found, false);
                if (found) return hit.point;
            }
            return INVALID_POS;
        }
        // RVA: 0x484200 VA: 0x180484200
        public static RaycastHit[] MyRaycastAll(Vector3 origin, Vector3 dir, int layerMask, float maxDistance = 9999.0f, int maxHits = 10)
        {
            myRaycastAllBuffer.Clear();
            float travelled = 0f;
            while (myRaycastAllBuffer.Count < maxHits && travelled < maxDistance && Physics.Raycast(origin, dir, out RaycastHit hit, maxDistance - travelled, layerMask))
            {
                myRaycastAllBuffer.Add(hit);
                travelled += hit.distance + 0.01f;
                origin = hit.point + dir * 0.01f;
            }
            return myRaycastAllArrayBuffer = myRaycastAllBuffer.ToArray();
        }
        // RVA: 0x481F60 VA: 0x180481F60
        public static Vector3 GetEnemySpawnPositionAroundPoint(Vector3 pos, float minRadius, float maxRadius, int attempts = 50, bool onlyGround = false, float fromHeight = 999.0f)
        {
            for (int i = 0; i < attempts; i++)
            {
                Vector3 from = pos + RandomFlatDirection() * UnityEngine.Random.Range(minRadius, maxRadius) + Vector3.up * 999f;   // fromHeight is ignored in the original too
                LayerMask mask = onlyGround ? GameManager.Instance.whatIsGround : GameManager.Instance.whatIsGroundAndObjects;
                if (Physics.SphereCast(from, 0.5f, Vector3.down, out RaycastHit hit, 9999f, mask) && !hit.collider.gameObject.CompareTag(tagIgnore)) return hit.point;
            }
            return INVALID_POS;
        }
        // RVA: 0x4846A0 VA: 0x1804846A0
        public static Vector3 SampleBiasedDirection(Vector3 biasedTowards, float bias)
        {
            Vector3 __ret = default;
            unsafe
            {
                if ((0f >= bias) == true)
                {
                    Vector3 vector31 = UnityEngine.Random.onUnitSphere;
                    float real1 = vector31.x;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.y;
                    __ret.x = real2;
                    __ret.y = real4;
                    float real5 = vector31.z;
                    __ret.z = real5;
                }
                else if ((bias >= 1.0f) == true)
                {
                    float real6 = biasedTowards.x;
                    float real7 = biasedTowards.y;
                    __ret.x = real6;
                    __ret.y = real7;
                    float real8 = biasedTowards.z;
                    __ret.z = real8;
                    var obj10 = biasedTowards.x;
                }
                else
                {
                    float real9 = UnityEngine.Random.value;
                    float real10 = Mathf.Pow(real9, bias * 10.0f);
                    float real11 = (0f > real10) == true ? 0f : ((real10) > (1.0f)) == false ? real10 : 1.0f;
                    float real12 = UnityEngine.Random.Range(0f, 6.2831855f);
                    float real13 = Mathf.Acos(real11 * -2.0f + 1.0f);
                    float real14 = Mathf.Sin(real13);
                    float real15 = Mathf.Cos(real12);
                    float real16 = Mathf.Sin(real12);
                    float real17 = biasedTowards.z;
                    var obj13 = biasedTowards.x;
                    Vector3 vector32 = Vector3.forward;
                    float real21 = vector32.z;
                    float real22 = biasedTowards.x;
                    float real23 = biasedTowards.y;
                    float real24 = Vector3.forward.x;
                    float real25 = Vector3.forward.y;
                    float real26 = biasedTowards.x;
                    float real27 = biasedTowards.y;
                    Vector3 vector33 = Vector3.forward;
                    Quaternion quaternion1 = Quaternion.FromToRotation(new Vector3 { x = real24, y = real25, z = real21 }, new Vector3 { x = real22, y = real23, z = real17 });
                    float real28 = quaternion1.x;
                    float real29 = quaternion1.y;
                    float real30 = quaternion1.z;
                    float real31 = quaternion1.w;
                    float real32 = quaternion1.x;
                    float real33 = quaternion1.y;
                    float real34 = quaternion1.z;
                    float real35 = quaternion1.w;
                    Vector3 vector34 = new Quaternion { x = real28, y = real29, z = real30, w = real31 } * new Vector3 { x = real15 * real14, y = real16 * real14, z = real11 * -2.0f + 1.0f };
                    real21 = vector34.z;
                    float real36 = vector34.x;
                    float real37 = vector34.y;
                    float real38 = vector34.z;
                    float real39 = vector34.x;
                    float real40 = vector34.y;
                    Vector3 vector35 = new Vector3 { x = real36, y = real37, z = real38 };
                    vector34 = vector35.normalized;
                    float real41 = vector34.x;
                    float real42 = vector34.x;
                    float real43 = vector34.y;
                    float real44 = vector34.y;
                    __ret.x = real42;
                    __ret.y = real44;
                    float real45 = vector34.z;
                    __ret.z = real45;
                }
                return __ret;
            }
        }
        // RVA: 0x483B20 VA: 0x180483B20
        public static Vector3 GetPlayerMovementDirection()
        {
            Vector3 __ret = default;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            __ret.x = myPlayer1.averageMovingDirection.x;
            __ret.y = myPlayer1.averageMovingDirection.y;
            float real1 = myPlayer1.averageMovingDirection.z;
            __ret.z = real1;
            return __ret;
        }
        // RVA: 0x483C30 VA: 0x180483C30
        public static Vector3 GetPositionAroundPoint(Vector3 center, float minRadius, float maxRadius, float spherecastRadius, int attempts = 50)
        {
            for (int i = 0; i < attempts; i++)
            {
                Vector3 p = center + RandomFlatDirection() * UnityEngine.Random.Range(minRadius, maxRadius) + Vector3.up * 999f;
                if (TryGetPosition(p, spherecastRadius, GameManager.Instance.whatIsGroundAndObjects, out Vector3 hit, out _, true, false, 90f)) return hit;
            }
            return center;
        }
        // RVA: 0x483470 VA: 0x180483470
        public static Vector3 GetObjectSpawnPosition(Vector3 center, Vector3 size, float checkRadius, int layerMask, out Vector3 normal, int attempts = 50, bool onlyUseGroundLayer = true, bool debug = false, bool canSpawnInWater = false, float maxSlopeAngle = 44.0f, float extraRayFromHeight = 0.0f)
        {
            for (int i = 0; i < attempts; i++)
            {
                Vector3 from = new Vector3(center.x + UnityEngine.Random.Range(-1f, 1f) * size.x * 0.5f, center.y + size.y + 999f, center.z + UnityEngine.Random.Range(-1f, 1f) * size.z * 0.5f) + Vector3.up * extraRayFromHeight;
                float distance = extraRayFromHeight + 9999f;
                if (!canSpawnInWater && HitsWater(from, distance)) continue;
                if (!Physics.SphereCast(new Ray(from, Vector3.down), checkRadius, out RaycastHit hit, distance, layerMask)) continue;
                if (!Accepts(hit, onlyUseGroundLayer, maxSlopeAngle)) continue;
                normal = hit.normal;
                return hit.point;
            }
            normal = Vector3.zero;
            return INVALID_POS;
        }
        // RVA: 0x4848A0 VA: 0x1804848A0
        public static bool TryGetPosition(Vector3 pos, float checkRadius, int layerMask, out Vector3 hitPoint, out Vector3 normal, bool onlyUseGroundLayer = true, bool canSpawnInWater = false, float maxSlopeAngle = 90.0f)
        {
            hitPoint = normal = Vector3.zero;
            if (!canSpawnInWater && HitsWater(pos, 9999f)) return false;
            if (!Physics.SphereCast(new Ray(pos, Vector3.down), checkRadius, out RaycastHit hit, 9999f, layerMask)) return false;
            if (!Accepts(hit, onlyUseGroundLayer, maxSlopeAngle)) return false;
            hitPoint = hit.point;
            normal = hit.normal;
            return true;
        }
        // RVA: 0x4819B0 VA: 0x1804819B0
        public static RaycastHit FindHitClosestToPlayerY(RaycastHit[] hits, out bool foundPosition, bool canChooseObject = true)
        {
            foundPosition = false;
            RaycastHit best = hits.Length > 0 ? hits[0] : default;
            bool highest = MapController.__field_currentMap.mapType == EMapType.ProceduralMesh || MapController.isFinalBossStage;
            float playerY = MyPlayer.Instance.transform.position.y, bestValue = highest ? float.MinValue : float.MaxValue;
            foreach (RaycastHit hit in hits)
            {
                GameObject go = hit.collider.gameObject;
                if (go.CompareTag(tagIgnore) || go.CompareTag(layerCameraIgnore)) continue;
                if (!highest && go.layer == LayerMask.NameToLayer(layerObject))
                {
                    foundPosition = canChooseObject;
                    return canChooseObject ? hit : default;
                }
                float value = highest ? hit.point.y : Mathf.Abs(hit.point.y - playerY);
                if (highest ? value <= bestValue : value >= bestValue) continue;
                bestValue = value;
                best = hit;
                foundPosition = true;
            }
            return best;
        }
        // RVA: 0x484570 VA: 0x180484570
        public static Vector3 PredictPlayerPosition(float time)
        {
            Vector3 __ret = default;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj6;
                if (myPlayer1.playerMovement == null)
                {
                    obj6 = myPlayer1.playerMovement;
                }
                else if (myPlayer1.playerMovement.rb == null)
                {
                    obj6 = myPlayer1.playerMovement;
                    Rigidbody rigidbody1 = myPlayer1.playerMovement.rb;
                }
                else
                {
                    Rigidbody rigidbody2 = myPlayer1.playerMovement.rb;
                    Vector3 vector31 = rigidbody2.position;
                    float real1 = vector31.x;
                    float real2 = vector31.y;
                    float real3 = vector31.z;
                    vector31 = rigidbody2.velocity;
                    float real4 = vector31.x;
                    float real5 = time * vector31.x + real1;
                    __ret.x = real5;
                    float real6 = time * vector31.z + real3;
                    float real7 = vector31.z;
                    __ret.z = real6;
                    float real8 = vector31.y;
                    float real9 = time * vector31.y + real2;
                    __ret.y = real9;
                    return __ret;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x483F80 VA: 0x180483F80
        public static Vector3 GetRandomSpawnPositionOnMap(float extraHeight = 0.0f)
        {
            Vector3 __ret = default;
            UnityEngine.Vector3 num1 = default;
            RuntimeHelpers.RunClassConstructor(typeof(MapInfo).TypeHandle);
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            float real1 = MapInfo.mapCenter.z;
            float real2 = MapInfo.mapSize.z;
            Vector3 vector31 = MapInfo.mapCenter;
            Vector3 vector32 = MapInfo.mapSize;
            int num3 = ((int)(GameManager.Instance.whatIsGroundAndObjects));
            RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
            float real15 = 44.0f;
            float real6 = vector32.x;
            float real7 = vector32.y;
            float real8 = vector31.x;
            float real9 = vector31.y;
            Vector3 vector33 = SpawnPositions.GetObjectSpawnPosition(new Vector3 { x = real8, y = real9, z = real1 }, new Vector3 { x = real6, y = real7, z = real2 }, 0.5f, num3, out num1, 999, true, false, false, real15, extraHeight);
            float real10 = vector33.x;
            float real11 = vector33.x;
            float real12 = vector33.y;
            float real13 = vector33.y;
            __ret.x = real11;
            __ret.y = real13;
            float real14 = vector33.z;
            __ret.z = real14;
            return __ret;
        }
        // RVA: 0x484D90 VA: 0x180484D90
        static SpawnPositions()
        {
            INVALID_POS = new Vector3(69.69f, 69.69f, 69.69f);
            spherecastBuffer = new RaycastHit[99];
            myRaycastAllBuffer = new List<RaycastHit>();
            layerNoSpawnArea = "NoSpawnArea";
            layerCameraIgnore = "CameraIgnore";
            layerWater = "Water";
            layerObject = "Object";
            layerGround = "Ground";
            tagIgnore = "Ignore";
        }
    }
}
