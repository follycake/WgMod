using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class TavernkeepDialogNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.DD2Bartender;
    }

    public static string GetText(string suffix, params object[] args)
    {
        return Language.GetTextValue("Mods.WgMod.Dialogue.Tavernkeep." + suffix, args);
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
        chat.Add(GetText("PlayerChubby3"));
        chat.Add(GetText("PlayerChubby4"));
        }
        
        if (stage == WeightStage.Overweight)
        {
        chat.Add(GetText("PlayerChubby1"));
        chat.Add(GetText("PlayerChubby2"));
        chat.Add(GetText("PlayerChubby4"));
        }
        
        if (stage == WeightStage.Fat)
        chat.Add(GetText("PlayerFat", Main.LocalPlayer.name));
        
        if (stage == WeightStage.Obese)
        chat.Add(GetText("PlayerFat", Main.LocalPlayer.name));
        
        if (stage == WeightStage.MorbidlyObese)
        {
        chat.Add(GetText("PlayerFat", Main.LocalPlayer.name));
        chat.Add(GetText("PlayerMorbidlyObese"));
        }
        
        if (stage == WeightStage.BarelyMobile)
        {
        chat.Add(GetText("PlayerFat", Main.LocalPlayer.name));
        chat.Add(GetText("PlayerMorbidlyObese"));
        }
        
        if (stage >= WeightStage.Encumbered)
        {
        chat.Add(GetText("PlayerEncumbered1"));
        chat.Add(GetText("PlayerEncumbered2"));
        }
        
        finalChat = chat;
    }
}
