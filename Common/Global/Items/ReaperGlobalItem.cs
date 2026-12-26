using RemnantOfTheAncientsMod.Common.ReaperSystem;
using RemnantOfTheAncientsMod.Common.UtilsTweaks;
using RemnantOfTheAncientsMod.Content.Items.Accesories;
using RemnantOfTheAncientsMod.Content.Items.Armor.Reaper;
using RemnantOfTheAncientsMod.Content.Items.Consumables.BossSummon;
using RemnantOfTheAncientsMod.Content.Items.Tools.Utilidad;
using SangarUtilities.Common.UtilsTweaks;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace RemnantOfTheAncientsMod.Common.Global.Items
{
	public class ReaperGlobalItem : GlobalItem
	{
		public override bool InstancePerEntity => true;
		public static float originalsize = 1;
		public float newsize = 0;

		public readonly float ReaperWeaponScale = 2.5f;
		public static float currentScale = 1;

        public override void Load()
        {
            On_Item.CheckLavaDeath += On_Item_CheckLavaDeath;
            base.Load();
        }

        public override void UpdateInventory(Item item, Player player)
        {
            if (Reaper.ReaperMode) ReaperSetDefaut(item);

            ReaperConsumable(item, player);

            base.UpdateInventory(item, player);
        }

		public override void ModifyItemScale(Item item, Player player, ref float scale)
		{
			ReaperPlayer modPlayer = player.GetModPlayer<ReaperPlayer>();

			if (modPlayer.ChaliceOn && Reaper.ReaperMode && !item.IsAir && item.damage > 0 && item.CountsAsClass(DamageClass.Melee) && item.active)
			{
                currentScale = ReaperWeaponScale;
                scale *= ReaperWeaponScale;
			}
			else
			{
                currentScale = 1;

            }
			base.ModifyItemScale(item, player,ref scale);

        }
		public static void ReaperSetDefaut(Item item)
		{
			if (item.type == ModContent.ItemType<ReaperChalice>())
			{
				item.accessory = Reaper.ReaperMode;
			}
		}
		static List<int> BossSummons = [];
		public static void ReaperConsumable(Item item, Player player)
		{
			AddEventSummon();
            AddBossSummon();
			if (RemnantOfTheAncientsMod.ThoriumMod != null) AddBossSummonThorium();

            CustomTooltip customTooltipGlobalItem = item.GetGlobalItem<CustomTooltip>();

            if (RemnantOfTheAncientsMod.CalamityMod == null)
			{			
				if (BossSummons.Contains(item.type))
				{
					bool consumable = !Reaper.ReaperMode;
					if(consumable == true)
                        consumable = !Utils1.PlayerHaveItem(player, ModContent.ItemType<BossSummonSaver>());

                    customTooltipGlobalItem.BossSummon = Reaper.ReaperMode;
					item.consumable = consumable;
                }
			}
			else
			{
				if (BossSummons.Contains(item.type))
				{
					item.consumable = false;
                    customTooltipGlobalItem.BossSummon = Reaper.ReaperMode;
                }
			}
		}
        public override void OnConsumeItem(Item item, Player player)
        {
            if (Reaper.ReaperMode)
            {
                if (item.type == ItemID.LihzahrdPowerCell || item.type == ItemID.DD2ElderCrystal)
                {
                    Item.NewItem(item.GetSource_ReleaseEntity(), item.Hitbox, item.type, 1);
                }
            }
            base.OnConsumeItem(item, player);
        }
        public static void AddEventSummon()
		{
            SafeAddContentToList(ItemID.BloodMoonStarter);
            SafeAddContentToList(ItemID.GoblinBattleStandard);
            SafeAddContentToList(ItemID.DD2ElderCrystal);
            SafeAddContentToList(ItemID.SnowGlobe);
            SafeAddContentToList(ItemID.SolarTablet);
            SafeAddContentToList(ItemID.PirateMap);
            SafeAddContentToList(ItemID.PumpkinMoonMedallion);
            SafeAddContentToList(ItemID.NaughtyPresent);
            SafeAddContentToList(ModContent.ItemType<RaidersSummon>());
        }
		public static void AddBossSummon()
		{
            SafeAddContentToList(ItemID.SlimeCrown);
            SafeAddContentToList(ItemID.SuspiciousLookingEye);
            SafeAddContentToList(ItemID.WormFood);
            SafeAddContentToList(ItemID.BloodySpine);
            SafeAddContentToList(ItemID.Abeemination);
            SafeAddContentToList(ItemID.DeerThing);
            SafeAddContentToList(ItemID.GuideVoodooDoll);
            SafeAddContentToList(ItemID.QueenSlimeCrystal);
            SafeAddContentToList(ItemID.MechanicalEye);
            SafeAddContentToList(ItemID.MechanicalWorm);
            SafeAddContentToList(ItemID.EmpressButterfly);
            SafeAddContentToList(ItemID.TruffleWorm);
            SafeAddContentToList(ItemID.MechanicalSkull);
            SafeAddContentToList(ItemID.CelestialSigil);
            SafeAddContentToList(ModContent.ItemType<StrikingGeode>());
            SafeAddContentToList(ModContent.ItemType<DesertGlyph>());
            SafeAddContentToList(ModContent.ItemType<SoulBurner>());
            SafeAddContentToList(ModContent.ItemType<FrozenArtifact>());
            SafeAddContentToList(ModContent.ItemType<BulbOnAPot>());
            SafeAddContentToList(ModContent.ItemType<InfernalCalis>());
            SafeAddContentToList(ModContent.ItemType<ElderSpeaker>());
        }
		[JITWhenModsEnabled("ThoriumMod")]
		public static void AddBossSummonThorium()
		{
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "StormFlare"));
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "JellyfishResonator"));
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "UnstableCore"));
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "AncientBlade"));
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "StarCaller"));
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "StriderTear"));
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "VoidLens"));
			SafeAddContentToList(CallUtils.TryGetItemFromMod(RemnantOfTheAncientsMod.ThoriumMod, "DoomSayersCoin"));
		}
		public static void SafeAddContentToList(int id)
		{
            if (!BossSummons.Contains(id)) BossSummons.Add(id);
        }
		public static void ReaperWingsNerf(Player player)
		{
			int OgWingTime;
            if (!Reaper.ReaperMode) return;

            if (player.wingTimeMax < 4) return;

            ReaperEffectsPlayer reaperEffectsPlayer = player.GetModPlayer<ReaperEffectsPlayer>();

            OgWingTime = player.wingTimeMax;

            player.wingTimeMax = !reaperEffectsPlayer.SoulIsEnabled(NPCID.Retinazer) ? OgWingTime / 2 : OgWingTime;
		}

        private void On_Item_CheckLavaDeath(On_Item.orig_CheckLavaDeath orig, Item item, int i)
        {
           
            if (Reaper.ReaperMode)
            {
                Player player = item.playerIndexTheItemIsReservedFor >= 0 ? Main.player[item.playerIndexTheItemIsReservedFor] : null;
                player ??= Main.LocalPlayer;

                if (player.GetModPlayer<ReaperSoulsPlayer>().AllSoulsAreActive())
                {
                    if (item.type == ItemID.ReaperHood)
                    {
                        TransformItem(item,ModContent.ItemType<Reaper_Hood>());
                    }
                    else if (item.type == ItemID.ReaperRobe)
                    {
                        TransformItem(item,ModContent.ItemType<Reaper_Robe>());
                    }
                    else if (item.type == ModContent.ItemType<ReaperPants>())
                    {
                        TransformItem(item,ModContent.ItemType<Reaper_Pants>());
                    }
                }
                if (item.type == ItemID.GuideVoodooDoll)
                {
                    TransformItem(item, ModContent.ItemType<SoulBurner>());
                    return;
                }
            }
            orig(item, i);
        }
        private void TransformItem(Item item, int newType)
        {
            int stack = item.stack;

            item.SetDefaults(newType);
            item.stack = stack;
            item.lavaWet = true;
            item.velocity.Y -= 10; 
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI);
            }
        }
    }
}
