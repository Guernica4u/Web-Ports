using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Xp_and_Levels;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace Assets.Scripts.Actors.Player
{
    public partial class MyPlayer
    {
    }
}
namespace Assets.Scripts.Managers
{
    public partial class MapController
    {
    }
}
namespace Assets.Scripts.Inventory__Items__Pickups
{
    public partial class PlayerHealth
    {
    }
}
namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class PlayerStatsNew
    {
        private static void Apply(StatModifier m, EStat stat, ref float flat, ref float add, ref float mult)
        {
            if (m.stat != stat) return;
            float v = m.GetModificationTotal(1);
            if (m.modifyType == EStatModifyType.Flat) flat += v;
            else if (m.modifyType == EStatModifyType.Addition) add += v;
            else if (m.modifyType == EStatModifyType.Multiplication) mult *= v;
        }
    }
}
namespace Inventory__Items__Pickups.Xp_and_Levels
{
    public partial class PlayerXp
    {
    }
}
public partial class PlayerInventory
{
}
public partial class PlayerInput
{
    private static void SetMovement(PlayerMovement pm, InputState s)
    {
        pm.inputState = s;
        pm.x = s.moveHorizontal;
        pm.y = s.moveVertical;
        pm.jumping = s.jumping;
        pm.crouching = s.crouching;
    }
}
public partial class PlayerCamera
{
}
public partial class PlayerRenderer
{
}
