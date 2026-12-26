using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

public class ShaderSystem : ModSystem
{
    public static Asset<Effect> WarningShine;

    public override void Load()
    {
        if (Main.dedServ)
            return;

        WarningShine = ModContent.Request<Effect>("RemnantOfTheAncientsMod/Assets/Effects/BossMarkShader", AssetRequestMode.ImmediateLoad);
    }

    public override void Unload()
    {
        WarningShine = null;
    }
}