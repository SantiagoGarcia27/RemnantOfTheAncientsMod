using RemnantOfTheAncientsMod.Common.RemPlayer;
using Terraria;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace RemnantOfTheAncientsMod.Content.Buffs.Buffs.Scrolls
{
    public class QueenSlimeScrollBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.persistentBuff[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            Main.debuff[Type] = false; //Add this so the nurse doesn't remove the buff when healing
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statLifeMax2 += (player.statLifeMax * 20) / 100;
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.moveSpeed += 0.50f;
            player.maxMinions++;
            int Buff = BuffType<QueenSlimeScrollBuff>();
            player.GetModPlayer<RemnantPlayer>().ScrollImmunity(Buff);
        }
    }
}
  