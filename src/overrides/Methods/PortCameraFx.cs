using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
public partial class CameraFollowBean
{
    public void Update()
    {
        if (this.falling)
        {
            this.upOffset = Mathf.Lerp(this.upOffset, 10f, Time.deltaTime * 0.35f);
            this.rightOffset = Mathf.Lerp(this.rightOffset, 0f, Time.deltaTime * 0.2f);
            Camera camera = this.camera;
            camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 90f, Time.deltaTime * 0.5f);
        }
        Vector3 vector = Vector3.up * this.upOffset + Vector3.right * this.rightOffset;
        Transform transform = this.transform;
        Vector3 position = transform.position;
        Vector3 position2 = this.target.position;
        float num = Mathf.Clamp01(Time.time * this.speed);
        transform.position = Vector3.Lerp(position, vector + position2, num);
        Quaternion rotation = this.transform.rotation;
        Vector3 forward = this.target.position - this.transform.position;
        Quaternion quaternion = Quaternion.LookRotation(forward);
        this.transform.rotation = Quaternion.Lerp(rotation, quaternion, Time.deltaTime * this.rotationSpeed);
    }
}

public partial class DisableOutOfCameraRange
{
    public void CheckVisibility()
    {
        Vector3 position = MyPlayer.Instance.transform.position;
        Vector3 position2 = this.transform.position;
        if (this.useXZVector)
        {
            position = VectorExtensions.XZVector(position);
            position2 = VectorExtensions.XZVector(position2);
        }
        Vector3 vector = position - position2;
        float num = vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
        if (!this.isVisible)
        {
            if (this.sqrRange > num) this.Show();
            return;
        }
        if (num > this.sqrRange) this.Hide();
    }
}

public partial class ColorblindSimulationImageEffect
{
    public void Update()
    {
        if (this.selectedDeficiency == this.currentDeficiency) return;
        if (this.material == null)
        {
            Debug.Log("ColorblindSimulationImageEffect:: Cannot change deficiency type, no material set.");
        }
        else if (!this.material.HasProperty("_Deficiency"))
        {
            Debug.Log("ColorblindSimulationImageEffect:: The set material is not compatible with this script.");
        }
        else
        {
            this.material.SetInt("_Deficiency", (int)this.selectedDeficiency);
            this.currentDeficiency = this.selectedDeficiency;
            return;
        }
        this.selectedDeficiency = this.currentDeficiency;
    }
}

public partial class FlipAnimationFox
{
    public void Update()
    {
        AnimatorStateInfo currentAnimatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(0);
        if (currentAnimatorStateInfo.IsName("Jump"))
        {
            float normalizedTime = currentAnimatorStateInfo.normalizedTime;
            if (!this.isJumping)
            {
                this.isJumping = true;
                this.OnJumpAnimationStart();
            }
            else if (this.lastAnimationTime > normalizedTime)
            {
                this.OnJumpAnimationFinishOrInterrupted();
                this.OnJumpAnimationStart();
            }
            this.lastAnimationTime = normalizedTime;
        }
        else if (this.isJumping)
        {
            this.isJumping = false;
            this.OnJumpAnimationFinishOrInterrupted();
        }
    }
}

public partial class HoverAnimations
{
    public void LeanRotation()
    {
        MyPlayer myPlayer = MyPlayer.Instance;
        if (myPlayer == null) return;
        Vector3 velocity = myPlayer.playerMovement.GetVelocity();
        Vector3 vector = new Vector3(velocity.x, 0f, velocity.z);
        float magnitude = vector.magnitude;
        if (magnitude < 0.01f)
        {
            this.targetLean = 0f;
        }
        else
        {
            Vector3 vector2 = this.player.InverseTransformDirection(vector.normalized);
            this.targetLean = vector2.x * this.maxLeanAngle * Mathf.Clamp01(magnitude / this.maxSpeedForLean);
        }
        this.currentLean = Mathf.Lerp(this.currentLean, this.targetLean, Mathf.Clamp01(MyTime.deltaTime * this.leanSpeed));
        this.player.localRotation = Quaternion.Euler(this.defaultRotation.x, this.defaultRotation.y, this.currentLean + this.defaultRotation.z);
    }
}

public partial class SlideEffect
{
    public void Update()
    {
        if (MyPlayer.Instance.playerMovement.rb == null)
        {
            this.gameObject.SetActive(false);
            return;
        }
        if (MyPlayer.Instance.character == ECharacter.TonyMcZoom)
        {
            this.gameObject.SetActive(false);
            return;
        }
        float speed = this.playerMovement.GetSpeed();
        if (!this.playerMovement.IsSliding() || this.minSpeed > speed)
        {
            if (this.parent.activeInHierarchy) this.parent.SetActive(false);
            return;
        }
        if (!this.parent.activeInHierarchy) this.parent.SetActive(true);
        this.transform.position = this.playerMovement.GetRbFeetPosition() + this.playerMovement.rb.velocity.normalized * 0.8f;
        this.transform.rotation = Quaternion.LookRotation(this.playerMovement.rb.velocity.normalized);
        if (this.playerMovement.grounded)
        {
            if (!this.dirtParticles.activeInHierarchy) this.dirtParticles.SetActive(true);
        }
        else if (this.dirtParticles.activeInHierarchy)
        {
            this.dirtParticles.SetActive(false);
        }
    }
}

public partial class SkatingAnimations
{
    public void FixedUpdate()
    {
        if (this.playerMovement == null) return;
        Rigidbody rigidbody = this.playerMovement.rb;
        float magnitude = rigidbody.velocity.magnitude;
        this.speedChangeQueue.Enqueue(magnitude - this.previousSpeed);
        if (this.speedChangeQueue.Count > this.averageFrameCount) this.speedChangeQueue.Dequeue();
        float num = 0f;
        foreach (float item in this.speedChangeQueue) num += item;
        float num2 = num / (float)this.speedChangeQueue.Count;
        bool flag = num2 > this.speedChangeThreshold;
        if (num2 > -0.02f)
        {
            Vector3 origin = this.transform.position + Vector3.up;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit raycastHit, 1.5f, GameManager.Instance.whatIsGround)
                && Vector3.Angle(Vector3.up, raycastHit.normal) > 5f && rigidbody.velocity.y > 1f)
            {
                flag = true;
            }
        }
        this.previousSpeed = magnitude;
        Vector3 forward = this.transform.forward;
        this.rotationChangeQueue.Enqueue(Vector3.Angle(this.previousForward, forward));
        if (this.rotationChangeQueue.Count > this.averageFrameCount) this.rotationChangeQueue.Dequeue();
        float num3 = 0f;
        foreach (float item2 in this.rotationChangeQueue) num3 += item2;
        float num4 = num3 / (float)this.rotationChangeQueue.Count;
        if (num4 > this.rotationChangeThreshold) flag = true;
        this.previousForward = forward;
        if (Time.time >= this.nextKickTime && this.playerMovement.GetWishDir().sqrMagnitude > 1e-10f)
        {
            this.nextKickTime = Time.time + UnityEngine.Random.Range(this.minKickInterval, this.maxKickInterval);
            flag = true;
        }
        bool flag2 = this.playerMovement.GetWishDir().sqrMagnitude < 1e-10f && rigidbody.velocity.magnitude < this.idleThreshold;
        this.animator.SetBool("idle", flag2);
        this.animator.SetBool("kicking", flag);
    }
}

public partial class SpinAroundCharacter
{
    public void Update()
    {
        if (this.target == null) return;
        this.transform.position = this.target.position;
        float num = Time.time * this.rotationSpeed;
        num = Mathf.Repeat(num, 240f);
        num = Mathf.Clamp(num, 0f, 240f);
        num = 120f - Mathf.Abs(num - 120f) - 60f;
        this.currentAngle = Mathf.Lerp(this.currentAngle, num, Mathf.Clamp01(Time.deltaTime * 0.5f));
        this.transform.rotation = Quaternion.Euler(0f, this.currentAngle * 0.017453292f, 0f);
        this.camera.localPosition = new Vector3(0f, this.cameraHeight, -this.distanceFromTarget);
        this.camera.LookAt(this.target.position + this.targetOffset);
    }
}

public partial class VelocityParticles
{
    public void Update()
    {
        Vector3 position = this.transform.position;
        Vector3 vector = (position - this.previousPos) / Time.deltaTime;
        float num = Mathf.Clamp01(Time.deltaTime * 20f);
        this.velocity = Vector3.Lerp(this.velocity, vector, num);
        for (int i = 0; i < this.velocityModules.Length; i++)
        {
            this.velocityModules[i].x = this.velocity.x;
            this.velocityModules[i].y = this.velocity.y;
            this.velocityModules[i].z = this.velocity.z;
        }
        this.previousPos = position;
    }
}

public partial class Water
{
    public void Update()
    {
        if (PlayerCamera.Instance == null) return;
        if (!this.isCameraUnder)
        {
            if (this.transform.position.y > PlayerCamera.Instance.transform.position.y)
            {
                this.isCameraUnder = true;
                Action<Water> action = Water.A_CameraEnterWater;
                if (action != null) action(this);
            }
        }
        else if (PlayerCamera.Instance.transform.position.y > this.transform.position.y)
        {
            this.isCameraUnder = false;
            Action<Water> action = Water.A_CameraExitWater;
            if (action != null) action(this);
        }
        if (!this.isPlayerUnder)
        {
            Vector3 feetPosition = MyPlayer.Instance.GetFeetPosition();
            if (!(this.transform.position.y - this.threshold > feetPosition.y)) return;
            if (MyTime.time > this.nextDamageTime + 4f)
            {
                PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
                this.damage = (float)Mathf.FloorToInt(Mathf.Clamp((float)playerHealth.maxHp * 0.005f - 1f, 0f, (float)PlayerHealth.maxMaxHp) + 1f);
            }
            this.isPlayerUnder = true;
            if (MyTime.time > this.nextSplashTime && MyPlayer.Instance.playerMovement.fallSpeed < -1f && this.splashFx != null)
            {
                UnityEngine.Object.Instantiate(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
                this.nextSplashTime = MyTime.time + this.splashInterval;
            }
            Action<Water> action2 = Water.A_PlayerEnterWater;
            if (action2 != null) action2(this);
            return;
        }
        Vector3 feetPosition2 = MyPlayer.Instance.GetFeetPosition();
        if (!(feetPosition2.y > this.transform.position.y - this.threshold)) return;
        this.isPlayerUnder = false;
        Action<Water> action3 = Water.A_PlayerExitWater;
        if (action3 != null) action3(this);
        if (MyTime.time > this.nextSplashTime && MyPlayer.Instance.playerMovement.fallSpeed > 1f && this.splashFx != null)
        {
            UnityEngine.Object.Instantiate(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
            this.nextSplashTime = MyTime.time + this.splashInterval;
        }
    }
}

public partial class AnimatedOutline
{
    public void Start()
    {
        UnityEngine.UI.Image image = this.GetComponent<UnityEngine.UI.Image>();
        if (image != null)
        {
            Material material = image.material;
            material.SetVector("_RectSize", new Vector4(image.rectTransform.rect.width, image.rectTransform.rect.height, 0f, 0f));
        }
    }
}

public partial class Outline
{
    public sealed partial class __c
    {
        public KeyValuePair<Vector3, int> _SmoothNormals_b__30_0(Vector3 vertex, int index)
        {
            return new KeyValuePair<Vector3, int>(vertex, index);
        }

        public Vector3 _SmoothNormals_b__30_1(KeyValuePair<Vector3, int> pair)
        {
            return pair.Key;
        }
    }
}

namespace Assets.Scripts.Objects.Particles___Effects.ParticleOpacity
{
    public partial class ParticleOpacity
    {
        public float GetAutoOpacity()
        {
            if (!this.useProjectileAutoOpacity) return 1f;
            if (!this.useScaleWithoutProjectileData)
            {
                if (this.projectileBase == null) return 1f;
                if (this.projectileBase.weaponBase == null) return 1f;
            }
            if (SaveManager.__field_Instance.config.cfVisualsSettings.particle_auto_opacity == 0) return 1f;
            float size = WeaponUtility.GetAttackSizeMultiplier(this.useScaleWithoutProjectileData ? this.constantAttack.weaponBase : this.projectileBase.weaponBase);
            if (size < this.autoMinSize) return 1f;
            float t = Mathf.Clamp01((size - this.autoMinSize) / (this.autoMaxSize - this.autoMinSize));
            return Mathf.Lerp(1f, this.minOpacity, t);
        }

        public void Refresh(bool force = false)
        {
            if (this.readyAtTime > Time.time && !force) return;
            this.readyAtTime = Time.time + this.cooldown;
            float particleOpacity = SaveManager.__field_Instance.config.cfVisualsSettings.particle_opacity;
            float opacity = this.GetAutoOpacity() * particleOpacity;
            if (this.opacityCurve == ParticleOpacity.EOpacityCurve.OutCirc)
            {
                opacity = Easing.OutCubic(opacity);
            }
            else if (this.opacityCurve == ParticleOpacity.EOpacityCurve.Custom)
            {
                opacity = this.customCurve.Evaluate(opacity);
            }
            if (Mathf.Abs(opacity - this.lastSetOpacity) < 0.01f && opacity > 0f && this.lastSetOpacity > 0f) return;
            this.lastSetOpacity = opacity;
            if (opacity <= 0f)
            {
                this.isHidden = true;
                foreach (ParticleSystem particleSystem in this.particleSystems)
                {
                    ParticleSystem.EmissionModule emission = particleSystem.emission;
                    emission.enabled = false;
                    particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
                foreach (TrailRenderer trail in this.trails) trail.enabled = false;
                foreach (LineRenderer line in this.lines) line.enabled = false;
                foreach (MeshRenderer mesh in this.meshRenderer) mesh.enabled = false;
                return;
            }
            if (this.isHidden)
            {
                this.isHidden = false;
                foreach (ParticleSystem particleSystem2 in this.particleSystems)
                {
                    ParticleSystem.EmissionModule emission2 = particleSystem2.emission;
                    emission2.enabled = true;
                }
                foreach (TrailRenderer trail2 in this.trails) trail2.enabled = true;
                foreach (LineRenderer line2 in this.lines) line2.enabled = true;
                foreach (MeshRenderer mesh2 in this.meshRenderer) mesh2.enabled = true;
            }
            for (int i = 0; i < this.particleSystems.Length; i++)
            {
                ParticleSystem.MainModule main3 = this.particleSystems[i].main;
                ParticleSystem.MinMaxGradient startColor = main3.startColor;
                Color color = startColor.color;
                color.a = (this.defaultOpacitiesParticles != null && i < this.defaultOpacitiesParticles.Length)
                    ? opacity * this.defaultOpacitiesParticles[i]
                    : color.a * opacity;
                startColor.color = color;
                main3.startColor = startColor;
            }
            for (int j = 0; j < this.trails.Length; j++)
            {
                Color startColor2 = this.trails[j].startColor;
                Color endColor = this.trails[j].endColor;
                float a = (this.defaultOpacitiesTrailsStart != null && j < this.defaultOpacitiesTrailsStart.Length)
                    ? opacity * this.defaultOpacitiesTrailsStart[j]
                    : startColor2.a * opacity;
                float a2 = (this.defaultOpacitiesTrailsEnd != null && j < this.defaultOpacitiesTrailsEnd.Length)
                    ? opacity * this.defaultOpacitiesTrailsEnd[j]
                    : endColor.a * opacity;
                this.trails[j].startColor = new Color(startColor2.r, startColor2.g, startColor2.b, a);
                this.trails[j].endColor = new Color(endColor.r, endColor.g, endColor.b, a2);
            }
            for (int k = 0; k < this.lines.Length; k++)
            {
                Color startColor3 = this.lines[k].startColor;
                Color endColor2 = this.lines[k].endColor;
                float a3 = (this.defaultOpacitiesLinesStart != null && k < this.defaultOpacitiesLinesStart.Length)
                    ? opacity * this.defaultOpacitiesLinesStart[k]
                    : startColor3.a * opacity;
                float a4 = (this.defaultOpacitiesLinesEnd != null && k < this.defaultOpacitiesLinesEnd.Length)
                    ? opacity * this.defaultOpacitiesLinesEnd[k]
                    : endColor2.a * opacity;
                this.lines[k].startColor = new Color(startColor3.r, startColor3.g, startColor3.b, a3);
                this.lines[k].endColor = new Color(endColor2.r, endColor2.g, endColor2.b, a4);
            }
            for (int l = 0; l < this.meshRenderer.Length; l++)
            {
                Material material = this.meshRenderer[l].sharedMaterial;
                Color color2 = material.color;
                material.color = new Color(color2.r, color2.g, color2.b, opacity);
            }
        }

        public void TryValidate()
        {
            this.particleSystems = this.GetComponentsInChildren<ParticleSystem>();
            this.defaultOpacitiesParticles = new float[this.particleSystems.Length];
            for (int i = 0; i < this.particleSystems.Length; i++)
            {
                ParticleSystem.MainModule main = this.particleSystems[i].main;
                this.defaultOpacitiesParticles[i] = main.startColor.color.a;
            }
            this.trails = this.GetComponentsInChildren<TrailRenderer>();
            this.defaultOpacitiesTrailsStart = new float[this.trails.Length];
            this.defaultOpacitiesTrailsEnd = new float[this.trails.Length];
            for (int j = 0; j < this.trails.Length; j++)
            {
                this.defaultOpacitiesTrailsStart[j] = this.trails[j].startColor.a;
                this.defaultOpacitiesTrailsEnd[j] = this.trails[j].endColor.a;
            }
            this.lines = this.GetComponentsInChildren<LineRenderer>();
            this.defaultOpacitiesLinesStart = new float[this.lines.Length];
            this.defaultOpacitiesLinesEnd = new float[this.lines.Length];
            for (int k = 0; k < this.lines.Length; k++)
            {
                this.defaultOpacitiesLinesStart[k] = this.lines[k].startColor.a;
                this.defaultOpacitiesLinesEnd[k] = this.lines[k].endColor.a;
            }
            this.effectPlayer = this.GetComponentInChildren<EffectPlayer>();
            if (this.useProjectileAutoOpacity)
            {
                this.projectileBase = this.GetComponent<ProjectileBase>();
            }
        }
    }
}
