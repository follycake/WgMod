using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.ModLoader;
using WgMod.Common.Configs;
using WgMod.Common.Players;

namespace WgMod.Common.Systems;

public class ChatHelperSystem : ModSystem
{
    public override void Load()
    {
        On_ChatMessage.ctor_string += OnConstruct;
    }

    public override void Unload()
    {
        On_ChatMessage.ctor_string -= OnConstruct;
    }

    static void OnConstruct(On_ChatMessage.orig_ctor_string orig, ChatMessage self, string message)
    {
        self.Text = message;
        if (WgClientConfig.Instance.EnableFatMessages && Main.LocalPlayer.TryGetModPlayer(out WgPlayer wg) && wg.Weight.GetStage() >= wg.MaxStage / 2)
        {
            self.Text = FatText.Translate(message, new FatTextOptions()
            {
                MoanSfx = true,
                BurpSfx = true,
                GutSfx = true,
                StutteredWords = true,
                SfxAmount = 0.5f
            });
        }
    }
}
