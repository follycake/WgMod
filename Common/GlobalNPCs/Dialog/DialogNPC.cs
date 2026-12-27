using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
public abstract class DialogNPC : GlobalNPC
{
    public abstract int Type { get; }
    public abstract string TypeName { get; }

    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == Type;
    }

    public string GetText(string suffix, params object[] args)
    {
        return Language.GetTextValue($"Mods.WgMod.Dialogue.{TypeName}.{suffix}", args);
    }

    public static string GetName(int npc)
    {
        return Main.npc[npc].GivenName;
    }
}
