using System.Text.RegularExpressions;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using WgMod.Common.Players;

namespace WgMod.Common.GlobalNPCs.Dialog;

[Credit(ProjectRole.Programmer, Contributor.follycake)]
[Credit(ProjectRole.Dialog, Contributor.ANONYMOUS)]
public class WizardDialogNPC : DialogNPC
{
    public override int Type => NPCID.Wizard;
    public override string TypeName => nameof(NPCID.Wizard);

    public override void GetChat(NPC npc, ref string finalChat)
    {
        Player player = Main.LocalPlayer;
        if (!player.TryGetModPlayer(out WgPlayer wg))
            return;

        int stage = wg.Weight.GetStage();
        WeightedRandom<string> chat = new();
        chat.Add(finalChat);

        finalChat = chat;

        // TODO: Don't hardcode these
        if (finalChat == "I can see your future now... You will buy a lot of items from me!" && stage >= 1)
            finalChat = "I can see your future now... it seems your efforts at control will be in vain.";

        if (Regex.IsMatch(finalChat, @"\AWell, hi there, .*! What can I do for you today.\z") && stage > 0 && stage < 3)
            finalChat = $"Oh, and who might you be? …{Main.LocalPlayer.name}? My, you’ve changed!";

        if (Regex.IsMatch(finalChat, @"\AWell, hi there, .*! What can I do for you today.\z") && stage > 2 && stage < 6)
            finalChat = "Egad! A slime!… oh, it’s you.";

        if (Regex.IsMatch(finalChat, @"\AWell, hi there, .*! What can I do for you today.\z") && stage > 5)
            finalChat = $"I'm not so good with faces, but you have a very distinct air about you, {Main.LocalPlayer.name}.";
    }
}
