using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace WgMod.Content.Projectiles.Enemy.Gorgeist;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Artist, Contributor.igobee_)]
public class Platter : ModProjectile
{
    public const int FrameCount = 12;

    public NPC Parent => Main.npc[(int)Projectile.ai[0]];
    public ref float Angle => ref Projectile.ai[1];

    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = FrameCount;
    }

    public override void SetDefaults()
    {
        Projectile.friendly = false;
        Projectile.hostile = true;
        Projectile.tileCollide = false;

        Projectile.height = 72;
        Projectile.width = 72;
    }

    public override void OnSpawn(IEntitySource source)
    {
        Angle = 0f;
    }

    public override void AI()
    {
        Projectile.Center = Parent.Center + new Vector2(MathF.Cos(Angle), MathF.Sin(Angle)) * 80f + new Vector2(0f, -32f);
        Projectile.rotation = Angle;
        Angle += 0.06f;

        Projectile.frameCounter++;
        if (Projectile.frameCounter > 5)
        {
            Projectile.frameCounter = 0;
            Projectile.frame++;
            Projectile.frame %= FrameCount;
        }
    }
}
