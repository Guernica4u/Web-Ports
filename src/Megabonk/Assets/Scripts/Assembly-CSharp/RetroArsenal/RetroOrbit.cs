using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5809

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace RetroArsenal
{

    public partial class RetroOrbit : MonoBehaviour
    {
        public Transform target; // 0x20
        public Vector3 cameraOffset; // 0x28
        public float defaultDistance; // 0x34
        [global::System.NonSerialized] public float _currentDistance; // 0x38
        public float xSpeed; // 0x3c
        public float ySpeed; // 0x40
        public float yMinLimit; // 0x44
        public float yMaxLimit; // 0x48
        public float distanceMin; // 0x4c
        public float distanceMax; // 0x50
        public float zoomLerpSpeed; // 0x54
        public float smoothingFactor; // 0x58
        public float collisionOffset; // 0x5c
        [global::System.NonSerialized] public float rotationYAxis; // 0x60
        [global::System.NonSerialized] public float rotationXAxis; // 0x64
        [global::System.NonSerialized] public float velocityX; // 0x68
        [global::System.NonSerialized] public float velocityY; // 0x6c
        [global::System.NonSerialized] public Vector3 originalTargetPosition; // 0x70
        // RVA: 0x4BACE0 VA: 0x1804BACE0
        public void Start()
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                goto L_1804badd5;
            }
            L_1804badd4:
            throw new NullReferenceException();
            L_1804badd5:
            Vector3 vector31 = transform1.eulerAngles;
            this.rotationXAxis = vector31.x;
            this.rotationYAxis = vector31.y;
            float real1 = vector31.x;
            float real2 = vector31.y;
            float real3 = vector31.z;
            Rigidbody rigidbody1 = (((Component)this)).GetComponent<Rigidbody>();
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (((bool)((UnityEngine.Object)(rigidbody1))))
            {
                Rigidbody rigidbody2 = (((Component)this)).GetComponent<Rigidbody>();
                if (rigidbody2 == null)
                {
                    throw new NullReferenceException();
                }
                rigidbody2.freezeRotation = true;
            }
            this._currentDistance = this.defaultDistance;
            if (this.target == null)
            {
                throw new NullReferenceException();
            }
            vector31 = this.target.position;
            float real4 = vector31.x;
            float real5 = vector31.x;
            float real6 = vector31.y;
            float real7 = vector31.y;
            this.originalTargetPosition.x = real5;
            this.originalTargetPosition.y = real7;
            float real8 = vector31.z;
            this.originalTargetPosition.z = real8;
        }
        // RVA: 0x4BA700 VA: 0x1804BA700
        public void LateUpdate()
        {
            if (this.target == null) return;

            if (Input.GetMouseButton(1))
            {
                this.velocityX += this.xSpeed * Input.GetAxis("Mouse X") * this._currentDistance * 0.02f;
                this.velocityY += Input.GetAxis("Mouse Y") * this.ySpeed * 0.02f;
            }

            this.rotationYAxis += this.velocityX;
            this.rotationXAxis -= this.velocityY;
            this.rotationXAxis = Mathf.Clamp(this.rotationXAxis, this.yMinLimit, this.yMaxLimit);

            Quaternion rotation = Quaternion.Euler(this.rotationXAxis, this.rotationYAxis, 0f);

            this.defaultDistance = Mathf.Clamp(
                this.defaultDistance - Input.GetAxis("Mouse ScrollWheel") * 10f, this.distanceMin, this.distanceMax);

            Vector3 direction = this.transform.position - this.target.position;
            RaycastHit hit;
            float desiredDistance;
            if (Physics.Raycast(this.target.position, direction, out hit, this.defaultDistance))
            {
                if (hit.collider.gameObject.name.Contains("Missile")) desiredDistance = this.defaultDistance;
                else if (hit.collider.gameObject.name.Contains("Obstacle")) desiredDistance = this.defaultDistance;
                else desiredDistance = hit.distance - this.collisionOffset;
            }
            else
            {
                desiredDistance = this.defaultDistance;
            }

            this._currentDistance = Mathf.Lerp(
                this._currentDistance, desiredDistance, Mathf.Clamp01(Time.deltaTime * this.zoomLerpSpeed));

            Vector3 negDistance = new Vector3(0f, 0f, -this._currentDistance);
            Vector3 position = this.target.position + rotation * negDistance;
            this.transform.rotation = rotation;
            this.transform.position = position + rotation * this.cameraOffset;

            this.velocityX = Mathf.Lerp(this.velocityX, 0f, Mathf.Clamp01(Time.deltaTime * this.smoothingFactor));
            this.velocityY = Mathf.Lerp(this.velocityY, 0f, Mathf.Clamp01(Time.deltaTime * this.smoothingFactor));
        }
        // RVA: 0x4BADE0 VA: 0x1804BADE0
        public RetroOrbit() : base()
        {
            unsafe
            {
                this.cameraOffset.x = -2.0f;
                { this.cameraOffset.y = 0.5f; this.cameraOffset.z = default; }
                this.defaultDistance = 5.0f;
                this._currentDistance = 5.0f;
                this.xSpeed = 1.0f;
                this.ySpeed = 1.0f;
                this.yMinLimit = -20.0f;
                this.yMaxLimit = 80.0f;
                this.distanceMin = 0.5f;
                this.distanceMax = 15.0f;
                this.zoomLerpSpeed = 2.0f;
                this.smoothingFactor = 2.0f;
                this.collisionOffset = 0.2f;
                {} return;
            }
        }
    }
}
