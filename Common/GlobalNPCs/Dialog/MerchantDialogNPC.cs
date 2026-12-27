using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class MerchantDialogNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.Merchant;
    }

    public static string GetText(string suffix, params object[] args)
    {
        return Language.GetTextValue("Mods.WgMod.Dialogue.Merchant." + suffix, args);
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

        if (stage == WeightStage.Chubby)
        {
            chat.Add(GetText("PlayerChubby1"));
            chat.Add(GetText("PlayerChubby2"));
        }
        if (stage == WeightStage.Overweight)
        {
            chat.Add(GetText("PlayerChubby1"));
            chat.Add(GetText("PlayerChubby2"));
        }
        if (stage == WeightStage.Fat)
        {
            chat.Add(GetText("PlayerChubby1"));
            chat.Add(GetText("PlayerFat1"));
            chat.Add(GetText("PlayerFat2"));
        }
        if (stage == WeightStage.Obese)
        {
            chat.Add(GetText("PlayerChubby1"));
            chat.Add(GetText("PlayerFat1"));
            chat.Add(GetText("PlayerFat2"));
        }
        if (stage >= WeightStage.MorbidlyObese)
        {
            chat.Add(GetText("PlayerChubby1"));
            chat.Add(GetText("PlayerFat1"));
            chat.Add(GetText("PlayerMorbidlyObese"));
        }
        if (stage >= WeightStage.Encumbered)
         chat.Add(GetText("PlayerEncumbered"));

        finalChat = chat;
        
        if (finalChat == "I hope a scrawny kid like you isn't all that is standing between us and Cthulhu's Eye." && stage > 0 && stage < 3)
        finalChat = "I hope a soft kid like you isn't all that is standing between us and Cthulhu's Eye.";
        
        if (finalChat == "I hope a scrawny kid like you isn't all that is standing between us and Cthulhu's Eye." && stage > 2)
        finalChat = "I hope a flabby kid like you isn't all that is standing between us and Cthulhu's Eye.";
    }
}
