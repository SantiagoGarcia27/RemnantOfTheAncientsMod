using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using RemnantOfTheAncientsMod.Common.UtilsTweaks;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace RemnantOfTheAncientsMod.Content.Projectiles.BossProjectiles
{
	public class BossMark : ModProjectile
	{
		public float MaxScale => Math.Max(0.01f,Projectile.ai[0]);


		public override void SetDefaults()
		{
			Projectile.width = 46;
			Projectile.height = 36;
			Projectile.friendly = true;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Utils1.FormatTimeToTick(Second:2);
			Projectile.light = 1.75f;
			Projectile.scale = 1;
			Projectile.extraUpdates = 0;
			Projectile.ignoreWater = true;
		}

        public override void AI()
        {
			if (Projectile.scale < MaxScale)
			Projectile.scale += 0.05f;

            base.AI();
        }
        public override Color? GetAlpha(Color lightColor)
        {
            float progress = 1f - Projectile.timeLeft / 180f;

            /*return Color.Lerp(
                Color.Purple,
                Color.Cyan,
                MathHelper.Clamp(progress, 0f, 1f)
            ) * Projectile.Opacity;*/

            return base.GetAlpha(lightColor);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color colorBase = Color.OrangeRed;

            Effect effect = ShaderSystem.WarningShine.Value;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Main.spriteBatch.End();

            effect.Parameters["uTime"].SetValue(Main.GlobalTimeWrappedHourly);

            effect.Parameters["uSpeed"].SetValue(0.5f);
            effect.Parameters["uWidth"].SetValue(0.12f);
            effect.Parameters["uIntensity"].SetValue(0.8f);

            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, effect, Main.GameViewMatrix.TransformationMatrix);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, colorBase * Projectile.Opacity, Projectile.rotation, texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }

	}
}