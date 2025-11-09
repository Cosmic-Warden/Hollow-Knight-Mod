using HollowKnight.Content.DamageClasses;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Projectiles
{
	// This example is similar to the Wooden Arrow projectile
	public class Splurge : ModProjectile
	{
		public override void SetStaticDefaults() {
			// If this arrow would have strong effects (like Holy Arrow pierce), we can make it fire fewer projectiles from Daedalus Stormbow for game balance considerations like this:
			//ProjectileID.Sets.FiresFewerFromDaedalusStormbow[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 6; // The width of projectile hitbox
			Projectile.height = 7; // The height of projectile hitbox
			Projectile.penetrate = 1;

			Projectile.friendly = true;
			Projectile.DamageType = ModContent.GetInstance<PaleDamage>();
			Projectile.timeLeft = 100;
		}

		public override void AI() {
			// The code below was adapted from the ProjAIStyleID.Arrow behavior. Rather than copy an existing aiStyle using Projectile.aiStyle and AIType,
			// like some examples do, this example has custom AI code that is better suited for modifying directly.
			// See https://github.com/tModLoader/tModLoader/wiki/Basic-Projectile#what-is-ai for more information on custom projectile AI.

			// Apply gravity after a quarter of a second
			Projectile.ai[0] += 1f;
			if (Projectile.ai[0] >= 15f) {
				Projectile.ai[0] = 15f;
				Projectile.velocity.Y += 0.1f;
			}

			// Make it not pierce when summoned (ai[1] is only set to value of 1 when spawned from a source projectile on death, 2 on hitting an enemy)
			if (Projectile.ai[1] == 1)
			{
				Projectile.penetrate = -1;
			}
			if (Projectile.ai[1] == 2)
			{
				Projectile.penetrate = -1;
				Projectile.timeLeft = 20;
			}

			// The projectile is rotated to face the direction of travel
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			// Cap downward velocity
			if (Projectile.velocity.Y > 16f) {
				Projectile.velocity.Y = 16f;
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.DripSplash, Projectile.position); // Plays the basic sound most projectiles make when hitting blocks.
			for (int i = 0; i < 4; i++) // Creates a splash of dust and more projectiles around the position the projectile dies.
			{
				Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Pumpkin);
				dust.noGravity = true;
				dust.velocity *= 1.5f;
				dust.scale *= 0.7f;
				if (Projectile.ai[1] == 0)
				{
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), new Vector2(Projectile.position.X + Random.Shared.Next(-15, 15), Projectile.position.Y + Random.Shared.Next(-15, 15)), Projectile.velocity.RotatedByRandom(6.283), ModContent.ProjectileType<Splurge>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, 1);
                    Dust dust2 = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CopperCoin);
                    dust2.noGravity = true;
                    dust2.velocity *= 1.5f;
                    dust2.scale *= 0.7f;
                }
            }
        }

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Projectile.ai[1] == 0) 
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Main.player[Projectile.owner].position, Projectile.velocity.RotatedByRandom(0.3), ModContent.ProjectileType<Splurge>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, 2);
			}
        }
    }
}