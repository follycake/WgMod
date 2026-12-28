using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using WgMod.Common.Players;
using WgMod.Content.Dusts;

namespace WgMod.Content.Projectiles.Magic;

public class FairyShot : ModProjectile
{
    WgStat _scale = new(1f, 2f);

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        ProjectileID.Sets.CultistIsResistantTo[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.MagicSummonHybrid;
        Projectile.penetrate = 3;
        Projectile.timeLeft = 600;
    }

    public override void OnSpawn(IEntitySource source)
    {
        if (source is EntitySource_Parent parent && parent.Entity is Player player)
        {
            if (!player.TryGetModPlayer(out WgPlayer wg))
                return;
            float immobility = wg.Weight.ClampedImmobility;

            _scale.Lerp(immobility);
        }

        Vector2 oldCenter = Projectile.Center;

        Projectile.Size *= _scale;

        Projectile.position = oldCenter;

        Projectile.position.X -= Projectile.Size.X / 2;
        Projectile.position.Y -= Projectile.Size.Y / 2;
    }

    public override void AI()
    {
        if (Main.rand.NextBool(3))
            Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, ModContent.DustType<CutieHeart>(), Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.Item25, Projectile.position);

        for (int k = 0; k < 5; k++)
            Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, ModContent.DustType<CutieHeart>(), Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
    }
}
