// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4637

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class TestPlayer : MonoBehaviour
{
    public ECharacter character; // 0x20
    public MyPlayer player; // 0x28
    public MapData testMapData; // 0x30
    public StageData testStageData; // 0x38
    // RVA: 0x34A330 VA: 0x18034A330
    public void Awake()
    {
        Testing.isTesting = true;
        ECharacter eCharacter1 = this.character;
        RuntimeHelpers.RunClassConstructor(typeof(CharacterMenu).TypeHandle);
        CharacterMenu.selectedCharacter = eCharacter1;
        StageData stageData1 = this.testStageData;
        MapData mapData1 = this.testMapData;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapController.TestMap(mapData1, stageData1); return;
    }
    // RVA: 0x34A3F0 VA: 0x18034A3F0
    public void Start()
    {
        MyPlayer myPlayer1 = this.player;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.position;
            if (myPlayer1 == null)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                var obj8 = vector31.z;
            }
            else
            {
                float real4 = vector31.z;
                Vector3 vector32 = Vector3.right;
                float real5 = vector32.z;
                float real6 = vector31.z;
                float real7 = vector31.x;
                float real8 = vector31.y;
                float real9 = vector31.x;
                float real10 = vector31.y;
                float real11 = Vector3.right.x;
                float real12 = Vector3.right.y;
                Vector3 vector33 = Vector3.right;
                myPlayer1.Spawn(new Vector3 { x = real9, y = real10, z = real6 }, new Vector3 { x = real11, y = real12, z = real5 }, false);
                if (PlayerCamera.Instance == null)
                {
                    var obj13 = PlayerCamera.Instance;
                }
                else
                {
                    object obj14;
                    PlayerCamera.Instance.cameraState = PlayerCamera.ECameraState.Player3rd;
                    if (GameManager.Instance == null)
                    {
                        obj14 = GameManager.Instance;
                    }
                    else
                    {
                        GameManager.Instance.StartPlaying();
                        if (UiManager.Instance == null)
                        {
                            obj14 = UiManager.Instance;
                        }
                        else if (UiManager.Instance.hud == null)
                        {
                            obj14 = UiManager.Instance.hud;
                        }
                        else
                        {
                            UiManager.Instance.hud.SetActive(true); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TestPlayer() : base()
    {
        {} return;
    }
}
