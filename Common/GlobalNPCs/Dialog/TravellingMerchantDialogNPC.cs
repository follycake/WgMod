using Terraria;
using Terraria.ID;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class TravellingMerchantDialogNPC : DialogNPC
{
    public override int Type => NPCID.TravellingMerchant;
    public override string TypeName => nameof(NPCID.TravellingMerchant);

    public override void GetChat(NPC npc, ref string finalChat)
    {
        Player player = Main.LocalPlayer;
        if (!player.TryGetModPlayer(out WgPlayer wg))
            return;

        int stage = wg.Weight.GetStage();
        WeightedRandom<string> chat = new();
        chat.Add(finalChat);

        if (stage >= WeightStage.MorbidlyObese)
            chat.Add(GetText("PlayerMorbidlyObese"));

        if (stage >= WeightStage.BarelyMobile)
            chat.Add(GetText("PlayerBarelyMobile"));

        finalChat = chat;
    }
}
