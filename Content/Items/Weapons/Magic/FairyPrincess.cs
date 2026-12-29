using Humanizer;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;
using WgMod.Common.Systems;
using WgMod.Content.Projectiles.Magic;

namespace WgMod.Content.Items.Weapons.Magic;

public class FairyPrincess : ModItem
{
    WgStat _damage = new(1f, 1.25f);

    const float Range = 2000f;

    const int CooldownMax = 6;
    const int DialogueCooldownMax = 60 * 12;

    int _cooldown = CooldownMax;
    int _dialogueCooldown = DialogueCooldownMax;

    public override void SetDefaults()
    {
        Item.width = 14;
        Item.height = 16;
        Item.rare = ItemRarityID.Blue;

        Item.useTime = 10;
        Item.useAnimation = 10;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.autoReuse = true;

        Item.DamageType = DamageClass.MagicSummonHybrid;
        Item.damage = 24;
        Item.knockBack = 6f;
        Item.noMelee = true;
        Item.mana = 8;

        Item.shoot = ModContent.ProjectileType<FairyShot>();
        Item.shootSpeed = 16f;
    }

    public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
    {
        FindClosestNPC(player, Range, out NPC closestNPC);

        if (closestNPC == null || _cooldown != CooldownMax)
            mult = 0.5f;
    }

    public override void UpdateInventory(Player player)
    {
        if (!player.TryGetModPlayer(out WgPlayer wg))
            return;
        float immobility = wg.Weight.ClampedImmobility;

        _damage.Lerp(immobility);
    }

    public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
    {
        damage *= _damage;
    }

    public WeightedRandom<string> WittyDialogue = new();

    public override void Update(ref float gravity, ref float maxFallSpeed)
    {
        if (_dialogueCooldown < DialogueCooldownMax)
            _dialogueCooldown++;

        if (_dialogueCooldown == DialogueCooldownMax)
        {
            WittyDialogue.Clear();
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Dropped1"), 1);
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Dropped2"), 1);
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Dropped3"), 1);
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Dropped4"), 1);

            SoundEngine.PlaySound(SoundID.NPCHit5, Item.Center);

            PopupText.NewText(new AdvancedPopupRequest() { Text = WittyDialogue, Color = Color.Pink, DurationInFrames = 180, Velocity = Item.velocity }, Item.Center - new Vector2(0, 12));

            _dialogueCooldown = Main.rand.Next(0, 241);
        }
    }

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        FindClosestNPC(player, Range, out NPC closestNPC);

        if (closestNPC == null || _cooldown < CooldownMax)
        {
            type = 0;
            _cooldown++;
            return;
        }

        _cooldown = 0;
        _dialogueCooldown = 0;

        SoundEngine.PlaySound(SoundID.Item43, player.Center);

        float length = velocity.Length();
        float travelTime = player.Center.Distance(closestNPC.Center) / Item.shootSpeed;
        float targetAngle = position.AngleTo(closestNPC.Center + (closestNPC.velocity * travelTime));

        velocity = velocity.ToRotation().AngleTowards(targetAngle, MathHelper.ToRadians(360)).ToRotationVector2() * length;

        if (Main.rand.NextBool(5))
        {
            WittyDialogue.Clear();
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Firing1"), 1);
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Firing2"), 1);
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Firing3"), 1);
            WittyDialogue.Add(Language.GetTextValue("Mods.WgMod.Items.FairyPrincess.Firing4"), 1);

            SoundEngine.PlaySound(SoundID.NPCHit5, player.Center);

            PopupText.NewText(new AdvancedPopupRequest() { Text = WittyDialogue, Color = Color.Pink, DurationInFrames = 60, Velocity = velocity }, player.Center);
        }
    }

    public static NPC FindClosestNPC(Player owner, float maxDetectDistance, out NPC closestNPC)
    {
        closestNPC = null;

        if (owner.HasMinionAttackTargetNPC)
        {
            closestNPC = Main.npc[owner.MinionAttackTargetNPC];
            return closestNPC;
        }

        float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

        foreach (NPC target in Main.ActiveNPCs)
        {
            if (IsValidTarget(owner, target))
            {
                float sqrDistanceToTarget = Vector2.DistanceSquared(target.Center, owner.Center);

                if (sqrDistanceToTarget < sqrMaxDetectDistance)
                {
                    sqrMaxDetectDistance = sqrDistanceToTarget;
                    closestNPC = target;
                }
            }
        }

        return closestNPC;
    }

    public static bool IsValidTarget(Player owner, NPC target)
    {
        return target.CanBeChasedBy() && Collision.CanHit(owner.Center, 1, 1, target.position, target.width, target.height);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddRecipeGroup(RecipeGroups.Fairies)
            .AddIngredient(ItemID.BottledHoney, 12)
            .AddTile(TileID.FallenLog)
            .Register();
    }
}
