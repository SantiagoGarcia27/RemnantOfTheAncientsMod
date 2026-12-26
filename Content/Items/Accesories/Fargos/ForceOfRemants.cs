using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using RemnantOfTheAncientsMod.Common;
using RemnantOfTheAncientsMod.Common.RemPlayer;
using RemnantOfTheAncientsMod.Common.UtilsTweaks;
using SangarUtilities.Common.UtilsTweaks;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static RemnantOfTheAncientsMod.Content.Items.Accesories.Fargos.DaylightEnchant;
using static RemnantOfTheAncientsMod.Content.Items.Accesories.Fargos.NightEnchant;
using static RemnantOfTheAncientsMod.Content.Items.Accesories.Fargos.ReinforcedIronEnchant;
using static RemnantOfTheAncientsMod.Content.Items.Accesories.Fargos.SandHeraldEnchant;
using static RemnantOfTheAncientsMod.Content.Items.Accesories.Fargos.TuxoniteEnchant;

namespace RemnantOfTheAncientsMod.Content.Items.Accesories.Fargos
{
    [ExtendsFromMod("FargowiltasSouls")]
    public class ForceOfRemants : BaseForce
    {
        public override string Texture => GetType().FullName.Replace('.', '/');
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ModLoader.TryGetMod("FargowiltasSouls", out Mod FargosSoulMod) != null;
        }
        public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
		}

		public override void SetDefaults()
		{
			Item.width = 26; 
			Item.height = 26;
			Item.maxStack = 1; 
			Item.value = Item.buyPrice(0, 1, 10, 72);  
			Item.rare = ItemRarityID.Purple;
			Item.accessory = true;
			Item.defense = 3;
		}
		
        float SpeedBonus = -20;
        float DamageReduction = 20;
        int CritBonus = 50;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(SpeedBonus, DamageReduction, CritBonus);

        public override float DrawScaleMultiplier => 1f;

        [JITWhenModsEnabled("FargowiltasSouls")]
        public override void UpdateAccessory(Player player, bool hideVisual)
		{
            player.AddEffect<DaylightEffect>(Item);
            player.AddEffect<TuxoniteEffect>(Item);
            player.AddEffect<NightEffect>(Item);
            player.AddEffect<ReinforcedIronDREffect>(Item);
            player.AddEffect<ReinforcedIronBallistaEffect>(Item);
            player.AddEffect<SandHeraldEffect>(Item);
            player.GetModPlayer<RemnantPlayer>().MinionsBuffInflict.Add(BuffID.Electrified);
            player.GetModPlayer<RemnantPlayer>().AllClassBuffInflict.Add(BuffID.Electrified); 
       
        }

        [JITWhenModsEnabled("FargowiltasSouls")]
        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            Utils1.FindAndReplaceTooltip(tooltips, "&0", Utils1.TooltipHotkeyString(FargosKeybindSystem.ToggNightTp),"Tooltip1");  
            base.SafeModifyTooltips(tooltips);
        }

        public override void AddRecipes()
		{
			CreateRecipe()
			.AddIngredient<NightEnchant>()
            .AddIngredient<SandHeraldEnchant>()
            .AddIngredient<ReinforcedIronEnchant>()
            .AddIngredient<DaylightEnchant>()
            .AddIngredient<TuxoniteEnchant>()
            .AddTile(CallUtils.TryGetTileFromMod(RemnantOfTheAncientsMod.FargowiltasMod, "LuminiteOmniforgeTile"))
            .Register();
		}
	}
}
