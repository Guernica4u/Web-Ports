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

    Vector3 WishVector() => this.orientation.forward * this.y + this.orientation.right * this.x;

    bool InGroundMask(GameObject go) => (this.whatIsGround.value & (1 << go.layer)) != 0;

    void Ground(Collision other, Vector3 normal)
    {
        this.onRamp = Vector3.Angle(Vector3.up, normal) > 1f;
        this.groundedObject = other.gameObject;
        this.StartGrounded();
        this.normalVector = normal;
    }

    /// <summary>Input that would push past the speed limit in the direction already travelled is dropped.</summary>
    static float Limit(float input, float vel, float max) => (input > 0f && vel > max) || (input < 0f && vel < -max) ? 0f : input;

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
