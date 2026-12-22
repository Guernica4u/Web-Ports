using System;
using UnityEngine;
using UnityEngine.Splines;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies (work/ported_raw/PlayerMovement.cs) and, where the lifter lost a value,
// from the native code (tools/disasm.py). Same order of operations as the original.
public partial class PlayerMovement
{
    public void UpdateTickRate(int tickRate) => SetTickCounters(tickRate * 0.02f);

    public void Initialize()
    {
        if (PlayerMovement.Instance != null) return;
        PlayerMovement.Instance = this;
        this.movementValues = new PlayerMovementValues();
        this.UpdateTickRate(Mathf.RoundToInt(1f / Time.fixedDeltaTime));
        this.rb = GetComponent<Rigidbody>();
        this.playerScale = this.transform.localScale;
        this.crouchScale = this.playerScale;
        this.playerCollider = GetComponent<CapsuleCollider>();
        this.playerHeight = this.playerCollider.height;
        this.__field_playerRadius = this.playerCollider.radius;
        this.rb.sleepThreshold = 0f;
        this.inputState = default;
        this.headHeight = this.head.position - this.rb.position;
        this.crouchHeadHeight = this.headHeight;
        this.feetHeight = this.rb.position - this.feet.position;
        this.standingFeetOffset = this.rb.position - this.feet.position;
        this.crouchingFeetOffset = this.standingFeetOffset;
    }

    public void ResetState(ECharacter character, Vector3 dir)
    {
        this.Initialize();
        this.surface = FrictionModifier.EFrictionSurface.Normal;
        this.isUnderwater = false;
        this.currentCharacter = character;
        this.rb.velocity = Vector3.zero;
        this.rb.angularVelocity = Vector3.zero;
        this.__field_crouchState = CrouchState.None;
        this.transform.localScale = this.playerScale;
        this.resetJumpCounter = this.jumpCounterResetTime;
        this.resetPushCounter = this.resetPushCounterValue;
        this.slideCooldownCounter = this.slideCooldownCounterMax;
        this.crouchCooldownCounter = this.crouchCooldownCounterMax;
        this.justLandedCounter = this.justLandedCounterMax;
        this.justUncrouchedCounter = this.justUncrouchedCounterMax;
        this.climbCancel = this.climbCancelTicks;
        this.fallSpeed = 0f;
        this.justUncrouched = false;
        this.readyToJump = true;
        this.pushMultiplier = 1f;
        this.onLadder = false;
        this.pushed = false;
        this.readyToCrouch = true;
        this.readyToSlide = true;
        this.justLanded = false;
        this.onLadderLastFrame = false;
        this.SetBetterInput(default);
        this.movementValues.CreateMovement(this.rb, character);
        this.orientation.rotation = Quaternion.LookRotation(dir);
    }

    public void SetBetterInput(InputState input)
    {
        this.inputState = input;
        this.x = input.moveHorizontal;
        this.y = input.moveVertical;
        this.jumping = input.jumping;
        this.crouching = input.crouching;
    }

    public Vector3 GetRailPosition() => (Vector3)this.rail.splineContainer.EvaluatePosition(this.progress) + Vector3.up * this.feetHeight.y;
    public Vector3 GetGrindNormal() => this.rail.splineContainer.EvaluateUpVector(this.progress);
    public Vector3 GetGrindDirection() => (Vector3)this.rail.splineContainer.EvaluateTangent(this.progress) * this.railDirectionMultiplier;

    public float FindClosestPointOnSpline(SplineContainer spline, Vector3 position)
    {
        float best = float.MaxValue, at = 0f;
        for (int i = 0; i <= 100; i++)
        {
            float t = i / 100f, d = Vector3.Distance(position, spline.EvaluatePosition(t));
            if (d < best) { best = d; at = t; }
        }
        return at;
    }

    public void StartRail(Rail rail)
    {
        this.rail = rail;
        this.canJumpOffRailTime = Time.fixedDeltaTime + MyTime.time;
        this.railSpeed = Mathf.Max(this.rb.velocity.magnitude, this.currentMaxSpeed * 1.5f);
        this.progress = this.FindClosestPointOnSpline(rail.splineContainer, this.transform.position);
        Vector3 tangent = rail.splineContainer.EvaluateTangent(this.progress);
        this.railDirectionMultiplier = Vector3.Dot(tangent, this.rb.velocity) >= 0f ? 1f : -1f;
        this.railOffsetPosition = this.rb.position - this.GetRailPosition();
        this.railOffsetPositionTimer = 0f;
        this.railOffsetPositionStart = this.railOffsetPosition;
        this.rb.isKinematic = true;
        this.playerSfx.StartGrind();
        PlayerMovement.A_ToggleGrind?.Invoke(true);
    }

    public void StopRail()
    {
        if (this.rail == null) return;
        this.rb.isKinematic = false;
        this.rail.Cooldown(this.playerCollider);
        this.StopGrounded();
        float at = this.progress >= 1f ? 0.99f : this.progress <= 0f ? 0.01f : this.progress;
        Vector3 dir = (Vector3)this.rail.splineContainer.EvaluateTangent(at) * this.railDirectionMultiplier;
        this.rb.velocity = dir.normalized * this.railSpeed;
        this.rb.velocity += Vector3.up * 5f;
        this.rail = null;
        this.playerSfx.StopGrind();
        PlayerMovement.A_ToggleGrind?.Invoke(false);
    }

    Vector3 WishVector() => this.orientation.forward * this.y + this.orientation.right * this.x;
    public Vector3 GetWishDir() => WishVector().normalized;

    /// <summary>Signed angle between where the player is heading and a wall normal.</summary>
    public float RelativeToLook(Vector3 normal)
    {
        Vector3 wish = WishVector(), vel = this.rb.velocity; vel.y = 0f;
        if (wish.magnitude > 0.1f && vel.magnitude > 3f) wish += vel.normalized * 0.2f;
        return Vector3.SignedAngle(wish, normal, Vector3.up);
    }

    public Vector2 GetLocalVelocity() { Vector3 v = this.orientation.InverseTransformVector(this.rb.velocity); return new Vector2(v.x, v.z); }
    public Vector2 VelRelativeToLook() { Vector3 v = this.orientation.InverseTransformVector(this.rb.velocity); return new Vector2(v.x, v.z); }
    public float GetSpeed() => this.rb.velocity.magnitude;
    public Vector3 GetRbHeadPosition() => this.rb.position + (this.__field_crouchState == CrouchState.None ? this.headHeight : this.crouchHeadHeight);

    public bool IsHoldingAgainstHorizontalVel(Vector2 vel) => (vel.x < -this.threshold && this.x > 0f) || (vel.x > this.threshold && this.x < 0f);
    public bool IsHoldingAgainstVerticalVel(Vector2 vel) => (vel.y < -this.threshold && this.y > 0f) || (vel.y > this.threshold && this.y < 0f);
    public bool IsWall(Vector3 v) => Mathf.Abs(90f - Vector3.Angle(Vector3.up, v)) < 0.1f;

    public bool IsBreakingFall(Vector3 normal)
    {
        float angle = Vector3.Angle(Vector3.up, normal);
        return this.__field_crouchState != CrouchState.None && angle > this.minBreakFallAngle && angle < this.maxBreakFallAngle;
    }
    public bool CanTakeFallDamage(Vector3 normal) => !this.IsBreakingFall(normal) && !this.surfing;

    public void CheckLanding(Vector3 point, Vector3 normal)
    {
        float impact = Vector3.Dot(this.lastVelocity, normal);
        if (this.leftGroundAtTime + 0.55f > MyTime.time) return;
        if (impact < -3f)
        {
            PlayerMovement.A_Landed?.Invoke(Mathf.Abs(this.fallSpeed));
            PlayerMovement.CameraBob?.Invoke(new Vector3(0f, this.fallSpeed, 0f));
        }
        if (impact < -12f) PlayerMovement.A_LandedSmoke?.Invoke(point, this.fallSpeed);
    }

    public void VerifyPosition()
    {
        if (this.grounded)
        {
            if (this.groundedObject != null && !this.groundedObject.CompareTag("Ignore")) this.__field_lastGroundedPosition = this.rb.position;
            return;
        }
        if (this.rb.position.y >= MapInfo.mapBoundsLower.y - 10f) return;
        this.rb.MovePosition(this.__field_lastGroundedPosition);
        this.rb.velocity = Vector3.zero;
        this.CheckLanding(this.__field_lastGroundedPosition - Vector3.up * this.playerHeight, Vector3.up);
    }

    public void TeleportPlayerBackToBounds(Vector3 pos)
    {
        this.rb.MovePosition(pos + Vector3.up * 4f);
        this.rb.velocity = Vector3.zero;
        this.CheckLanding(pos - Vector3.up * this.playerHeight, Vector3.up);
        this.ResetAerialJumps();
    }

    bool InGroundMask(GameObject go) => (this.whatIsGround.value & (1 << go.layer)) != 0;

    public void OnCollisionEnter(Collision other)
    {
        Vector3 normal = other.contacts[0].normal;
        if (!InGroundMask(other.gameObject) || Vector3.Angle(Vector3.up, normal) >= this.maxSlopeAngle) return;
        var friction = other.gameObject.GetComponent<FrictionModifier>();
        this.surface = friction != null ? friction.frictionSurface : default;
        if (!this.grounded)
        {
            Ground(other, normal);
            if (this.__field_crouchState != CrouchState.None && this.onRamp && this.GetSpeedHorizontal() > this.slideThresholdSpeed && this.__field_crouchState != CrouchState.Sliding) this.StartSlide();
            this.justLanded = true;
            this.justLandedCounter = 0;
            this.landedAtTime = MyTime.time;
        }
        this.CheckLanding(other.contacts[0].point, other.contacts[0].normal);
        this.fallSpeed = 0f;
    }

    void Ground(Collision other, Vector3 normal)
    {
        this.onRamp = Vector3.Angle(Vector3.up, normal) > 1f;
        this.groundedObject = other.gameObject;
        this.StartGrounded();
        this.normalVector = normal;
    }

    public void OnCollisionStay(Collision other)
    {
        if (!InGroundMask(other.gameObject)) return;
        var contacts = other.contacts;
        for (int i = 0; i < contacts.Length; i++)
        {
            Vector3 n = contacts[i].normal; n.y = Mathf.Abs(n.y);
            if (IsWall(n)) this.lastTouchedWallTime = MyTime.time;
            if (this.IsFloor(n))
            {
                if (contacts[i].point.y > this.transform.position.y) continue;
                Ground(other, n);
                if (this.__field_crouchState != CrouchState.None && this.GetSpeedHorizontal() > this.slideThresholdSpeed && this.__field_crouchState != CrouchState.Sliding) this.StartSlide();
                continue;
            }
            bool surf = this.IsSurf(n);
            if (this.CanWallClimb(n, other) && (this.IsWall(n) || surf)) { this.WallClimbing(); continue; }
            if (!surf) continue;
            if (this.__field_crouchState != CrouchState.None && Mathf.Abs(this.fallSpeed) > 4f && this.__field_crouchState != CrouchState.Sliding) this.StartSlide();
            this.normalVector = n;
            this.surfing = true;
            this.cancellingSurf = false;
            this.surfCancel = 0;
        }
    }

    public void CheckStuck()
    {
        if (this.rb.velocity.magnitude > 0.5f || this.IsTouchingGround() || this.rb.isKinematic || !this.rb.useGravity) { this.stuckTimer = 0f; return; }
        this.stuckTimer += MyTime.fixedDeltaTime;
        if (this.stuckTimer <= this.stuckTimerMax) return;
        this.stuckTimer = 0f;
        this.rb.AddForce(Vector3.up * this.unstuckForce * this.rb.mass);
    }

    public bool IsTouchingGround()
    {
        var ray = new Ray(this.transform.position, Vector3.down);
        float reach = this.__field_playerRadius + this.playerHeight * 0.5f;
        return Physics.SphereCast(ray, this.__field_playerRadius, out _, reach + 0.1f, this.whatIsGroundOnly) || Physics.Raycast(ray, reach, this.whatIsGround);
    }

    public void CheckInput()
    {
        if (this.crouching) { if (this.__field_crouchState == CrouchState.None) this.StartCrouch(); }
        else if (this.__field_crouchState != CrouchState.None && this.CanStopCrouching())
        {
            if (this.__field_crouchState == CrouchState.Sliding) { this.readyToSlide = false; this.slideCooldownCounter = 0; }
            this.__field_crouchState = CrouchState.None;
            this.justUncrouched = true;
            this.justUncrouchedCounter = 0;
        }
        this.currentMaxSpeed = this.movementValues.GetMaxSpeed();
        if (this.__field_crouchState == CrouchState.Crouching) this.currentMaxSpeed *= 0.5f;
    }

    public void StartCrouch()
    {
        if (this.UseLimitedMovement() || this.__field_crouchState != CrouchState.None || !this.readyToCrouch) return;
        this.readyToCrouch = false;
        this.crouchCooldownCounter = 0;
        this.__field_crouchState = CrouchState.Crouching;
        PlayerMovement.A_Crouched?.Invoke(this);
        if (this.GetSpeed() <= this.slideThresholdSpeed && Vector3.Angle(Vector3.up, this.normalVector) <= this.slideAngle) return;
        if (this.grounded || this.surfing) this.StartSlide();
    }

    public bool CanStopCrouching()
    {
        var ray = new Ray(this.GetRbHeadPosition(), Vector3.up);
        float radius = this.playerCollider.bounds.size.x * 0.5f * 0.9f;
        foreach (var hit in Physics.SphereCastAll(ray, radius, this.headHeight.y - this.crouchHeadHeight.y, this.whatIsGround))
            if (!hit.transform.root.CompareTag("Water") && !hit.transform.CompareTag("MainCamera")) return false;
        return true;
    }

    public void StartSlide()
    {
        if (this.UseLimitedMovement() || !this.readyToSlide) return;
        float bonus = Mathf.Clamp(Mathf.Abs(this.fallSpeed) - 10f, 0f, 2147483647f) * 1000f;
        if (this.rb.velocity.y > 0f) bonus *= 0.5f;
        // landing on flat ground gives no push
        if (!(this.justLanded && Vector3.Angle(Vector3.up, this.normalVector) < 2f))
        {
            Vector3 vel = this.rb.velocity; vel.y = 0f;
            Vector3 dir = vel.normalized;
            if (Mathf.Abs(this.x) >= 0.05f || Mathf.Abs(this.y) >= 0.05f) dir += WishVector().normalized;
            this.rb.AddForce(dir.normalized * (bonus + this.movementValues.__field_slideForce));
        }
        this.__field_crouchState = CrouchState.Sliding;
        this.readyToSlide = false;
        PlayerMovement.A_SlideStart?.Invoke(this);
    }

    public void UpdateCrouchState()
    {
        if (this.__field_crouchState == CrouchState.None || this.GetSpeed() >= this.slideThresholdSpeed) return;
        if (this.__field_crouchState == CrouchState.Sliding) { this.readyToSlide = false; this.slideCooldownCounter = 0; }
        this.__field_crouchState = CrouchState.Crouching;
    }

    public void WaterMovement()
    {
        this.rb.AddForce(Vector3.up * this.rb.mass * -Physics.gravity.y * (this.inputState.holdingJump ? 2f : 1f));
        this.rb.AddForce(this.playerCam.transform.forward * this.y * this.movementValues.__field_swimSpeed);
        this.rb.AddForce(this.orientation.transform.right * this.x * this.movementValues.__field_swimSpeed);
    }

    /// <summary>Keeps the player from creeping down a slope while standing still on it.</summary>
    public void RampMovement(Vector2 mag)
    {
        if (!this.grounded || !this.onRamp || this.surfing || this.crouching || this.jumping || this.resetJumpCounter < this.jumpCounterResetTime
            || Mathf.Abs(this.x) >= 0.05f || Mathf.Abs(this.y) >= 0.05f || this.pushed || !this.HasFooting())
        {
            this.rb.useGravity = true;
            return;
        }
        this.rb.useGravity = false;
        Vector3 v = this.rb.velocity;
        if (v.y > 0f) this.rb.velocity = new Vector3(v.x, 0f, v.z);
        else if (v.y <= 0f && mag.magnitude < 1f) this.rb.velocity = Vector3.zero;
    }

    public void LadderMovementTick(float x, float y)
    {
        this.ladderWishDir = this.orientation.right * x + this.orientation.forward * y;
        this.ladderWallVec = Quaternion.AngleAxis(90f, this.ladder.right) * this.ladderWishDir;
        this.rb.velocity = this.ladderWallVec * this.ladderSpeed * (this.__field_crouchState == CrouchState.None ? 1f : 0.5f);
        if (this.grounded && Vector3.Angle(this.ladderWishDir, this.ladderNormal) < 50f) this.onLadder = false;
    }

    public void RocketJump(Vector3 pushForce) => this.PushPlayer(pushForce);
    public void PushPlayer(Vector3 pushForce)
    {
        this.rb.velocity += pushForce;
        this.pushed = true;
        this.resetPushCounter = 0f;
        this.rb.useGravity = true;
        this.pushMultiplier = 0f;
        PlayerMovement.Shake?.Invoke(1f);
    }
    public void BouncePlayer(Vector3 pushForce)
    {
        this.rb.velocity = Vector3.zero;
        this.rb.velocity += pushForce;
        this.rb.useGravity = true;
        PlayerMovement.Shake?.Invoke(1f);
    }

    public bool CanJump(bool ignoreAerialJumps = false)
    {
        if (this.UseLimitedMovement() && this.landingJumpCooldownPegeMode + this.landedAtTime > MyTime.time) return false;
        if (!this.readyToJump) return false;
        return (!ignoreAerialJumps && this.aerialJumps > 0) || this.grounded || this.IsGrinding() || this.climbCancel < this.climbCancelTicks || this.onLadder;
    }

    public void Jump()
    {
        if (!this.CanJump(false)) return;
        this.rb.useGravity = true;
        this.usedJumps += 1;
        this.readyToJump = false;
        this.resetJumpCounter = 0;
        if ((!this.grounded || this.surfing) && this.rail == null && this.climbCancel >= this.climbCancelTicks) this.aerialJumps -= 1;

        float force = this.rb.mass * PlayerStats.GetStat(EStat.JumpHeight) * (this.isUnderwater ? 1.4f : 1f);
        if (this.onLadder)
        {
            this.rb.AddForce(this.ladderNormal * force * 2f, ForceMode.Impulse);
            this.onLadder = false;
        }
        else if (this.onRamp && !this.IsGrinding())
        {
            if (force > 0f)
            {
                this.rb.AddForce(Vector3.up * force * 1.5f, ForceMode.Impulse);
                float along = Vector3.Dot(Vector3.Cross(Vector3.right, this.normalVector).normalized, this.rb.velocity.normalized);
                if (along > 0f) this.rb.AddForce(Vector3.up * force * 0.25f, ForceMode.Impulse);
                else if (along < 0f) this.rb.AddForce(this.normalVector * force * 0.5f, ForceMode.Impulse);
            }
        }
        else
        {
            if (this.rail != null) this.StopRail();
            Vector3 v = this.rb.velocity;
            if (v.y < 0f) this.rb.velocity = new Vector3(v.x, 0f, v.z);
            this.rb.AddForce(Vector3.up * force * 1.5f, ForceMode.Impulse);
            this.rb.AddForce(this.normalVector * force * 0.5f, ForceMode.Impulse);
        }
        if (this.climbCancel < this.climbCancelTicks)
        {
            this.StopWallClimbing();
            this.rb.AddForce(this.__field_wallNormal * force * 1.5f, ForceMode.Impulse);
        }

        // two characters steer in the air: jumping against the current velocity turns it around
        if (this.currentCharacter == ECharacter.Monke || this.currentCharacter == ECharacter.Ninja)
        {
            Vector2 rel = this.VelRelativeToLook();
            if (this.IsHoldingAgainstHorizontalVel(rel) || this.IsHoldingAgainstVerticalVel(rel)) this.rb.velocity = this.GetWishDir() * this.rb.velocity.magnitude;
            else if (this.currentCharacter == ECharacter.Monke)
            {
                float over = Mathf.Max(0f, this.GetSpeedHorizontal() - this.movementValues.GetMaxSpeed());
                Vector3 wish = this.GetWishDir(); wish.y = 0f;
                this.rb.velocity += wish.normalized * Mathf.Max(5f, 10f - over);
            }
        }
        this.jumpedTime = MyTime.time;
        PlayerMovement.A_Jumped?.Invoke(this);
    }

    public void CounterMovement(float x, float y, Vector2 mag)
    {
        bool idleX = Mathf.Abs(x) < 0.05f, idleY = Mathf.Abs(y) < 0.05f;
        if (idleX && idleY && this.GetSpeed() < 1f && this.grounded && !this.jumping && !this.pushed && this.resetJumpCounter > 2 && this.HasFooting())
        {
            if (!this.rb.isKinematic) this.rb.velocity = Vector3.zero;
            this.groundCancel = 0;
            if (!this.rb.isKinematic) this.SetKinematic(true);
            return;
        }
        if (this.rb.isKinematic) this.rb.useGravity = true;
        if (!this.grounded || !this.readyToJump || this.pushed) return;
        this.counterMovement = this.movementValues.GetCounterMovementMultiplier(this.surface) * this.defaultCounterMovement;
        float step = this.currentMoveSpeed * 0.02f;
        if (this.__field_crouchState == CrouchState.Sliding) { this.rb.AddForce(-this.rb.velocity.normalized * step * this.slideCounterMovement); return; }
        if (this.justLandedCounter <= 2) return;

        float speed = this.GetSpeedHorizontal();
        if (speed > this.currentMaxSpeed)
        {
            this.slowDownSpeed = this.pushMultiplier >= 1f ? 0.1f : 0.01f;
            float slow = Mathf.Clamp((speed - this.currentMaxSpeed) / Time.fixedDeltaTime * this.rb.mass, 0f, this.slowDownSpeed * this.currentMoveSpeed);
            slow *= PlayerMovementValues.GetSlowdownMultiplier(this.surface, this.currentCharacter);
            Vector3 n = this.rb.velocity.normalized;
            this.rb.AddForce(new Vector3(-n.x * slow, 0f, -n.z * slow));
        }
        Vector3 right = this.orientation.right, forward = this.orientation.forward;
        if (Mathf.Abs(mag.x) > this.threshold && idleX && this.readyToCounterX > 1) this.rb.AddForce(right * step * -mag.x * this.counterMovement);
        if (Mathf.Abs(mag.y) > this.threshold && idleY && this.readyToCounterY > 1) this.rb.AddForce(forward * step * -mag.y * this.counterMovement);
        if (this.IsHoldingAgainstHorizontalVel(mag)) this.rb.AddForce(right * step * -mag.x * this.counterMovement * 2f);
        if (this.IsHoldingAgainstVerticalVel(mag)) this.rb.AddForce(forward * step * -mag.y * this.counterMovement * 2f);
        this.readyToCounterX = idleX ? this.readyToCounterX + 1 : 0;
        this.readyToCounterY = idleY ? this.readyToCounterY + 1 : 0;
    }

    /// <summary>Input that would push past the speed limit in the direction already travelled is dropped.</summary>
    static float Limit(float input, float vel, float max) => (input > 0f && vel > max) || (input < 0f && vel < -max) ? 0f : input;

    public void MovementTick()
    {
        if (MyTime.paused) return;
        if (this.frozen) { this.x = 0f; this.y = 0f; this.jumping = false; return; }
        this.orientation.localRotation = Quaternion.Euler(0f, this.inputState.rotationHorizontal, 0f);
        if (this.isNoclipping) { this.NoclipMovement(); return; }
        this.UpdateCooldowns();
        this.CheckInput();
        this.fallSpeed = this.rb.velocity.y;
        this.lastVelocity = this.rb.velocity;
        this.currentMoveSpeed = this.movementValues.GetMoveSpeed(this.surface, this.grounded) * this.pushMultiplier;
        Vector2 mag = this.GetLocalVelocity();
        if (this.isDashing) return;
        if (this.IsGrinding()) { this.RailMovement(); return; }

        if (this.isUnderwater) this.rb.AddForce(Vector3.up * this.rb.mass * -Physics.gravity.y * (this.inputState.holdingJump ? 1.9125f : 0.85f));
        if (this.rb.drag > 0f) this.rb.drag = 0f;
        if (!this.grounded && !this.rb.isKinematic && !this.isUnderwater) this.rb.AddForce(Vector3.down * this.movementValues.__field_extraGravity);
        this.CounterMovement(this.x, this.y, mag);
        this.UpdateCrouchState();
        this.RampMovement(mag);
        if (this.jumping) this.Jump();

        if (!this.onLadder && this.onLadderLastFrame) this.onLadder = true;
        if (this.onLadder)
        {
            if (this.IsTouchingGround() && this.feet.position.y > this.ladder.position.y && Mathf.Abs(this.rb.velocity.y) < 0.1f) this.onLadderLastFrame = true;
            else
            {
                this.LadderMovementTick(this.x, this.y);
                this.onLadderLastFrame = false;
                return;
            }
        }
        if (this.__field_crouchState == CrouchState.Sliding && this.grounded && this.readyToJump && this.rb.velocity.y < 0f)
            this.rb.AddForce(Vector3.down * 50f * this.rb.mass);

        float ix = Limit(this.x, mag.x, this.currentMaxSpeed), iy = Limit(this.y, mag.y, this.currentMaxSpeed);
        float mulForward, mulSide;
        bool against = this.IsHoldingAgainstVerticalVel(mag);
        if (!this.grounded) { mulSide = 0.45f; mulForward = against ? Mathf.Max(0.5f, Mathf.Abs(mag.y * 0.025f)) : 0.45f; }
        else if (this.__field_crouchState == CrouchState.Sliding) { mulSide = 0.15f; mulForward = against ? 0.25f : 0f; }
        else mulForward = mulSide = 1f;

        float step = this.currentMoveSpeed * 0.02f;
        Vector3 forward = this.orientation.forward, right = this.orientation.right;
        this.rb.AddForce(forward * iy * step * mulForward);
        this.rb.AddForce(right * ix * step * mulSide);
        if (!this.grounded)
        {
            float decel = this.GetAirDeceleration();
            if (decel > 0f)
            {
                if (ix != 0f) this.rb.AddForce(-forward * mag.y * step * decel);
                if (iy != 0f) this.rb.AddForce(-right * mag.x * step * decel);
            }
        }

        var state = this.GetMovementState();
        if (state != this.lastMovementState) { this.lastMovementState = state; PlayerMovement.A_MovementState?.Invoke(this); }
        this.avgVelocity = (this.GetSpeed() + this.avgVelocity) * 0.5f;
        this.VerifyPosition();
        this.CheckStuck();
        this.CountWallhug();
        this.lastFallSpeed = this.fallSpeed;
    }

    /// <summary>Statistic: a long fall stopped by brushing a wall, without fall damage.</summary>
    void CountWallhug()
    {
        if (this.lastFallSpeed >= -25f || this.fallSpeed <= -5f) return;
        if (this.__field_crouchState != CrouchState.None && this.onRamp) return;
        if (MyTime.time - this.lastTouchedWallTime >= 0.1f) return;
        if (MyTime.time - MyPlayer.Instance.inventory.playerHealth.fallDamageTakenAtTime > 0.15f) MyStats.AddValue(EMyStat.wallhugs, 1f);
    }

    void SetTickCounters(float rate)
    {
        this.jumpCounterResetTime = Mathf.RoundToInt(rate * 10f);
        this.surfaceDelay = Mathf.RoundToInt(rate * 5f);
        this.pushResetSpeed = rate;
        this.crouchCooldownCounterMax = Mathf.RoundToInt(rate * 20f);
        this.slideCooldownCounterMax = Mathf.RoundToInt(rate * 25f);
        this.justLandedCounterMax = Mathf.RoundToInt(rate * 15f);
    }
}
