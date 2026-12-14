using Microsoft.Xna.Framework;
using RemnantOfTheAncientsMod.Common.Global;
using RemnantOfTheAncientsMod.Content.Projectiles.HeldItem;
using RemnantOfTheAncientsMod.Content.Projectiles.Mage;
using SangarUtilities.Common.UtilsTweaks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace RemnantOfTheAncientsMod.Content.Items.Weapons.Magic
{
    public class Horizon : ModItem
	{

		public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

		public override void SetDefaults()
		{
			Item.damage = 100;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.DamageType = DamageClass.Magic;

			Item.mana = 12;
			Item.rare = ItemRarityID.Red;
            Item.knockBack = 0.1f;

            Item.width = 30;
			Item.height = 34;
		
            Item.UseSound = SoundID.Item34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.shootSpeed = 6f;

            Item.noMelee = true;
            Item.channel = true;

            Item.shoot = ModContent.ProjectileType<NebulaTyphoon>();
			Item.value = Item.sellPrice(gold: 10);

			Item.autoReuse = true;
			Item.reuseDelay = 0;
            Item.noUseGraphic = false;

            Item.scale = 0.5f;

            Item.GetGlobalItem<CustomTooltip>().SecondHabilitie = true;

            if(RemnantOfTheAncientsMod.CalamityMod != null)
            SetDefaultsCalamity();
        }

        [JITWhenModsEnabled("CalamityMod")]
        public void SetDefaultsCalamity()
        {
            Item.damage = Item.damage + (int)MathUtils.GetValueFromPorcentage(Item.damage, 20);
            Item.rare = CallUtils.TryGetRarityFromMod(RemnantOfTheAncientsMod.CalamityMod, "BurnishedAuric", ItemRarityID.Red);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
            if (player.altFunctionUse != 2)
            {
                Projectile.NewProjectileDirect(source, position, velocity, ProjectileID.LaserMachinegun, damage, knockback);
            }
            else
            {
                if (player.ownedProjectileCounts[ModContent.ProjectileType<HorizonHeldProj>()] <= 0)
                {
                    var p = Projectile.NewProjectileDirect(source, position, velocity, ModContent.ProjectileType<HorizonHeldProj>(), 0, 0, player.whoAmI, 3);
                    p.timeLeft = 70;
                }
            }

            return true;
		}

        public override bool AltFunctionUse(Player player) => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            int mainDamage = damage;

            bool isStrong = Main.rand.NextBool(10);

            int secondaryDamage = (int)MathUtils.GetValueFromPorcentage(mainDamage, 80);
            int finalSecondaryDamage = isStrong ? (int)(secondaryDamage * 2f) : secondaryDamage;

            int firstProj = ProjectileID.LastPrism;
            int secondProj = isStrong ? ModContent.ProjectileType<NebulaTyphoon_Strong>() : ModContent.ProjectileType<NebulaTyphoon>();

            damage = player.altFunctionUse != 2? mainDamage : finalSecondaryDamage;
            type = player.altFunctionUse != 2 ? firstProj : secondProj;

            base.ModifyShootStats(player, ref position, ref velocity, ref type, ref damage, ref knockback);
        }
        public override float UseSpeedMultiplier(Player player)
        {
            return player.altFunctionUse != 2 ? 1f : 0.5f;
        }
     
        public override void AddRecipes()
		{
            Recipe recipe = CreateRecipe()
            .AddIngredient(ItemID.WandofSparking, 1)
            .AddIngredient(ItemID.LaserMachinegun, 1)
            .AddIngredient(ItemID.RazorbladeTyphoon, 1)
            .AddIngredient(ItemID.NebulaBlaze, 1)
            .AddIngredient<RazorpineV2>()
            .AddIngredient(ItemID.LastPrism, 1)
            .AddTile(TileID.LunarCraftingStation);

            if (RemnantOfTheAncientsMod.CalamityMod != null) 
                recipe.AddIngredient(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.CalamityMod, "AuricBar",ItemID.LunarBar), 5);

            recipe.Register();
		}
	}
}
