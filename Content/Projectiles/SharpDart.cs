using HollowKnight.Content.DamageClasses;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Projectiles
{
	// This example is similar to the Wooden Arrow projectile
	public class SharpDart : ModProjectile
	{
		public override void SetStaticDefaults() {
			// If this arrow would have strong effects (like Holy Arrow pierce), we can make it fire fewer projectiles from Daedalus Stormbow for game balance considerations like this:
			//ProjectileID.Sets.FiresFewerFromDaedalusStormbow[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 80; // The width of projectile hitbox
			Projectile.height = 80; // The height of projectile hitbox
			Projectile.penetrate = -1;

			Projectile.friendly = true;
			Projectile.DamageType = ModContent.GetInstance<PaleDamage>();
			Projectile.timeLeft = 20;
		}

		public override void AI() {
			// The code below was adapted from the ProjAIStyleID.Arrow behavior. Rather than copy an existing aiStyle using Projectile.aiStyle and AIType,
			// like some examples do, this example has custom AI code that is better suited for modifying directly.
			// See https://github.com/tModLoader/tModLoader/wiki/Basic-Projectile#what-is-ai for more information on custom projectile AI.

			// The projectile is rotated to face the direction of travel
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.AbigailUpgrade, Projectile.position); // Plays the basic sound most projectiles make when hitting blocks.
			for (int i = 0; i < 4; i++) // Creates a splash of dust and more projectiles around the position the projectile dies.
			{
				Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemDiamond);
				dust.noGravity = true;
				dust.velocity *= 1.5f;
				dust.scale *= 0.7f;
            }
        }
    }
}