using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class PainterDialogNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.Painter;
    }

    public static string GetText(string suffix, params object[] args)
    {
        return Language.GetTextValue("Mods.WgMod.Dialogue.Painter." + suffix, args);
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
        
        if (stage >= WeightStage.Fat)
        {
        chat.Add(GetText("PlayerFat1"));
        chat.Add(GetText("PlayerFat2"));
        chat.Add(GetText("PlayerFat3"));
        }
        
        if (stage >= WeightStage.MorbidlyObese)
        {
        chat.Add(GetText("PlayerMorbidlyObese1"));
        chat.Add(GetText("PlayerMorbidlyObese2"));
        }
        
        if (stage >= WeightStage.Encumbered)
        {
        chat.Add(GetText("PlayerEncumbered1"));
        chat.Add(GetText("PlayerEncumbered2"));
        }
        finalChat = chat;
        
        if (finalChat == "I hope it doesn't rain again until this paint dries. That would be a disaster!" && stage > 4)
        finalChat = "I hope it doesn't rain again until this paint dries. Fat would be a disaster... that. I meant 'that'.";
    }
}
