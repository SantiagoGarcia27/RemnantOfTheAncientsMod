using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using RemnantOfTheAncientsMod.Common.UI;
using SangarUtilities.Common.UtilsTweaks;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace RemnantOfTheAncientsMod.Common.ReaperSystem.ReaperUI
{
    public class ReaperSoulUIExtras : ModSystem
    {
        public static Dictionary<Mod, Dictionary<int, UIHoverImageButton>> Buttons = [];

        public static Asset<Texture2D> GetBossHead(NPC npc)
        {
            ReaperUpgradeRegister register = Reaper.soulData.FirstOrDefault(s => s.npcType == npc.type);
            int textureType = register?.NpcTextureType ?? npc.type;

            int index = NPCID.Sets.BossHeadTextures[textureType];

            if (index >= 0 && index < TextureAssets.NpcHeadBoss.Length)
                return TextureAssets.NpcHeadBoss[index];

            return TextureAssets.NpcHeadBoss[1];
        }

        public static bool SelectList(int npcId)
        {
            return Main.LocalPlayer.GetModPlayer<ReaperSoulsPlayer>().IsSoulLoaded(npcId);
        }
        public static float SelectActiveList(int npcId)
        {
            Player player = Main.LocalPlayer;

            float SoulsUpgradesConditon = player.GetModPlayer<ReaperSoulsPlayer>().GetSoulActiveValue(npcId);
            return SoulsUpgradesConditon;
        }
        public static bool CheckDistanceForBigIcons(NPC npc, Mod CalamityMod, ref float baseLefthPosition, ref float baseLefthPositionIncrement)
        {
            if(npc.type == NPCID.Deerclops)
            {
                baseLefthPosition += baseLefthPositionIncrement + 10;
                return true;
            }   
            if (CalamityMod != null)
            {
                if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "Providence"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 30;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "CeaselessVoid"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 30;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "Cryogen"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 10;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "DesertScourgeHead"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 10;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "HiveMind"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 20;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "Crabulon"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 10;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "Signus"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 10;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "StormWeaverHead"))
                {
                    baseLefthPosition += baseLefthPositionIncrement + 10;
                    return true;
                }
                else if (npc.type == CallUtils.TryGetNpcFromMod(CalamityMod, "DevourerofGodsHead"))
                {
                    baseLefthPosition += baseLefthPositionIncrement - 10;
                    return true;
                }
            }
            return false;
        }


    }

}

