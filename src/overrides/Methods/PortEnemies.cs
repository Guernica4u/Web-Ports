using System.Collections.Generic;
using Assets.Scripts.Game.Combat.EnemyDebuffs;

// Hand-ported from the recovered bodies; lost control flow was read from the machine code.
namespace Assets.Scripts.Actors.Enemies
{
    public partial class Enemy
    {
        // Native 0x4AC480..0x4AC623 copies the live debuff list out of this.debuffs
        // (Enumerable.ToList), calls RemoveDebuff(d.GetDebuffType(), true) for each entry,
        // disposes the list enumerator, then clears this.debuffs and this.debuffsToAdd.
        // The decompiled body turned the foreach into a try/catch whose catch only rethrew
        // and left an unreachable assignment plus the Dispose outside the handler; this is
        // the clean equivalent.
        public void ClearAllDebuffs()
        {
            List<EnemyDebuff> snapshot = new List<EnemyDebuff>(this.debuffs.Values);
            foreach (EnemyDebuff d in snapshot)
            {
                this.RemoveDebuff(d.GetDebuffType(), true);
            }
            this.debuffs.Clear();
            this.debuffsToAdd.Clear();
        }
    }
}
