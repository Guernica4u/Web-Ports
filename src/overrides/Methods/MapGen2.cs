using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;

namespace Assets.Scripts.MapGeneration
{
    public static partial class MapInfo
    {
        static MapInfo() { mapBoundsLower = Vector3.one * -100f; }
    }
}

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
    public partial class FillTile
    {
        public void SetFillType(EFillType type, StageData stageData, bool useEdgeTextures = false)
        {
            this.useEdge = useEdgeTextures;
            this.fillType = this.cross ? EFillType.Top : type;
            this.renderer.material = stageData.GetSideMaterial(this.fillType, useEdgeTextures);
        }
    }

    public partial class GaussianHeightBias
    {
        public float CalculateBias(int x, int y, int size, float outerBiasStrength, float strictness)
        {
            float c = (size - 1) * 0.5f;
            float r = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / Vector2.Distance(Vector2.zero, new Vector2(c, c));
            return Mathf.Exp(-Mathf.Pow(r, 2f) * strictness) * outerBiasStrength;
        }
    }

    public partial class LinearHeightBias
    {
        public float CalculateBias(int x, int y, int size, float outerBiasStrength, float strictness)
        {
            float c = (size - 1) * 0.5f;
            float r = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / Vector2.Distance(Vector2.zero, new Vector2(c, c));
            return (1f - r) * outerBiasStrength;
        }
    }

    public partial class NodeTree
    {
        public override string ToString() => "{\"pos\": \"" + __field_position + "\",\"children\":[" + string.Join(",", __field_children.Select(c => c.ToString())) + "]}";
    }

    public static partial class Maze
    {
        static Maze()
        {
            Opposite = new Dictionary<int, int> { { 1, 4 }, { 2, 8 }, { 4, 1 }, { 8, 2 } };
            DirectionsWithVectors = new[]
            {
                (new Vector2Int(-1, 0), 1), (new Vector2Int(0, 1), 2), (new Vector2Int(1, 0), 4), (new Vector2Int(0, -1), 8)
            };
        }

        public static bool IsValidPosition(Vector2Int position, int width, int height)
            => position.x >= 0 && position.x < width && position.y >= 0 && position.y < height;
        public static int ToIndex(Vector2Int position, int width) => position.x * width + position.y;
        public static Vector2Int ToPosition(int index, int width) => new Vector2Int(index / width, index % width);

        // the machine code of this generic was not recovered: a plain Fisher-Yates
        public static List<T> Shuffle<T>(List<T> list, System.Random rand)
        {
            for (int i = list.Count - 1; i > 0; i--) { int j = rand.Next(i + 1); (list[i], list[j]) = (list[j], list[i]); }
            return list;
        }

        public static NodeTree Generate(int width, int height, int seed)
        {
            byte[] grid = new byte[width * height];
            System.Random random = new System.Random(seed);
            Vector2Int start = new Vector2Int(random.Next(0, width), random.Next(0, height));
            NodeTree root = new NodeTree(start, null);
            Stack<Vector2Int> positions = new Stack<Vector2Int>();
            Stack<NodeTree> nodes = new Stack<NodeTree>();
            positions.Push(start);
            nodes.Push(root);
            grid[ToIndex(start, width)] = 1;
            while (positions.Count > 0)
            {
                Vector2Int current = positions.Peek();
                NodeTree node = nodes.Peek();
                List<(Vector2Int, int)> free = new List<(Vector2Int, int)>();
                foreach ((Vector2Int offset, int direction) in DirectionsWithVectors)
                {
                    Vector2Int p = current + offset;
                    if (IsValidPosition(p, width, height) && grid[ToIndex(p, width)] == 0) free.Add((p, direction));
                }
                if (free.Count == 0) { positions.Pop(); nodes.Pop(); continue; }
                (Vector2Int next, int dir) = Shuffle(free, random)[0];
                grid[ToIndex(current, width)] |= (byte)dir;
                grid[ToIndex(next, width)] = 1;
                NodeTree child = new NodeTree(next, node);
                node.__field_children.Add(child);
                positions.Push(next);
                nodes.Push(child);
            }
            return root;
        }
    }

    public partial class MazeHeightGenerator
    {
        // depth first through the maze: the first child follows directly, its siblings wait in "pending"
        static NodeTree Next(NodeTree node, List<NodeTree> pending, out bool popped)
        {
            popped = false;
            NodeTree next = null;
            if (node.__field_children.Count > 0)
            {
                next = node.__field_children[0];
                for (int i = 1; i < node.__field_children.Count; i++) pending.Add(node.__field_children[i]);
            }
            else if (pending.Count > 0)
            {
                next = pending[0];
                pending.RemoveAt(0);
                popped = true;
            }
            return next;
        }

        public static void GenerateHeightHein(ProceduralTileGeneration tileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
        {
            IHeightBiasStrategy bias = mapParameters.biasStrategy == EBiasStrategy.Linear ? new LinearHeightBias() : (IHeightBiasStrategy)new GaussianHeightBias();
            System.Random random = new System.Random(seed);
            List<NodeTree> pending = new List<NodeTree>();
            int height = 0;
            for (NodeTree node = startNode; node != null;)
            {
                NodeTree next = Next(node, pending, out bool popped), parent = node.__field_parent;
                bool follows = next != null && !popped;
                Vector2Int dir = follows ? next.__field_position - node.__field_position : Vector2Int.zero;
                bool straight = follows && node.__field_children.Count == 1 && parent != null && dir == node.__field_position - parent.__field_position;
                int change = 0;
                if (straight)
                {
                    if (mapParameters.volatility > random.NextDouble())
                        change = node.yDir == 0 ? (0.5 > random.NextDouble() ? 1 : -1) : Math.Sign(node.yDir);
                    else
                    {
                        float b = bias.CalculateBias(node.__field_position.x, node.__field_position.y, mapParameters.size, mapParameters.centerHeightTarget, mapParameters.slopeStrength) + mapParameters.yOffset - height;
                        int target = Mathf.RoundToInt(b);
                        if (target > 0) change = node.yDir >= 0 ? 1 : 0;
                        else if (target < 0) change = node.yDir > 0 ? 0 : -1;
                    }
                }
                node.height = height + change;
                foreach (NodeTree child in node.__field_children) child.yDir = change;
                tileGeneration.InstantiateTile(node.__field_position, change > 0 ? node.height - 1 : node.height, change, change >= 0 ? dir : -dir);
                if (next == null) return;
                height = popped ? next.__field_parent.height : node.height;
                node = next;
            }
        }

        public static void GenerateHeightMe(ProceduralTileGeneration proceduralTileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
        {
            System.Random random = new System.Random(seed);
            List<NodeTree> pending = new List<NodeTree>();
            int height = 0;
            for (NodeTree node = startNode; node != null;)
            {
                NodeTree next = Next(node, pending, out bool popped), parent = node.__field_parent;
                bool follows = next != null && !popped;
                Vector2Int dir = follows ? next.__field_position - node.__field_position
                    : parent != null ? node.__field_position - parent.__field_position : Vector2Int.zero;
                bool straight = follows && node.__field_children.Count == 1 && parent != null && dir == node.__field_position - parent.__field_position;
                int change = 0;
                if (straight && mapParameters.volatility > random.NextDouble())
                {
                    if (node.yDir != 0) change = Math.Sign(node.yDir);
                    else if (Mathf.Exp(-Mathf.Abs(height) * mapParameters.flatMapBias) > random.NextDouble()) change = height >= 0 ? -1 : 1;
                    else change = 0.5 > random.NextDouble() ? 1 : -1;
                }
                node.height = height + change;
                foreach (NodeTree child in node.__field_children) child.yDir = change;
                Vector2Int d = change < 0 ? -dir : dir, from = parent != null ? node.__field_position - parent.__field_position : d;
                proceduralTileGeneration.InstantiateTile(node.__field_position, change > 0 ? node.height - 1 : node.height,
                    change == 0 ? proceduralTileGeneration.flatTile : proceduralTileGeneration.slopeTile, new Vector3(d.x, 0f, d.y), new Vector3(from.x, 0f, from.y));
                if (next == null) return;
                height = popped ? next.__field_parent.height : node.height;
                node = next;
            }
        }
    }

    public partial class MeshColliderCombiner
    {
        internal static GameObject Combine(string name, List<MeshCollider> colliders, Action<Mesh, float> weld)
        {
            List<CombineInstance> parts = new List<CombineInstance>();
            foreach (MeshCollider c in colliders)
                for (int i = 0; i < c.sharedMesh.subMeshCount; i++)
                    parts.Add(new CombineInstance { mesh = c.sharedMesh, subMeshIndex = i, transform = c.transform.localToWorldMatrix });
            GameObject go = new GameObject(name);
            MeshFilter filter = go.AddComponent<MeshFilter>();
            Mesh mesh = new Mesh();
            // the original keeps 16 bit indices; a map with more than 65535 vertices before welding would come out broken
            if (parts.Sum(p => (long)p.mesh.vertexCount) > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(parts.ToArray(), true);
            weld(mesh, 0.25f);
            filter.mesh = mesh;
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
            go.SetActive(true);
            go.layer = LayerMask.NameToLayer("Ground");
            return go;
        }

        public static GameObject CombineMeshes(List<GameObject> pieces)
        {
            List<MeshCollider> colliders = new List<MeshCollider>();
            foreach (GameObject p in pieces) if (p.GetComponent<MeshCollider>() is MeshCollider c && c != null) colliders.Add(c);
            GameObject go = Combine("CombinedCollisionMesh", colliders, AutoWeld);
            foreach (MeshCollider c in colliders) UnityEngine.Object.Destroy(c);
            return go;
        }
    }
}

namespace Assets.Scripts.Game.Spawning
{
    public static partial class SpawnPositions
    {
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

        static Vector3 RandomFlatDirection() => VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized;

        static bool Accepts(RaycastHit hit, bool onlyUseGroundLayer, float maxSlopeAngle)
        {
            GameObject go = hit.collider.gameObject;
            return !go.CompareTag(tagIgnore) && !go.CompareTag(layerNoSpawnArea)
                && (!onlyUseGroundLayer || go.layer == LayerMask.NameToLayer(layerGround))
                && Vector3.Angle(Vector3.up, hit.normal) <= maxSlopeAngle;
        }

        static bool HitsWater(Vector3 from, float distance)
            => Physics.Raycast(from, Vector3.down, out RaycastHit h, distance) && h.collider.gameObject.layer == LayerMask.NameToLayer(layerWater);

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

        public static Vector3 GetPositionAroundPoint(Vector3 center, float minRadius, float maxRadius, float spherecastRadius, int attempts = 50)
        {
            for (int i = 0; i < attempts; i++)
            {
                Vector3 p = center + RandomFlatDirection() * UnityEngine.Random.Range(minRadius, maxRadius) + Vector3.up * 999f;
                if (TryGetPosition(p, spherecastRadius, GameManager.Instance.whatIsGroundAndObjects, out Vector3 hit, out _, true, false, 90f)) return hit;
            }
            return center;
        }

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

        // debugging only in the original (nothing calls it in a run)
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
    }
}

public partial class SpawnInteractables
{
    public void SpawnChests()
    {
        if (ChallengesTracker.HasChallengeModifier("no_items")) return;
        int chests = ChallengesTracker.HasChallengeModifier("turbo") ? 92 : Mathf.RoundToInt(PlayerStats.GetStat(EStat.ChestIncreaseMultiplier) * 46f);
        int n = (int)(chests * MapController.__field_currentMap.numChestsMultiplier);
        for (int i = 0; i < n; i++)
        {
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, false, false, 44f, 0f);
            if (p == SpawnPositions.INVALID_POS) continue;
            GameObject prefab = this.chanceForFreeChest > MyRandom.random.NextDouble() ? this.chestFree : this.chest;
            Instantiate(prefab, p, this.chest.transform.rotation).transform.rotation = Quaternion.LookRotation(normal);
        }
    }

    // compiled in the port already, but there the statistic's name came out as the name of the enum type
    public void SpawnShrines()
    {
        List<GameObject> shrines = new List<GameObject>();
        foreach (GameObject s in MapController.__field_currentMap.shrines)
            if (MyStats.GetStat(EMyStat.runs.ToString()) > 2f || !s.GetComponentInChildren<InteractableShrineCursed>()) shrines.Add(s);
        int n = (int)(MapController.__field_currentMap.numShrinesMultiplier * 14f);
        for (int i = 0; i < n; i++)
        {
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, true, false, 44f, 0f);
            if (p == SpawnPositions.INVALID_POS) continue;
            Transform t = Instantiate(shrines[MyRandom.random.Next(0, shrines.Count)], p, this.chest.transform.rotation).transform;
            t.rotation = Quaternion.LookRotation(normal);
            t.Rotate(t.forward, UnityEngine.Random.Range(0f, 360f), Space.World);
        }
    }

    public void SpawnOther()
    {
        if (MyAchievements.IsAchievementDone("a_bananarang")) return;
        Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out _, 100, false, false, false, 44f, 0f);
        GameObject banana = EffectManager.Instance.bananaQuest;
        Instantiate(banana, p + Vector3.up * 2f, banana.transform.rotation);
    }

    public void SpawnRails()
    {
        List<GameObject> spawned = new List<GameObject>();
        for (int i = 0; i < this.numRails * 5; i++)   // five tries for each rail; the original keeps every one that fits
        {
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.worldCenter, this.worldArea, 1f, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, false, false, 44f, 0f);
            if (p == SpawnPositions.INVALID_POS) continue;
            GameObject prefab = this.rails[MyRandom.random.Next(0, this.rails.Length)];
            GameObject go = Instantiate(prefab, p, prefab.transform.rotation);
            go.SetActive(true);
            Vector3 side = Vector3.Dot(Vector3.right, normal) > 0.99f ? Vector3.forward : Vector3.right;
            Vector3 tangent = Vector3.Cross(normal, side).normalized;
            go.transform.rotation = Quaternion.LookRotation(Vector3.Cross(tangent, normal).normalized, normal);
            go.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.Self);
            if (!go.GetComponentInChildren<Rail>().IsValidPosition()) Destroy(go);
            else if (go.isStatic) spawned.Add(go);
        }
        if (spawned.Count == 0) return;
        GameObject parent = new GameObject("RandomObjectsParent0");
        foreach (GameObject g in spawned) g.transform.SetParent(parent.transform);
        StaticBatchingUtility.Combine(parent);
    }
}

public partial class Rail
{
    public bool IsValidPosition()
    {
        Transform t = this.splineContainer.transform;
        Spline spline = this.splineContainer.Spline;
        for (int i = 0; i < 20; i++)
        {
            Vector3 a = t.TransformPoint((Vector3)SplineUtility.EvaluatePosition(spline, i / 20f)) + Vector3.up * 0.5f;
            Vector3 b = t.TransformPoint((Vector3)SplineUtility.EvaluatePosition(spline, (i + 1) / 20f)) + Vector3.up * 0.5f;
            foreach (RaycastHit hit in Physics.RaycastAll(a, b - a, (b - a).magnitude, GameManager.Instance.whatIsBlockingRails))
                if (hit.collider != this.renderCollider) return false;
        }
        return true;
    }
}

public partial class RandomObjectPlacer
{
    public void RandomObjectSpawner(RandomMapObject randomObject, float amountMultiplier = 1.0f)
    {
        string first = randomObject.prefabs[0].name;
        if (SaveManager.__field_Instance.config.cfGameSettings.enable_silver_pots == 0 && (first == "PotSmallSilver" || first == "PotBigSilver")) return;
        int extra = 0;
        if ((first == "PotSmall" || first == "PotBig") && MapController.HasPlayerInventory()
            && MapController.GetPlayerInventory(null).itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin pumpkin)
            extra = first == "PotSmall" ? pumpkin.GetExtraPotsSmall() : pumpkin.GetExtraPotsBig();
        int count = Mathf.RoundToInt(randomObject.GetAmount() * amountMultiplier) + extra;
        Vector3 turn = randomObject.randomRotationVector;
        List<GameObject> spawned = new List<GameObject>();
        for (int i = 0; i < count; i++)
        {
            float scale = UnityEngine.Random.Range(randomObject.scaleMin, randomObject.scaleMax);
            Vector3 p = SpawnPositions.GetObjectSpawnPosition(this.center + Vector3.up * 999f, this.size, randomObject.checkRadius * scale, GameManager.Instance.whatIsGroundAndObjects, out Vector3 normal, 50, true, false, false, randomObject.maxSlopeAngle, 0f);
            GameObject prefab = randomObject.prefabs[UnityEngine.Random.Range(0, randomObject.prefabs.Length)];
            GameObject go = Instantiate(prefab, p + Vector3.up * (randomObject.upOffset * scale), prefab.transform.rotation);
            if (randomObject.alignWithNormal)
            {
                if (normal != Vector3.zero) go.transform.rotation = Quaternion.LookRotation(normal);
                go.transform.Rotate(new Vector3(UnityEngine.Random.Range(0f, 360f) * turn.x, UnityEngine.Random.Range(-180f * turn.y, 180f * turn.y), UnityEngine.Random.Range(0f, 360f) * turn.z), Space.Self);
            }
            else
            {
                Vector3 e = go.transform.eulerAngles;
                go.transform.rotation = Quaternion.Euler(e.x + UnityEngine.Random.Range(0f, 360f) * turn.x, e.y + UnityEngine.Random.Range(0f, 360f) * turn.y, e.z + UnityEngine.Random.Range(0f, 360f) * turn.z);
            }
            go.transform.localScale *= scale;
            if (go.isStatic) spawned.Add(go);
        }
        this.index++;
        if (spawned.Count == 0) return;
        GameObject parent = new GameObject("RandomObjectsParent" + this.index);
        foreach (GameObject g in spawned) g.transform.SetParent(parent.transform);
        StaticBatchingUtility.Combine(parent);
    }
}

public partial class GenerateTileObjects
{
    public void Generate(List<GameObject> allFlatTiles, StageData stageData)
    {
        if (this.tileObjectsParent != null) DestroyImmediate(this.tileObjectsParent);
        this.tileObjectsParent = new GameObject("TileObjectsParent");
        List<GameObject> available = new List<GameObject>(allFlatTiles);
        available.RemoveAt(0);
        GameObject last = available[available.Count - 1];
        available.RemoveAt(available.Count - 1);
        this.MapSpecificTiles(available, stageData);
        if (MapController.__field_currentMap.eMap == EMap.Graveyard)
        {
            Vector3 dir = VectorExtensions.XZVector(-last.GetComponent<ProceduralTile>().__field_parentDir);
            Instantiate(this.graveyardBossPortal, last.transform.position, Quaternion.LookRotation(dir, Vector3.up));
        }
        else
        {
            GameObject boss = MapController.IsLastStage() ? this.bossSpawnerFinal : this.bossSpawner;
            Instantiate(boss, last.transform.position, boss.transform.rotation);
        }

        GameObject[] prefabs = stageData.stageTilePrefabs?.flatTilePrefabs;
        if (prefabs == null || prefabs.Length == 0) return;
        int n = (int)(available.Count * stageData.stageTilePrefabs.populateTilesRatio);
        for (int i = 0; i < n; i++)
        {
            int t = MyRandom.random.Next(0, available.Count);
            Vector3 p = available[t].transform.position;
            available.RemoveAt(t);
            GameObject prefab = prefabs[MyRandom.random.Next(0, prefabs.Length)];
            GameObject go = Instantiate(prefab, p, prefab.transform.rotation);
            go.transform.localRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
            go.SetActive(true);
            go.transform.SetParent(this.tileObjectsParent.transform);
        }
        foreach (Transform t in this.tileObjectsParent.GetComponentsInChildren<Transform>())
        {
            if (t.parent == null || t.gameObject.isStatic || t.CompareTag("Ignore")) continue;
            t.SetParent(null);
        }
        StaticBatchingUtility.Combine(this.tileObjectsParent);
    }

    public void MapSpecificTiles(List<GameObject> available, StageData stageData)
    {
        StageTilePrefabs prefabs = stageData.stageTilePrefabs;
        if (prefabs?.mapSpecificTilesPrefabs == null || prefabs.mapSpecificTilesPrefabs.Length == 0) return;
        List<int> order = Enumerable.Range(0, available.Count).OrderBy(_ => UnityEngine.Random.value).ToList();
        List<GameObject> used = new List<GameObject>();
        for (int i = 1; i < order.Count && used.Count < prefabs.numSpecificTiles; i++)
        {
            int index = order[i];
            if (index == 0 || !available[index].GetComponent<ProceduralTile>().isFlat) continue;
            Vector3 dir = VectorExtensions.XZVector(available[index - 1].GetComponent<ProceduralTile>().__field_dir);
            Instantiate(prefabs.mapSpecificTilesPrefabs[0], available[index].transform.position, Quaternion.LookRotation(dir, Vector3.up));
            used.Add(available[index]);
        }
        foreach (GameObject g in used) available.Remove(g);
    }
}

public static partial class TextureGenerator
{
    public static Texture2D ColorTextureFromHeightMap(float[,] heightMap, TextureData textureData)
    {
        int width = heightMap.GetLength(0), height = heightMap.GetLength(1);
        Color[] colors = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float h = heightMap[x, 240 - y] - 0.1f;
                Color c = textureData.layers[0].tint;
                for (int i = textureData.layers.Length - 1; i >= 0; i--) if (h > textureData.layers[i].startHeight) { c = textureData.layers[i].tint; break; }
                colors[y * width + x] = c;
            }
        return textureFromColorMap(colors, width, height);
    }
}

public partial class VectorExtensions
{
    public static Vector2 XZVector2(UnityEngine.Vector3 v) => new Vector2(v.x, v.z);
    public static System.Numerics.Vector3 UnityToNet(UnityEngine.Vector3 vec) => new System.Numerics.Vector3(vec.x, vec.y, vec.z);
}

namespace Assets.Scripts.Saves___Serialization.Progression.Challenges
{
    public partial class ChallengesTracker
    {
        public static void OnNewRunStarted()
        {
            victory = false;
            modifierNames.Clear();
            CleanupChallengeModifiers();
            ChallengeData challenge = MapController.runConfig.challenge;
            if (challenge == null) return;
            challengeModifiers = new ChallengeModifier[challenge.challengeModifiers.Length];
            for (int i = 0; i < challengeModifiers.Length; i++)
            {
                challengeModifiers[i] = UnityEngine.Object.Instantiate(challenge.challengeModifiers[i]);
                challengeModifiers[i].Init(challenge);
                modifierNames.Add(challengeModifiers[i].internalName);
            }
            if (challenge.winCondition == null) throw new Exception("Challenge [" + challenge.name + "] is missing a win condition");
            winCondition = UnityEngine.Object.Instantiate(challenge.winCondition);
            winCondition.Init(challenge);
        }

        public static void OnGameOver()
        {
            EMap map = MapController.__field_currentMap.eMap;
            MenuMeta meta = SaveManager.__field_Instance.progression.menuMeta;
            meta.VerifyMap(map);
            MapProgress progress = meta.mapsProgress[map];
            int tier = MapController.runConfig.mapTierIndex;
            progress.numRunsByTier.TryGetValue(tier, out int runs);
            progress.numRunsByTier[tier] = runs + 1;
            if (!victory) return;
            if (!progress.tierCompletionsWithCharacters.ContainsKey(tier)) progress.tierCompletionsWithCharacters.Add(tier, new HashSet<ECharacter>());
            progress.tierCompletionsWithCharacters[tier].Add(MyPlayer.Instance.character);
            progress.CompleteTier(tier);
        }

        public static void OnStagebossDefeated()
        {
            if (!MapController.IsTierFinalStage()) return;
            victory = true;
            EMap map = MapController.__field_currentMap.eMap;
            MenuMeta meta = SaveManager.__field_Instance.progression.menuMeta;
            meta.VerifyMap(map);
            MapProgress progress = meta.mapsProgress[map];
            int tier = progress.lastSelectTier;
            if (!progress.tierFastestTimes.TryGetValue(tier, out float best) || MyTime.runTimer < best) progress.tierFastestTimes[tier] = MyTime.runTimer;
        }
    }
}

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
    public partial class ChallengeModifierLava
    {
        public void OnGenerationComplete()
        {
            GameObject prefab = EffectManager.Instance.floorIsLava;
            this.lavaObject = UnityEngine.Object.Instantiate(prefab, MapInfo.mapCenter + Vector3.down * MapInfo.mapSize.y, prefab.transform.rotation);
            this.lavaObject.GetComponent<Water>().SetFloorIsLava();
            Bounds b = UnityEngine.Object.FindAnyObjectByType<MapGenerationController>().proceduralMapMeshGenerator.__field_display.meshCollider.bounds;
            this.lowPosition = b.center + Vector3.down * (b.size.y * 0.5f + 5f);
            this.topPosition = b.center + Vector3.up * (b.size.y * 0.375f);
            this.cycleDuration = this.stayTop + this.riseTime + this.lowerTime + this.stayBottom;
            this.startTime = Time.time + this.startDelay;
        }
    }
}

namespace Assets.Scripts.Game.MapGeneration.MapEvents
{
    public partial class MapEventsDesert
    {
        public override void Init()
        {
            isActiveStorm = false;
            if (MapController.isFinalBossStage) return;
            EffectManager.Instance.SpawnTornadoes(25);
            this.numStorms = MyRandom.random.Next(1, 4);
            float storm = this.maxDuration + 5f;
            float free = MapController.__field_currentStage.stageTimeline.GetStageTime() - 120f - this.numStorms * storm;
            if (free < 0f) return;
            // random gaps between the storms that add up to the free time
            float[] gaps = new float[this.numStorms + 1];
            for (int i = 0; i < gaps.Length; i++) gaps[i] = -Mathf.Log(UnityEngine.Random.value);
            float sum = gaps.Sum(), time = 0f;
            for (int i = 0; i < this.numStorms; i++)
            {
                time += gaps[i] / sum * free;
                this.stormTimes.Add(time + 30f);
                time += storm;
            }
            this.stormTimes.Sort();
            this.nextStormTime = this.stormTimes[0];
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive
{
    public static partial class PassiveAbilityFactory
    {
        public static PassiveAbility CreatePassiveAbility(PassiveData passive)
        {
            if (passive == null) return new PassiveAbilityMissing();
            switch (passive.ePassive)
            {
                case EPassive.Bullseye: return new PassiveAbilityBullseye { reuseDc = new DamageContainer(0f, EWeapon.Sniper.ToString()) };
                case EPassive.RngBlessing: return new PassiveAbilityRngBlessing();
                case EPassive.SpeedDemon: return new PassiveAbilitySpeedDemon();
                case EPassive.Reinforced: return new PassiveAbilityReinforced();
                case EPassive.Flowstate: return new PassiveAbilityFlowstate();
                case EPassive.CritHappens: return new PassiveAbilityCritHappens();
                case EPassive.Warrior: return new PassiveAbilityWarrior();
                case EPassive.Flex: return new PassiveAbilityFlex();
                case EPassive.WallClimb: return new PassiveAbilityWallClimb();
                case EPassive.Float: return new PassiveAbilityFloating();
                case EPassive.Enduring: return new PassiveAbilityEnduring();
                case EPassive.Plague: return new PassiveAbilityPlague();
                case EPassive.Quantum: return new PassiveAbilityQuantumXp();
                case EPassive.Shadowstep: return new PassiveAbilityShadowstep();
                case EPassive.Gamba: return new PassiveAbilityGamba();
                case EPassive.Vampire: return new PassiveAbilityVampire();
                case EPassive.Curse: return new PassiveAbilityCurse();
                case EPassive.Stonks: return new PassiveAbilityStonks();
                case EPassive.LockIn: return new PassiveAbilityLockIn();
                case EPassive.Zap: return new PassiveAbilityZooma();
                case EPassive.Hoarder: return new PassiveAbilityHoarder();
                default: return new PassiveAbilityMissing();
            }
        }
    }
}
