// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4921

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class TestShowAllCharactersAndSkins : MonoBehaviour
{
    public CharacterData[] characters; // 0x20
    public SkinData[] skins; // 0x28
    public Transform startPoint; // 0x30
    public GameObject playerRendererPrefab; // 0x38
    public float xSpacing; // 0x40
    public float zSpacing; // 0x44
    // RVA: 0x52BEB0 VA: 0x18052BEB0
    public void Start()
    {
        this.SpawnAllCharactersAndSkins(); return;
    }
    // RVA: 0x52BA30 VA: 0x18052BA30
    public void SpawnAllCharactersAndSkins()
    {
        unsafe
        {
            CharacterData[] characterDataArray3;
            Dictionary<ECharacter, List<SkinData>> dictionary24;
            int num3;
            float real2;
            Dictionary<ECharacter, List<SkinData>> dictionary21 = new Dictionary<ECharacter, List<SkinData>>();
            if (this.skins != null)
            {
                goto L_18052bea7;
            }
            var obj22 = this.skins;
            L_18052bea6:
            throw new NullReferenceException();
            L_18052bea7:
            Dictionary<ECharacter, List<SkinData>> dictionary22 = dictionary21;
            SkinData[] skinDataArray1 = this.skins;
            int num1 = 0;
            while (!(num1 >= skinDataArray1.Length))
            {
                if (unchecked((uint)(num1)) >= unchecked((uint)(skinDataArray1.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                SkinData skinData1 = skinDataArray1[unchecked((long)(int)(num1))];
                if (skinData1 == null)
                {
                    throw new NullReferenceException();
                }
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                if (!(dictionary22.ContainsKey(skinData1.character)))
                {
                    ECharacter eCharacter1 = skinData1.character;
                    List<SkinData> list11 = new List<SkinData>();
                    dictionary22.Add(eCharacter1, list11);
                }
                var obj28 = dictionary22[skinData1.character];
                if (obj28 == null)
                {
                    throw new NullReferenceException();
                }
                object obj29 = (global::WebPort.Raw.Add(obj28, skinData1));
                num1 += 1;
            }
            if (this.characters != null)
            {
                goto L_18052bea9;
            }
            CharacterData[] characterDataArray1 = this.characters;
            throw new NullReferenceException();
            L_18052bea9:
            CharacterData[] characterDataArray2 = this.characters;
            Dictionary<ECharacter, List<SkinData>> dictionary23 = dictionary22;
            int num2 = 0;
            float real1 = 0.0f;
            L_18052bc40:
            while (!(num2 >= characterDataArray2.Length))
            {
                if (unchecked((uint)(num2)) >= unchecked((uint)(characterDataArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                CharacterData characterData1 = characterDataArray2[unchecked((long)(int)(num2))];
                if (characterData1 == null)
                {
                    throw new NullReferenceException();
                }
                if (dictionary23 == null)
                {
                    throw new NullReferenceException();
                }
                characterDataArray3 = characterDataArray2;
                dictionary24 = dictionary23;
                num3 = num2 + 1;
                CharacterData characterData2 = characterData1;
                int num4 = 0;
                real2 = real1;
                while (true)
                {
                    var obj37 = dictionary24[characterData2.eCharacter];
                    if (obj37 == null)
                    {
                        break;
                    }
                    int num5 = global::WebPort.Raw.L(obj37)._size;
                    if (num4 >= num5)
                    {
                        goto L_18052be37;
                    }
                    if (this.startPoint == null)
                    {
                        Transform transform1 = this.startPoint;
                        break;
                    }
                    GameObject gameObject1 = this.playerRendererPrefab;
                    Vector3 vector31 = this.startPoint.position;
                    float real3 = vector31.z;
                    float real4 = vector31.y;
                    float real5 = vector31.x;
                    float real6 = (float)(num4) * this.xSpacing + vector31.x;
                    float real7 = (float)(num3) * this.zSpacing + vector31.z;
                    float real8 = vector31.y + real2;
                    Quaternion quaternion1 = Quaternion.identity;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real6, y = real8, z = real7 }, quaternion1);
                    if (gameObject2 == null)
                    {
                        break;
                    }
                    PlayerRenderer playerRenderer1 = gameObject2.GetComponent<PlayerRenderer>();
                    Transform transform2 = gameObject2.transform;
                    if (transform2 == null)
                    {
                        break;
                    }
                    Vector3 vector32 = transform2.forward;
                    if (playerRenderer1 == null)
                    {
                        float real10 = vector32.z;
                        float real11 = vector32.y;
                        float real12 = vector32.x;
                        break;
                    }
                    float real13 = vector32.z;
                    float real14 = vector32.z;
                    float real15 = vector32.y;
                    float real16 = vector32.x;
                    float real17 = vector32.x;
                    float real18 = vector32.y;
                    playerRenderer1.SetCharacter(characterData2, null, new Vector3 { x = real16, y = real15, z = real14 });
                    PlayerRenderer playerRenderer2 = gameObject2.GetComponent<PlayerRenderer>();
                    var obj51 = dictionary24[characterData2.eCharacter];
                    if (obj51 == null)
                    {
                        break;
                    }
                    SkinData skinData2 = obj51[num4];
                    if (playerRenderer2 == null)
                    {
                        break;
                    }
                    playerRenderer2.SetSkin(skinData2);
                    num4 += 1;
                }
                throw new NullReferenceException();
            }
            return;
            L_18052be37:
            characterDataArray2 = characterDataArray3;
            dictionary23 = dictionary24;
            num2 = num3;
            real1 = real2;
            goto L_18052bc40;
            L_18052bea0:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TestShowAllCharactersAndSkins() : base()
    {
        {} return;
    }
}
