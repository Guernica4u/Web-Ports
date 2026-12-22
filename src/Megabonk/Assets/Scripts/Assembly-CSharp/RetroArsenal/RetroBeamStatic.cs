using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5817

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace RetroArsenal
{

    public partial class RetroBeamStatic : MonoBehaviour
    {
        public GameObject beamLineRendererPrefab; // 0x20
        public GameObject beamStartPrefab; // 0x28
        public GameObject beamEndPrefab; // 0x30
        [global::System.NonSerialized] public GameObject beamStart; // 0x38
        [global::System.NonSerialized] public GameObject beamEnd; // 0x40
        [global::System.NonSerialized] public GameObject beam; // 0x48
        [global::System.NonSerialized] public LineRenderer line; // 0x50
        public bool beamCollides; // 0x58
        public float beamLength; // 0x5c
        public float beamEndOffset; // 0x60
        public float textureScrollSpeed; // 0x64
        public float textureLengthScale; // 0x68
        public float widthMultiplier; // 0x6c
        [global::System.NonSerialized] public float customWidth; // 0x70
        [global::System.NonSerialized] public float originalWidth; // 0x74
        [global::System.NonSerialized] public float lerpValue; // 0x78
        public float pulseSpeed; // 0x7c
        [global::System.NonSerialized] public bool pulseExpanding; // 0x80
        // RVA: 0x4BF3D0 VA: 0x1804BF3D0
        public void Start()
        {
            this.SpawnBeam();
            if (this.line == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.line.startWidth;
            this.originalWidth = real1;
            this.customWidth = real1 * this.widthMultiplier;
        }
        // RVA: 0x4BE900 VA: 0x1804BE900
        public void FixedUpdate()
        {
            if (this.beam != null)
            {
                this.line.SetPosition(0, this.transform.position);
                Vector3 end;
                RaycastHit hit;
                if (this.beamCollides && Physics.Raycast(this.transform.position, this.transform.forward, out hit))
                {
                    end = hit.point - this.transform.forward * this.beamEndOffset;
                    if (Vector3.Distance(this.transform.position, end) > this.beamLength)
                        end = this.transform.position + this.transform.forward * this.beamLength;
                }
                else
                {
                    end = this.transform.position + this.transform.forward * this.beamLength;
                }
                this.line.SetPosition(1, end);
                this.beamStart.transform.position = this.transform.position;
                this.beamStart.transform.LookAt(end);
                this.beamEnd.transform.position = end;
                this.beamEnd.transform.LookAt(this.beamStart.transform.position);

                this.line.material.mainTextureScale = new Vector2(Vector3.Distance(this.transform.position, end) / this.textureLengthScale, 1f);
                Vector2 offset = this.line.material.mainTextureOffset;
                offset.x -= Time.deltaTime * this.textureScrollSpeed;
                this.line.material.mainTextureOffset = offset;
            }

            if (this.pulseExpanding) this.lerpValue += Time.deltaTime * this.pulseSpeed;
            else this.lerpValue -= Time.deltaTime * this.pulseSpeed;
            if (this.lerpValue >= 1f)
            {
                this.pulseExpanding = false;
                this.lerpValue = 1f;
            }
            else if (this.lerpValue <= 0f)
            {
                this.pulseExpanding = true;
                this.lerpValue = 0f;
            }

            float width = this.originalWidth + (this.customWidth - this.originalWidth) * Mathf.Clamp01(Mathf.Sin(this.lerpValue * Mathf.PI));
            this.line.startWidth = width;
            this.line.endWidth = width;
        }
        // RVA: 0x4BF080 VA: 0x1804BF080
        public void SpawnBeam()
        {
            float real1;
            float real2;
            float real3;
            GameObject gameObject5;
            GameObject gameObject9;
            GameObject gameObject1 = this.beamLineRendererPrefab;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!((bool)((UnityEngine.Object)(gameObject1))))
            {
                goto L_1804bf3c7;
            }
            GameObject gameObject2 = this.beamLineRendererPrefab;
            GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2);
            this.beam = gameObject3;
            if (this.beam != null)
            {
                goto L_1804bf3c9;
            }
            var obj8 = this.beam;
            L_1804bf3c6:
            throw new NullReferenceException();
            L_1804bf3c9:
            Transform transform1 = this.beam.transform;
            Transform transform2 = this.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform2.position;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            float real4 = vector31.z;
            float real5 = vector31.z;
            float real6 = vector31.y;
            float real7 = vector31.x;
            float real8 = vector31.x;
            float real9 = vector31.y;
            transform1.position = new Vector3 { x = real7, y = real6, z = real5 };
            if (this.beam == null)
            {
                throw new NullReferenceException();
            }
            Transform transform3 = this.beam.transform;
            Transform transform4 = this.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            transform3.parent = transform4;
            if (this.beam == null)
            {
                throw new NullReferenceException();
            }
            Transform transform5 = this.beam.transform;
            Transform transform6 = this.transform;
            if (transform6 == null)
            {
                throw new NullReferenceException();
            }
            Quaternion quaternion1 = transform6.rotation;
            if (transform5 == null)
            {
                throw new NullReferenceException();
            }
            float real11 = quaternion1.x;
            float real12 = quaternion1.y;
            float real13 = quaternion1.z;
            float real14 = quaternion1.w;
            float real15 = quaternion1.x;
            float real16 = quaternion1.y;
            float real17 = quaternion1.z;
            float real18 = quaternion1.w;
            transform5.rotation = new Quaternion { x = real11, y = real12, z = real13, w = real14 };
            GameObject gameObject4 = this.beam;
            if (gameObject4 == null)
            {
                throw new NullReferenceException();
            }
            LineRenderer lineRenderer1 = gameObject4.GetComponent<LineRenderer>();
            this.line = lineRenderer1;
            if (this.line == null)
            {
                throw new NullReferenceException();
            }
            this.line.useWorldSpace = true;
            if (this.line == null)
            {
                throw new NullReferenceException();
            }
            this.line.positionCount = 2;
            if (!((bool)((UnityEngine.Object)(this.beamStartPrefab))))
            {
                gameObject5 = null;
            }
            else
            {
                if (this.beam == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject6 = this.beamStartPrefab;
                Transform transform7 = this.beam.transform;
                GameObject gameObject7 = UnityEngine.Object.Instantiate<GameObject>(gameObject6, transform7);
                gameObject5 = gameObject7;
            }
            this.beamStart = gameObject5;
            GameObject gameObject8 = this.beamEndPrefab;
            if (!((bool)((UnityEngine.Object)(gameObject8))))
            {
                gameObject9 = null;
            }
            else
            {
                if (this.beam == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject10 = this.beamEndPrefab;
                Transform transform8 = this.beam.transform;
                GameObject gameObject11 = UnityEngine.Object.Instantiate<GameObject>(gameObject10, transform8);
                gameObject9 = gameObject11;
            }
            this.beamEnd = gameObject9;
            return;
            goto L_1804bf3c8;
            L_1804bf3c7:
            GameObject gameObject12 = this.gameObject;
            if (gameObject12 == null)
            {
                throw new NullReferenceException();
            }
            string text1 = gameObject12.name;
            string text2 = "A prefab with a line renderer must be assigned to the `beamLineRendererPrefab` field in the RetroArsenalBeamStatic script on ";
            string text3 = string.Concat(text2, text1);
            {} return;
            L_1804bf3c8: ;
        }
        // RVA: 0x4BF410 VA: 0x1804BF410
        public RetroBeamStatic() : base()
        {
            this.beamCollides = true;
            this.beamLength = 100.0f;
            this.textureLengthScale = 1.0f;
            this.widthMultiplier = 1.5f;
            this.pulseSpeed = 1.0f;
            this.pulseExpanding = true;
            {} return;
        }
    }
}
