using UnityEngine;

// Hand-ported from the recovered bodies; lost values were read from the machine code and the shipped C++.
//
// Known-but-unfixable through this mechanism (property accessors are matched one by one, which would
// leave an empty duplicate property behind):
//  - MeshSettings.get_numVertsPerLine / get_meshWorldSize are still WebPort.NotPorted stubs; the bodies
//    are supportedChunkSizes[useFlatShading ? flatshadedChunkSizeIndex : chunkSizeIndex] + 5, and
//    (supportedChunkSizes[...] + 2) * meshScale. Nothing in the game references MeshSettings.
//  - MapGenerationController.tileSpawnPosition / tileSpawnDir setters only write x and z (the shipped
//    code writes all three components); nothing calls the setters, only the fields directly.

public partial class ProceduralTile
{
    // the decompiled body had lost the null checks; all five values are stored first and
    // then the tile takes the top material of the stage
    public void SetPosY(int y, StageData stageData, bool isFlat, Vector3 dir, Vector3 parentDir)
    {
        this.posY = y;
        this.isFlat = isFlat;
        this.__field_dir = dir;
        this.__field_parentDir = parentDir;
        this.renderer.material = stageData.GetTopMaterial();
    }
}

public partial class MapGenerationController
{
    // the decompiler emitted FormatterServices.GetUninitializedObject for the coroutine object;
    // the original simply constructs it
    public void Awake()
    {
        if (MapController.__field_currentStage == null)
        {
            UnityEngine.Debug.Log("Testing map");
            MapController.TestMap(this.testMapData, this.testStageData);
        }
        this.StartCoroutine(new _GenerateMap_d__39(0) { __4__this = this });
    }

    public System.Collections.IEnumerator GenerateMap()
    {
        return new _GenerateMap_d__39(0) { __4__this = this };
    }
}

public partial class RandomObjectPlacer
{
    // the decompiled body was a tangle of type-hierarchy checks; the original is a plain
    // "is ItemBeacon" test followed by the shrine spawns and the override objects
    public void GenerateInteractables(MapData mapData)
    {
        if (MapController.HasPlayerInventory()
            && MapController.GetPlayerInventory(null).itemInventory.GetItem(Assets.Scripts.Inventory__Items__Pickups.Items.EItem.Beacon)
                is Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemBeacon beacon)
            this.chargeShrineSpawns.amount += beacon.GetExtraShrines();

        RandomMapObject[] objects = mapData.randomObjectsOverride.Length != 0 ? mapData.randomObjectsOverride : this.randomObjects;
        this.RandomObjectSpawner(this.chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
        this.RandomObjectSpawner(this.greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
        foreach (RandomMapObject randomMapObject in objects)
            this.RandomObjectSpawner(randomMapObject, mapData.numShrinesPotsAndOtherMultiplier);
    }

    public void Generate(RandomMapObject[] objects, float amountMultiplier)
    {
        foreach (RandomMapObject randomMapObject in objects)
            this.RandomObjectSpawner(randomMapObject, amountMultiplier);
    }
}
