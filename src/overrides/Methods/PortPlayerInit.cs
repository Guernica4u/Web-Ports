using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Player.Movement;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Hand-ported initialization fixes for the browser port.
//
// PlayerMovement: the recovered Awake() only wires the water/lava delegates. rb, the
// collider and movementValues are assigned in Initialize(), and Initialize() starts with
//     if (PlayerMovement.Instance != null) return;
// In WebGL statics live for the whole process (there is no domain reload), so a
// PlayerMovement from the outgoing scene that Unity has not finished destroying yet is
// still "alive" when the incoming player awakes. Initialize() then returns without ever
// assigning rb, while MyPlayer.StartPlayer() has already stored the inventory:
// MyPlayer.FixedUpdate -> UpdateSpawnDirectionBias -> GetVelocity() dereferences the null
// rb every frame. Acquire the component-local state in Awake instead of trusting the
// singleton, and make GetVelocity() self-healing as a last line of defence.
//
// MyGlyphDisplay: Rewired is an empty shell in this port (MyInputManager.GetPlayer()
// returns null, see WebPort/WebInput.cs). The recovered SetAction() dereferences the
// Rewired player/controller map without a check, so DetectInteractables
// .RefreshGlyphContainer() -> glyphContainer.SetAction("Interact") throws every time it
// runs. With no glyph data there is simply nothing to display: disable the glyph and text.
public partial class PlayerMovement
{
    public void Awake()
    {
        this.Pi_EnsureInitialized();
        Water.A_PlayerEnterWater += this.OnWaterEnter;
        Water.A_PlayerExitWater += this.OnWaterExit;
        Lava.A_PlayerEnterWater += this.OnLavaEnter;
        Lava.A_PlayerExitWater += this.OnLavaExit;
    }

    // The same work Initialize() does, done for this component only. It never touches
    // the static singleton, so a stale instance cannot make it bail out.
    private void Pi_EnsureInitialized()
    {
        if (this.rb == null) this.rb = this.Pi_FindBody();
        if (this.playerCollider == null) this.playerCollider = this.GetComponent<CapsuleCollider>();
        if (this.movementValues == null)
        {
            this.movementValues = new PlayerMovementValues();
            this.UpdateTickRate(Mathf.RoundToInt(1f / Time.fixedDeltaTime));
        }
        if (this.playerCollider != null)
        {
            this.playerHeight = this.playerCollider.height;
            this.__field_playerRadius = this.playerCollider.radius;
        }
        this.playerScale = this.transform.localScale;
        this.crouchScale = this.playerScale;
        if (this.rb == null) return;
        this.rb.sleepThreshold = 0f;
        if (this.head != null)
        {
            this.headHeight = this.head.position - this.rb.position;
            this.crouchHeadHeight = this.headHeight;
        }
        if (this.feet != null)
        {
            this.feetHeight = this.rb.position - this.feet.position;
            this.standingFeetOffset = this.feetHeight;
            this.crouchingFeetOffset = this.feetHeight;
        }
    }

    private Rigidbody Pi_FindBody()
    {
        if (this.rb != null) return this.rb;
        Rigidbody body = this.GetComponent<Rigidbody>();
        if (body == null) body = this.GetComponentInParent<Rigidbody>();
        if (body == null && MyPlayer.Instance != null) body = MyPlayer.Instance.GetComponent<Rigidbody>();
        return body;
    }

    public Vector3 GetVelocity()
    {
        this.rb = this.Pi_FindBody();
        if (this.rb == null) return Vector3.zero;
        return this.rb.velocity;
    }
}

public partial class MyGlyphDisplay
{
    // Faithful control flow of the recovered body, but with the Rewired lookups guarded:
    // when the input runtime is absent there is no ActionElementMap, so the display is
    // just hidden (Set(null)) instead of throwing.
    public void SetAction(string action)
    {
        ActionElementMap elementMap = null;
        Player player = MyInputManager.GetPlayer();
        Controller controller = MyInputManager.GetLastActiveController();
        if (player != null && controller != null && player.controllers != null && player.controllers.maps != null)
        {
            ControllerMap controllerMap = player.controllers.maps.GetMap(controller, "Default", "Default");
            if (controllerMap != null)
            {
                ActionElementMap[] maps = controllerMap.GetElementMapsWithAction(action);
                if (maps != null && maps.Length > 0) elementMap = maps[0]; // Enumerable.FirstOrDefault
            }
        }
        this.Set(elementMap);
    }

    public void Set(ActionElementMap elementMap)
    {
        if (this.rectTransform == null) this.rectTransform = this.GetComponent<RectTransform>();
        this.elementMap = elementMap;
        if (elementMap == null)
        {
            if (this.i_glyph != null) this.i_glyph.enabled = false;
            if (this.t_text != null) this.t_text.enabled = false;
            return;
        }
        if (this.i_glyph == null || this.t_text == null) return;
        this.RefreshGlyphSize();
    }
}
