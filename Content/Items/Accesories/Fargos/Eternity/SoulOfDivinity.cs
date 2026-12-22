using FargowiltasSouls;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RemnantOfTheAncientsMod.Common.Global;
using RemnantOfTheAncientsMod.Common.ModCompativilitie.Fargos;
using RemnantOfTheAncientsMod.Common.RemPlayer;
using RemnantOfTheAncientsMod.Content.Projectiles.Multiclass;
using SangarUtilities.Common.UtilsTweaks;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RemnantOfTheAncientsMod.Content.Items.Accesories.Fargos.Eternity
{
    [ExtendsFromMod("FargowiltasSouls")]
    [AutoloadEquip(EquipType.Wings)]
	public class SoulOfDivinity : FlightMasteryWings
	{
        public override string Texture => GetType().FullName.Replace('.', '/');
        public override bool IsLoadingEnabled(Mod mod) => ModLoader.TryGetMod("FargowiltasSouls", out Mod FargosSoulMod);
        public override bool Eternity => true;
        private const int NumFrames = 10;
        // public override int NumFrames => 10;
        public static int WingSlotID { get; private set; }

		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();

            Item.channel = true;
            Item.autoReuse = true;
            Item.useTime = 20;
            Item.useAnimation = 20;

            WingSlotID = Item.wingSlot;
			Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 10,false));
			ItemID.Sets.AnimatesAsSoul[Item.type] = true;
		}

		public override void SafeModifyTooltips(List<TooltipLine> tooltips)
		{
            if (Item.social)  return;

            string description = Language.GetTextValue("Mods.FargowiltasSouls.Items.EternitySoul.Extra.Additional");
            description += "                                                                                                                                                       ";

            if (Main.GameUpdateCount % 5u == 0 || EternitySoulSystem.TooltipLines == null)
            {
                EternitySoulSystem.TooltipLines = [];
                for (int j = 0; j < 7; j++)
                {
                    string line = Utils.NextFromCollection(Main.rand, EternitySoulSystem.Tooltips.Where((string s) => s.Length < description.Length).ToList());
                    if (EternitySoulSystem.TooltipLines.Contains(line)) j--; 
                    else EternitySoulSystem.TooltipLines.Add(line);
                    
                }
            }
            for (int i = 0; i < EternitySoulSystem.TooltipLines.Count; i++)
            {
                description = description + "\n" + EternitySoulSystem.TooltipLines[i];
            }

            tooltips.Add(new TooltipLine(Mod, "tooltip", description));
            tooltips.Add(new TooltipLine(Mod, "FlavorText", Language.GetTextValue("Mods.FargowiltasSouls.Items.EternitySoul.Extra.Flavor")));
        }

		public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
		{
			return ModContent.GetInstance<EternitySoul>().PreDrawTooltipLine(line,ref yOffset);   
        }

        public override bool CanUseItem(Player player)
        {
            return SandsofTime.CanUse(player);
        }

        public override void SetDefaults()
		{
			base.SetDefaults();
			Item.rare = ItemRarityID.Red;
            Item.value = 200000000;
			Item.shieldSlot = 5;
			Item.defense = 100;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 180;
			Item.useAnimation = 180;
			Item.UseSound = SoundID.Item6;
            Item.GetGlobalItem<CustomTooltip>().EternityItem = true;
        }

		public override void UseItemFrame(Player player)
		{
			SandsofTime.Use(player);
			SandsofTime.Use(player);
		}

		public override bool? UseItem(Player player) => true;

		public override void UpdateInventory(Player player)
		{
			ModContent.GetInstance<EternitySoul>().UpdateInventory(player);
		}

		public override void UpdateVanity(Player player)
		{
			ModContent.GetInstance<EternitySoul>().UpdateInventory(player);
		}  

        [JITWhenModsEnabled("FargowiltasSouls")]
        public override void UpdateAccessory(Player player, bool hideVisual)
		{
            ModContent.GetInstance<ForceOfRemants>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<GuardiansShield>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<EternitySoul>().UpdateAccessory(player, hideVisual);
            player.AddEffect<DivineAuraEffect>(Item);
            player.AddEffect<GodModeEffect>(Item);
        }

        public override bool WingUpdate(Player player, bool inUse)
        {
            if (inUse)
            {
                player.FargoSouls().wingFrameX = 0;

                if (++player.wingFrameCounter >= 4)
                {
                    player.wingFrameCounter = 0;
                    player.wingFrame = (player.wingFrame + 1) % NumFrames;
                }
            }
            else
            {
                player.FargoSouls().wingFrameX = 1;
                player.wingFrameCounter = 0;
                player.wingFrame = player.velocity.Y != 0f ? 1 : 0;
            }

            return true;
        }

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;
            Texture2D texture = drawData.texture;

            int frameX = Main.gameMenu || player.mount.Active ? 1 : player.FargoSouls().wingFrameX;

            int width = texture.Width / 2;
            int height = texture.Height / NumFrames;

            Rectangle frame = new(frameX * width, System.Math.Clamp(player.wingFrame, 0, NumFrames - 1) * height, width, height);

            Vector2 position = drawData.position + new Vector2(0f, -8f * player.gravDir);

            DrawData data = new(texture, position, frame, Color.White * (1f - drawInfo.shadow), player.bodyRotation, new Vector2(width / 2f, height / 2f), 1f, drawInfo.playerEffect, 0f)
            {
                shader = drawInfo.cWings
            };

            drawInfo.DrawDataCache.Add(data);

            return false;
        }

        public override void AddRecipes()
		{
			CreateRecipe()
			.AddIngredient<The_Legion>()
			.AddIngredient(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.FargosSoulMod, "EternitySoul"))
			.AddTile(CallUtils.TryGetTileFromMod(RemnantOfTheAncientsMod.FargowiltasMod, "CrucibleCosmosSheet"))
			.Register();
		}
	}

    [ExtendsFromMod("FargowiltasSouls")]
    public class DivineAuraEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SoulOfDivinityHeader>();
        public override int ToggleItemType => ModContent.ItemType<SoulOfDivinity>();
        int GodZoneproj = 0;
        public override void PostUpdateEquips(Player player)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<GodZone>()] <= 0)
            {
                GodZoneproj = Projectile.NewProjectile(Entity.GetSource_None(), player.position, Vector2.Zero, ModContent.ProjectileType<GodZone>(), 0, 0, player.whoAmI);
                Main.projectile[GodZoneproj].timeLeft = 1000;
            }
        }
    }

    [ExtendsFromMod("FargowiltasSouls")]
    public class GodModeEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SoulOfDivinityHeader>();
        public override int ToggleItemType => ModContent.ItemType<SoulOfDivinity>();
        public override void PostUpdateEquips(Player player) => player.GetModPlayer<RemnantPlayer>().Inmortal = true;    
    }
}

