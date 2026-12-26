using RemnantOfTheAncientsMod.Content.Items.Items;
using RemnantOfTheAncientsMod.Content.Projectiles.BossProjectiles.Frozen;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace RemnantOfTheAncientsMod.Content.Items.Weapons.Magic
{
    public class frozen_staff : ModItem
	{
		public override void SetStaticDefaults()
		{
			Item.staff[Item.type] = true;
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
		}

		public override void SetDefaults()
		{
			Item.damage = 30;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Magic;
			Item.channel = true;
			Item.mana = 2;
			Item.rare = ItemRarityID.LightRed;
			Item.width = 46;
			Item.height = 46;
			Item.useTime = 8;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.shootSpeed = 14f;
			Item.useAnimation = 5;
			Item.shoot = ModContent.ProjectileType<frozen_p_f>();
			Item.UseSound = SoundID.Item39;
			Item.value = Item.sellPrice(gold: 3);
			Item.autoReuse = true;
		}

        public override void AddRecipes()
        {
            CreateRecipe()
             .AddIngredient(ItemID.AmethystStaff, 1)
             .AddIngredient(ModContent.ItemType<Ice_escense>(), 5)
             .AddTile(TileID.Anvils)
             .Register();
        }
    }
}