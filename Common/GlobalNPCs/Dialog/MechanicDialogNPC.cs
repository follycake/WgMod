using Terraria;
using Terraria.ID;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class MechanicDialogNPC : DialogNPC
{
    public override int Type => NPCID.Mechanic;
    public override string TypeName => nameof(NPCID.Mechanic);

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

        if (stage >= WeightStage.Fat)
        {
            chat.Add(GetText("PlayerFat1"));
            chat.Add(GetText("PlayerFat2"));
        }

        if (stage >= WeightStage.MorbidlyObese)
            chat.Add(GetText("PlayerMorbidlyObese", Main.LocalPlayer.name));

        finalChat = chat;
    }
}
