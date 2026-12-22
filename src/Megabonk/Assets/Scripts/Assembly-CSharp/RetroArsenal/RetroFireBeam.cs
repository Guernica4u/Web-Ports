using System.Collections;
using System.Collections.Generic;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5804

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

namespace RetroArsenal
{

    public partial class RetroFireBeam : MonoBehaviour
    {
        public GameObject[] beamLineRendererPrefab; // 0x20
        public GameObject[] beamStartPrefab; // 0x28
        public GameObject[] beamEndPrefab; // 0x30
        [global::System.NonSerialized] public BeamType currentBeam; // 0x38
        [global::System.NonSerialized] public GameObject beamStart; // 0x40
        [global::System.NonSerialized] public GameObject beamEnd; // 0x48
        [global::System.NonSerialized] public GameObject beam; // 0x50
        [global::System.NonSerialized] public LineRenderer line; // 0x58
        [global::System.NonSerialized] public Transform beamTransform; // 0x60
        [global::System.NonSerialized] public float textureScrollOffset; // 0x68
        public float beamEndOffset; // 0x6c
        public float textureScrollSpeed; // 0x70
        public float textureLengthScale; // 0x74
        public Slider endOffsetSlider; // 0x78
        public Slider scrollSpeedSlider; // 0x80
        public Text textBeamName; // 0x88
        [global::System.NonSerialized] public bool isFiringBeam; // 0x90
        // RVA: 0x4B8950 VA: 0x1804B8950
        public void Start()
        {
            object obj12;
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                goto L_1804b8acc;
            }
            L_1804b8acb:
            throw new NullReferenceException();
            L_1804b8acc:
            Transform transform1 = gameObject1.transform;
            this.beamTransform = transform1;
            Text text1 = this.textBeamName;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if ((bool)((UnityEngine.Object)(text1)))
            {
                GameObject[] gameObjectArray1 = this.beamLineRendererPrefab;
                if (gameObjectArray1 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(unchecked((int)(this.currentBeam)))) >= unchecked((uint)(this.beamLineRendererPrefab.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                GameObject gameObject2 = gameObjectArray1[((int)(this.currentBeam))];
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                Text text2 = this.textBeamName;
                string text3 = gameObject2.name;
                if (text2 == null)
                {
                    throw new NullReferenceException();
                }
                text2.text = text3;
            }
            Slider slider1 = this.endOffsetSlider;
            if ((bool)((UnityEngine.Object)(slider1)))
            {
                if (this.endOffsetSlider == null)
                {
                    throw new NullReferenceException();
                }
                this.endOffsetSlider.value = this.beamEndOffset;
            }
            Slider slider2 = this.scrollSpeedSlider;
            if ((bool)((UnityEngine.Object)(slider2)))
            {
                if (this.scrollSpeedSlider == null)
                {
                    throw new NullReferenceException();
                }
                this.scrollSpeedSlider.value = this.textureScrollSpeed;
            }
            this.CreateBeamObjects(); return;
        }
        // RVA: 0x4B8230 VA: 0x1804B8230
        public void CreateBeamObjects()
        {
            this.beamStart = UnityEngine.Object.Instantiate<GameObject>(
                this.beamStartPrefab[(int)this.currentBeam], Vector3.zero, Quaternion.identity, this.beamTransform);
            this.beamEnd = UnityEngine.Object.Instantiate<GameObject>(
                this.beamEndPrefab[(int)this.currentBeam], Vector3.zero, Quaternion.identity, this.beamTransform);
            this.beam = UnityEngine.Object.Instantiate<GameObject>(
                this.beamLineRendererPrefab[(int)this.currentBeam], Vector3.zero, Quaternion.identity, this.beamTransform);
            this.line = this.beam.GetComponent<LineRenderer>();
            this.beamStart.SetActive(false);
            this.beamEnd.SetActive(false);
            this.beam.SetActive(false);
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void Update()
        {
        }
        // RVA: 0x4B8AE0 VA: 0x1804B8AE0
        public void UpdateBeam()
        {
            Text text1 = this.textBeamName;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if ((bool)((UnityEngine.Object)(text1)))
            {
                GameObject[] gameObjectArray1 = this.beamLineRendererPrefab;
                if (gameObjectArray1 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(unchecked((int)(this.currentBeam)))) >= unchecked((uint)(this.beamLineRendererPrefab.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                GameObject gameObject1 = gameObjectArray1[((int)(this.currentBeam))];
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                Text text2 = this.textBeamName;
                string text3 = gameObject1.name;
                if (text2 == null)
                {
                    throw new NullReferenceException();
                }
                text2.text = text3;
            }
            GameObject gameObject2 = this.beamStart;
            UnityEngine.Object.Destroy(gameObject2);
            UnityEngine.Object.Destroy(this.beamEnd);
            UnityEngine.Object.Destroy(this.beam);
            this.CreateBeamObjects(); return;
        }
        // RVA: 0x4B84D0 VA: 0x1804B84D0
        public void ShootBeamInDir(Vector3 start, Vector3 dir)
        {
            this.line.SetPosition(0, start);
            this.beamStart.transform.position = start;

            Vector3 end;
            RaycastHit hit;
            if (Physics.Raycast(start, dir, out hit))
            {
                end = hit.point - dir.normalized * this.beamEndOffset;
            }
            else
            {
                end = this.beamTransform.position + dir * 100f;
            }

            this.beamEnd.transform.position = end;
            this.line.SetPosition(1, end);
            this.beamStart.transform.LookAt(this.beamEnd.transform.position);
            this.beamEnd.transform.LookAt(this.beamStart.transform.position);

            this.line.sharedMaterial.mainTextureScale = new Vector2(Vector3.Distance(start, end) / this.textureLengthScale, 1f);
            this.textureScrollOffset -= Time.deltaTime * this.textureScrollSpeed;
            if (this.textureScrollOffset < 0f) this.textureScrollOffset += 1f;
            this.line.sharedMaterial.mainTextureOffset = new Vector2(this.textureScrollOffset, 0f);
        }
        // RVA: 0x4B8BE0 VA: 0x1804B8BE0
        public RetroFireBeam() : base()
        {
            this.beamEndOffset = 1.0f;
            this.textureScrollSpeed = 8.0f;
            this.textureLengthScale = 3.0f;
            {} return;
        }
    }
}
