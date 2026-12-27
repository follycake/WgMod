using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class DyeTraderDialogNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.DyeTrader;
    }

    public static string GetText(string suffix, params object[] args)
    {
        return Language.GetTextValue("Mods.WgMod.Dialogue.DyeTrader." + suffix, args);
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

        if (stage >= WeightStage.Overweight)
        chat.Add(GetText("PlayerOverweight1"));
        
        if (stage == WeightStage.Overweight)
        chat.Add(GetText("PlayerOverweight2"));
        
        if (stage == WeightStage.Fat)
        chat.Add(GetText("PlayerOverweight2"));
        
        if (stage >= WeightStage.Obese)
        chat.Add(GetText("PlayerObese"));
        
        if (stage >= WeightStage.BarelyMobile)
        {
        chat.Add(GetText("PlayerBarelyMobile1"));
        chat.Add(GetText("PlayerBarelyMobile2"));
        }
        
        finalChat = chat;
    }
}
