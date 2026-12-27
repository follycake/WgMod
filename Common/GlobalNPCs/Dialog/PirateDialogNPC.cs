using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class PirateDialogNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.Pirate;
    }

    public static string GetText(string suffix, params object[] args)
    {
        return Language.GetTextValue("Mods.WgMod.Dialogue.Pirate." + suffix, args);
    }

    public static string GetName(int npc)
    {
        return Main.npc[npc].GivenName;
    }

    public override void GetChat(NPC npc, ref string finalChat)
    {
        Player player = Main.LocalPlayer;
        if (!player.TryGetModPlayer(out WgPlayer wg))
            return;

        int stage = wg.Weight.GetStage();
        WeightedRandom<string> chat = new();
        chat.Add(finalChat);

        if (stage == WeightStage.Obese)
        chat.Add(GetText("PlayerObese"));
        
        if (stage == WeightStage.MorbidlyObese)
        chat.Add(GetText("PlayerObese"));
        
        if (stage >= WeightStage.Encumbered)
        chat.Add(GetText("PlayerEncumbered"));
        
        finalChat = chat;
        
        if (finalChat == "{Main.LocalPlayer.name}, Ye be one o' the finest lookin' lassies this here captain's seen in many a fortnight!" && stage > 1)
        finalChat = "Ye be, er, quite the lass... Quite the lass indeed.";
    }
}
