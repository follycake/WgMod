using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using WgMod.Content.Buffs.Debuffs;

namespace WgMod.Content.Projectiles.Enemy.Gorgeist;

[Credit(ProjectRole.Programmer, Contributor.maimaichubs)]
[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Artist, Contributor.igobee_)]
public class TossedPlate : ModProjectile
{
    public const int FrameCount = 2;
    public const int Death = 3 * 60;

    public int _deathTimer;
    public int _soundCooldown;

    public readonly Vector2[] TrailPositions = new Vector2[32];
    public static Asset<Texture2D> TrailTexture;

    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = FrameCount;
        TrailTexture = Mod.Assets.Request<Texture2D>("Content/Projectiles/Enemy/Gorgeist/TossedPlate_Trail");
    }

    public override void SetDefaults()
    {
        Projectile.friendly = false;
        Projectile.hostile = true;
        Projectile.tileCollide = false;

        Projectile.ai[0] = 1;

        Projectile.height = 24;
        Projectile.width = 24;
    }

    public override void AI()
    {
        Projectile.velocity.X -= 0.3f * Projectile.ai[1];

        Projectile.velocity.Y += (Projectile.ai[0] - Projectile.Center.Y) * 0.01f;
        Projectile.velocity.Y *= 0.7f;

        if (_deathTimer < Death)
            _deathTimer++;
        else
            Projectile.Kill();

        if (_soundCooldown < 10)
            _soundCooldown++;
        else
        {
            SoundEngine.PlaySound(SoundID.Item7, Projectile.Center);
            _soundCooldown = 0;
        }

        Projectile.frameCounter++;
        if (Projectile.frameCounter > 5)
        {
            Projectile.frameCounter = 0;
            Projectile.frame++;
            Projectile.frame %= FrameCount;
        }

        for (int i = 0; i < TrailPositions.Length - 1; i++)
            TrailPositions[i] = TrailPositions[i + 1];
        TrailPositions[^1] = Projectile.position;
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo info)
    {
        int chance = 3;

        if (Main.expertMode)
            chance = 2;

        if (Main.rand.NextBool(chance))
            target.AddBuff(ModContent.BuffType<SterlingSplinters>(), 3 * 60);
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.Shatter, Projectile.position);
        for (int i = 0; i < 15; i++)
            Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Glass);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Rectangle trailA = TrailTexture.Frame(1, 4, 0, Projectile.frame);
        Rectangle trailB = TrailTexture.Frame(1, 4, 0, Projectile.frame + 2);
        Color color = new(1f, 1f, 1f, 0.3f);
        Main.EntitySpriteDraw(TrailTexture.Value, TrailPositions[TrailPositions.Length / 2] - Main.screenPosition, trailA, color, 0f, Vector2.Zero, 1f, SpriteEffects.None);
        Main.EntitySpriteDraw(TrailTexture.Value, TrailPositions[TrailPositions.Length / 4] - Main.screenPosition, trailB, color, 0f, Vector2.Zero, 1f, SpriteEffects.None);
        return true;
    }
}
