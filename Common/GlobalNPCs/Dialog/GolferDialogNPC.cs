using Terraria;
using Terraria.ID;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class GolferDialogNPC : DialogNPC
{
    public override int Type => NPCID.Golfer;
    public override string TypeName => nameof(NPCID.Golfer);

    public override void GetChat(NPC npc, ref string finalChat)
    {
        Player player = Main.LocalPlayer;
        if (!player.TryGetModPlayer(out WgPlayer wg))
            return;

        int stage = wg.Weight.GetStage();
        WeightedRandom<string> chat = new();
        chat.Add(finalChat);

        if (stage >= WeightStage.Chubby)
        {
            chat.Add(GetText("PlayerChubby1"));
            chat.Add(GetText("PlayerChubby2"));
            chat.Add(GetText("PlayerChubby3"));
        }

        if (stage >= WeightStage.Obese)
        {
            chat.Add(GetText("PlayerObese1"));
            chat.Add(GetText("PlayerObese2"));
        }

        finalChat = chat;
    }
}
