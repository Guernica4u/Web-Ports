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
    }
}

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
    public partial class FillTile
    {
    }

    public partial class GaussianHeightBias
    {
    }

    public partial class LinearHeightBias
    {
    }

    public partial class NodeTree
    {
    }

    public static partial class Maze
    {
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
    }
}

namespace Assets.Scripts.Game.Spawning
{
    public static partial class SpawnPositions
    {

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
    }
}

public partial class SpawnInteractables
{
}

public partial class Rail
{
}

public partial class RandomObjectPlacer
{
}

public partial class GenerateTileObjects
{
}

public static partial class TextureGenerator
{
}

public partial class VectorExtensions
{
}

namespace Assets.Scripts.Saves___Serialization.Progression.Challenges
{
    public partial class ChallengesTracker
    {
    }
}

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
    public partial class ChallengeModifierLava
    {
    }
}

namespace Assets.Scripts.Game.MapGeneration.MapEvents
{
    public partial class MapEventsDesert
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive
{
    public static partial class PassiveAbilityFactory
    {
    }
}
