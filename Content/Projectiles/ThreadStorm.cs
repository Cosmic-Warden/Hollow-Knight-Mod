using HollowKnight.Content.DamageClasses;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Projectiles
{
	// This example is similar to the Wooden Arrow projectile
	public class ThreadStorm : ModProjectile
	{
		public override void SetStaticDefaults() {
			// If this arrow would have strong effects (like Holy Arrow pierce), we can make it fire fewer projectiles from Daedalus Stormbow for game balance considerations like this:
			//ProjectileID.Sets.FiresFewerFromDaedalusStormbow[Type] = true;

			Main.projFrames[Projectile.type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 400; // The width of projectile hitbox
			Projectile.height = 400; // The height of projectile hitbox
			Projectile.penetrate = -1;
            Projectile.appliesImmunityTimeOnSingleHits = false;

			Projectile.friendly = true;
			Projectile.DamageType = ModContent.GetInstance<PaleDamage>();
			Projectile.timeLeft = 15;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 0;
            Projectile.tileCollide = false;
		}

		public override void AI() {
            // The code below was adapted from the ProjAIStyleID.Arrow behavior. Rather than copy an existing aiStyle using Projectile.aiStyle and AIType,
            // like some examples do, this example has custom AI code that is better suited for modifying directly.
            // See https://github.com/tModLoader/tModLoader/wiki/Basic-Projectile#what-is-ai for more information on custom projectile AI.

            //sets velocity to 0, and position to player every tick
            Projectile.position = new Vector2(Main.LocalPlayer.position.X - Projectile.width / 2, Main.LocalPlayer.position.Y - Projectile.width / 2);
			Projectile.velocity = Vector2.Zero;

			// loops through frames and supposedly draws them
            if (++Projectile.frameCounter >= 5)
            {
				Projectile.frameCounter = 0;
				Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = SpriteEffects.None;
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            // Calculating frameHeight and current Y pos dependence of frame
            // If texture without animation frameHeight is always texture.Height and startY is always 0
            int frameHeight = texture.Height / Main.projFrames[Type];
            int startY = frameHeight * Projectile.frame;

            // Get this frame on texture
            Rectangle sourceRectangle = new Rectangle(0, startY, texture.Width, frameHeight);

            // Alternatively, you can skip defining frameHeight and startY and use this:
            // Rectangle sourceRectangle = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);

            Vector2 origin = sourceRectangle.Size() / 2f;

            // If image isn't centered or symmetrical you can specify origin of the sprite
            // (0,0) for the upper-left corner
            //float offsetX = 20f;
            //origin.X = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Width - offsetX : offsetX);

            Main.EntitySpriteDraw(texture,
                Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                sourceRectangle, Color.White, Projectile.rotation, origin, Projectile.scale * 12, spriteEffects);

            return false;
        }

        public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.AbigailUpgrade, Projectile.position); // Plays the basic sound most projectiles make when hitting blocks.
			for (int i = 0; i < 24; i++) // Creates a splash of dust and more projectiles around the position the projectile dies.
			{
				Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemDiamond);
				dust.noGravity = true;
				dust.velocity *= 1.5f;
				dust.scale *= 0.7f;
            }
        }
    }
}