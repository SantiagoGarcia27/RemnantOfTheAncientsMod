using Microsoft.Xna.Framework.Graphics;
using RemnantOfTheAncientsMod.Common.Global.NPCs;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

public class RemnantGlobalBossbar : GlobalBossBar
{
    public override bool PreDraw(SpriteBatch spriteBatch, NPC npc, ref BossBarDrawParams drawParams)
    {
        if (npc.ModNPC == null) 
            return base.PreDraw(spriteBatch, npc,ref drawParams);
        return npc.GetGlobalNPC<RemnantGlobalNPC>().ShouldDrawBossBar;
    }
}