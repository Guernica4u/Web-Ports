using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace RetroArsenal
{
    public partial class RetroBeamStatic : MonoBehaviour
    {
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
    }

    public partial class RetroEffectCycler : MonoBehaviour
    {
        // iterator state machine for EffectLoop: spawn the selected effect, tame its light/sound and
        // play its particle systems, wait loopLength, then destroy it and advance (or repeat).
        public sealed partial class _EffectLoop_d__15
        {
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    RetroEffectCycler cycler = this.__4__this;
                    cycler.currentEffect = UnityEngine.Object.Instantiate<GameObject>(
                        cycler.listOfEffects[cycler.effectIndex], cycler.transform.position, cycler.transform.rotation);

                    if (cycler.disableLights)
                    {
                        Light light = cycler.currentEffect.GetComponent<Light>();
                        if (light != null) light.enabled = false;
                    }
                    if (cycler.disableSound)
                    {
                        AudioSource audioSource = cycler.currentEffect.GetComponent<AudioSource>();
                        if (audioSource != null) audioSource.enabled = false;
                    }

                    ParticleSystem[] particleSystems = cycler.currentEffect.GetComponentsInChildren<ParticleSystem>();
                    for (int i = 0; i < particleSystems.Length; i++) particleSystems[i].Play();

                    this.__2__current = new WaitForSeconds(cycler.loopLength);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    RetroEffectCycler cycler = this.__4__this;
                    UnityEngine.Object.Destroy(cycler.currentEffect);
                    if (cycler.autoMode)
                    {
                        if (cycler.effectIndex < cycler.listOfEffects.Count - 1) cycler.effectIndex++;
                        else cycler.effectIndex = 0;
                        cycler.RestartEffect();
                    }
                    else
                    {
                        cycler.PlayEffect();
                    }
                }
                return false;
            }
        }
    }

    public partial class RetroFireBeam : MonoBehaviour
    {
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
    }

    public partial class RetroFireProjectile : MonoBehaviour
    {
        public void ShootProjectile()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Vector3 direction;
            if (Physics.Raycast(ray, out hit, 100f))
                direction = hit.point - this.spawnPosition.position;
            else
                direction = ray.direction;
            direction = direction.normalized;

            Vector3 position = this.spawnPosition.position + direction * this.spawnOffset;
            GameObject projectile = UnityEngine.Object.Instantiate<GameObject>(
                this.projectiles[this.currentProjectile], position, Quaternion.identity);
            projectile.transform.LookAt(position + direction * 10f);
            Rigidbody body = projectile.GetComponent<Rigidbody>();
            body.AddForce(direction * this.speed);
        }

        public void UpdateGunPositionAndRotation()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Vector3 target;
            if (Physics.Raycast(ray, out hit))
                target = hit.point;
            else
                target = ray.origin + ray.direction * 100f;

            Vector3 direction = (target - this.transform.position).normalized;
            Quaternion rotation = Quaternion.Euler(
                -Mathf.Asin(direction.y) * Mathf.Rad2Deg,
                Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg,
                0f);

            if (this.instantiatedGun != null)
            {
                this.instantiatedGun.transform.rotation = Quaternion.Slerp(
                    this.instantiatedGun.transform.rotation, rotation, Time.deltaTime * 10f);
                this.instantiatedGun.transform.position =
                    this.spawnPosition.position - this.instantiatedGun.transform.forward * this.gunOffset;
            }
        }

        // iterator state machine for Shoot: fire once, block re-fire for fireRate seconds.
        public sealed partial class _Shoot_d__17
        {
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this.__4__this.canShoot = false;
                    this.__4__this.ShootProjectile();
                    this.__2__current = new WaitForSeconds(this.__4__this.fireRate);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    this.__4__this.canShoot = true;
                }
                return false;
            }
        }
    }

    public partial class RetroLoopScript : MonoBehaviour
    {
        // iterator state machine for EffectLoop: spawn chosenEffect, wait loopTimeLimit, destroy it
        // and start the next loop.
        public sealed partial class _EffectLoop_d__7
        {
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    RetroLoopScript script = this.__4__this;
                    this._effectPlayer_5__2 = UnityEngine.Object.Instantiate<GameObject>(
                        script.chosenEffect, script.transform.position, script.transform.rotation);
                    this._effectPlayer_5__2.transform.localScale =
                        new Vector3(script.spawnScale, script.spawnScale, script.spawnScale);

                    if (script.disableLights)
                    {
                        Light light = this._effectPlayer_5__2.GetComponent<Light>();
                        if (light != null) light.enabled = false;
                    }
                    if (script.disableSound)
                    {
                        AudioSource audioSource = this._effectPlayer_5__2.GetComponent<AudioSource>();
                        if (audioSource != null) audioSource.enabled = false;
                    }

                    this.__2__current = new WaitForSeconds(script.loopTimeLimit);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    UnityEngine.Object.Destroy(this._effectPlayer_5__2);
                    this.__4__this.StartCoroutine("EffectLoop");
                }
                return false;
            }
        }
    }

    public partial class RetroOrbit : MonoBehaviour
    {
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
    }

    public partial class RetroProjectileScript : MonoBehaviour
    {
        public void FixedUpdate()
        {
            if (this.destroyed) return;

            float radius = this.sphereCollider != null ? this.sphereCollider.radius : this.colliderRadius;
            Vector3 direction = this.rb.velocity;
            float magnitude = direction.magnitude;
            if (this.rb.useGravity)
            {
                direction += Physics.gravity * Time.deltaTime;
                magnitude = direction.magnitude;
            }

            RaycastHit hit;
            if (Physics.SphereCast(this.myTransform.position, radius, direction, out hit, magnitude * Time.deltaTime))
            {
                this.myTransform.position = hit.point + hit.normal * this.collideOffset;
                GameObject impact = UnityEngine.Object.Instantiate<GameObject>(
                    this.impactParticle, this.myTransform.position, Quaternion.FromToRotation(Vector3.up, hit.normal));
                if (hit.transform.tag == "Target")
                {
                    RetroTarget target = hit.transform.GetComponent<RetroTarget>();
                    if (target != null) target.OnHit();
                }

                for (int i = 0; i < this.trailParticles.Length; i++)
                {
                    GameObject trail = this.trailParticles[i];
                    Transform trailTransform = this.myTransform.Find(this.projectileParticle.name + "/" + trail.name);
                    trailTransform.gameObject.transform.parent = null;
                    UnityEngine.Object.Destroy(trailTransform.gameObject, 3f);
                }
                UnityEngine.Object.Destroy(this.projectileParticle, 3f);
                UnityEngine.Object.Destroy(impact, 5f);
                this.DestroyMissile();
            }
            else
            {
                this.destroyTimer += Time.deltaTime;
                if (this.destroyTimer >= 5f) this.DestroyMissile();
            }

            this.RotateTowardsDirection();
        }

        public void DestroyMissile()
        {
            this.destroyed = true;
            for (int i = 0; i < this.trailParticles.Length; i++)
            {
                GameObject trail = this.trailParticles[i];
                Transform trailTransform = this.myTransform.Find(this.projectileParticle.name + "/" + trail.name);
                trailTransform.gameObject.transform.parent = null;
                UnityEngine.Object.Destroy(trailTransform.gameObject, 3f);
            }
            UnityEngine.Object.Destroy(this.projectileParticle, 3f);
            UnityEngine.Object.Destroy(this.gameObject);

            ParticleSystem[] particleSystems = this.GetComponentsInChildren<ParticleSystem>();
            for (int i = 1; i < particleSystems.Length; i++)
            {
                if (particleSystems[i].gameObject.name.Contains("Trail"))
                {
                    particleSystems[i].transform.SetParent(null);
                    UnityEngine.Object.Destroy(particleSystems[i].gameObject, 2f);
                }
            }
        }
    }

    public partial class RetroTarget : MonoBehaviour
    {
        // iterator state machine for Respawn: wait respawnTime, then show the target again.
        public sealed partial class _Respawn_d__14
        {
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this.__2__current = new WaitForSeconds(this.__4__this.respawnTime);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    this.__4__this.SpawnTarget();
                }
                return false;
            }
        }
    }
}

namespace RetroArsenalLib
{
    public partial class RetroLibCanvas : MonoBehaviour
    {
        public void Update()
        {
            if (this.MouseOverButton) return;
            if (!Input.GetMouseButtonUp(0)) return;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out this.rayHit)) return;
            RetroVFXLibrary.GlobalAccess.SpawnParticleEffect(this.rayHit.point);
        }

        public void SpawnCurrentParticleEffect()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out this.rayHit)) return;
            RetroVFXLibrary.GlobalAccess.SpawnParticleEffect(this.rayHit.point);
        }
    }
}
