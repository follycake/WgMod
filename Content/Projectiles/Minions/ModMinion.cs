using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace WgMod.Content.Projectiles.Minions;

public abstract class ModMinion<Buff> : TargetProjectile
    where Buff : ModBuff
{
    protected override int _range => 2000;

    protected virtual bool FilterTarget(Entity target, int targetId)
    {
        return true;
    }

    /// <summary>
    /// Assigns basic defaults for a summon weapon.<br/><br/>
    /// 
    /// Sets the following:<br/>
    /// <code>
    /// Projectile.friendly = true;
    /// Projectile.minion = true;
    /// Projectile.DamageType = DamageClass.Summon;
    /// Projectile.minionSlots = 1;
    /// Projectile.penetrate = -1;
    /// </code>
    /// </summary>
    protected void SetSummonDefaults()
    {
        Projectile.friendly = true;
        Projectile.minion = true;
        Projectile.DamageType = DamageClass.Summon;
        Projectile.minionSlots = 1;
        Projectile.penetrate = -1;
    }

    /// <summary>
    /// Assigns basic static defaults for a summon weapon.<br/><br/>
    /// 
    /// Sets the following:<br/>
    /// <code>
    /// ProjectileID.Sets.MinionTargettingFeature[Type] = true;
    /// ProjectileID.Sets.MinionSacrificable[Type] = true;
    /// ProjectileID.Sets.CultistIsResistantTo[Type] = true;
    /// Main.projPet[Type] = true;
    /// </code>
    /// </summary>
    protected void SetSummonStaticDefaults()
    {
        ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        ProjectileID.Sets.MinionSacrificable[Type] = true;
        ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        Main.projPet[Type] = true;
    }

    protected override bool FindTarget(out Entity target, out float targetDistance, out Vector2 targetCenter)
    {
        int targetID = -1;
        Projectile.Minion_FindTargetInRange(_range, ref targetID, _checkLineOfSight, FilterTarget);

        if (targetID == -1)
        {
            target = Projectile;
            targetDistance = 0;
            targetCenter = Projectile.Center;
            return false;
        }

        target = Main.npc[targetID];
        targetCenter = target.Center;
        targetDistance = Projectile.Center.Distance(targetCenter);
        return true;
    }

    protected bool CheckActive()
    {
        Player owner = Main.player[Projectile.owner];

        if (owner.dead || !owner.active)
        {
            owner.ClearBuff(ModContent.BuffType<Buff>());
            return false;
        }

        if (owner.HasBuff(ModContent.BuffType<Buff>()))
            Projectile.timeLeft = 2;

        return true;
    }
}
