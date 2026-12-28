using Terraria;
using Terraria.ID;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class ZoologistDialogNPC : DialogNPC
{
    public override int Type => NPCID.BestiaryGirl;
    public override string TypeName => "Zoologist";

    public override void GetChat(NPC npc, ref string finalChat)
    {
        Player player = Main.LocalPlayer;
        if (!player.TryGetModPlayer(out WgPlayer wg))
            return;

        int stage = wg.Weight.GetStage();
        WeightedRandom<string> chat = new();
        chat.Add(finalChat);

        if (!Main.dayTime && (Main.bloodMoon || Main.moonPhase == 0))
        {
            if (stage >= WeightStage.Obese)
                chat.Add(GetText("PlayerObeseTransformed"));
        }
        else
        {
            if (stage == WeightStage.Overweight)
            {
                chat.Add(GetText("PlayerOverweight1", Main.LocalPlayer.name));
                chat.Add(GetText("PlayerOverweight2"));
            }
            if (stage == WeightStage.Fat)
            {
                chat.Add(GetText("PlayerOverweight1", Main.LocalPlayer.name));
                chat.Add(GetText("PlayerOverweight2"));
            }
            if (stage >= WeightStage.Obese)
            {
                chat.Add(GetText("PlayerObese1"));
                chat.Add(GetText("PlayerObese2"));
                chat.Add(GetText("PlayerObese3"));
            }

            if (WgGlobalNPC.GetStage(npc) > 0)
                chat.Add(GetText("Fat"));
        }

        finalChat = chat;
    }
}
