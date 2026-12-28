using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace WgMod.Content.Projectiles;

public abstract class TargetProjectile : ModProjectile
{
    protected virtual int _range => 200;
    protected virtual bool _checkLineOfSight => true;

    protected virtual bool FindTarget(out Entity target, out float targetDistance, out Vector2 targetCenter)
    {
        target = Projectile.FindTargetWithinRange(_range, _checkLineOfSight);

        if (target == null)
        {
            target = Projectile;
            targetDistance = _range;
            targetCenter = Projectile.Center;
            return false;
        }

        targetCenter = target.Center;
        targetDistance = Projectile.Center.Distance(targetCenter);
        return true;
    }
}
