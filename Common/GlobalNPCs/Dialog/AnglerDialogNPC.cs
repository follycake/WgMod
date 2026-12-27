using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class AnglerDialogNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.Angler;
    }

    public static string GetText(string suffix, params object[] args)
    {
        return Language.GetTextValue("Mods.WgMod.Dialogue.Angler." + suffix, args);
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
        {
        chat.Add(GetText("PlayerOverweight1"));
        chat.Add(GetText("PlayerOverweight2"));
        chat.Add(GetText("PlayerOverweight3"));
        chat.Add(GetText("PlayerOverweight4", Main.LocalPlayer.name));
        chat.Add(GetText("PlayerOverweight5"));
        chat.Add(GetText("PlayerOverweight6"));
        chat.Add(GetText("PlayerOverweight7"));
        }
        if (stage >= WeightStage.Fat)
        chat.Add(GetText("PlayerFat"));
        
        finalChat = chat;
        
        if (finalChat == "Psst! I might have a job for you. Don't think you can say no, either!" && stage >= 1)
        finalChat = "Psst, fatso! I might have a job for you. Don't think you can say no, either!";
        if (finalChat == "I want a fish and you're going to find me one! Ask me about it!" && stage >= 1)
        finalChat = "I want a fish and you're going to find me one, tubby! Ask me about it!";
    }
}
