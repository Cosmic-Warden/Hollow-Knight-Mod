using HollowKnight.Common.Players;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace HollowKnight.Content.Projectiles
{
	// This file shows an animated projectile
	// This file also shows advanced drawing to center the drawn projectile correctly
	public class LifeEnderSwing : ModProjectile
    {
        bool rightSwing = false;
        bool downSwing = false;
        bool upSwing = false;
		bool canHit = true;
        bool longNail = false;
        bool mark = false;

        int width;
		int height;

        public override void SetStaticDefaults() {
			// Total count animation frames
			Main.projFrames[Projectile.type] = 4;
		}

		public override void SetDefaults()
        {
            width = 140;
            height = 60;
            Projectile.width = width; // The width of projectile hitbox
			Projectile.height = height; // The height of projectile hitbox

			Projectile.friendly = true; // Can the projectile deal damage to enemies?
			Projectile.DamageType = DamageClass.Generic; // Is the projectile shoot by a ranged weapon?
			Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
			Projectile.tileCollide = false; // Can the projectile collide with tiles?
			Projectile.penetrate = -1; // Look at comments ExamplePiercingProjectile
		}

		// Allows you to determine the color and transparency in which a projectile is drawn
		// Return null to use the default color (normally light and buff color)
		// Returns null by default.

		public override void AI()
        {
            // All projectiles have timers that help to delay certain events
            // Projectile.ai[0], Projectile.ai[1] — timers that are automatically synchronized on the client and server
            // Projectile.localAI[0], Projectile.localAI[0] — only on the client
            // In this example, a timer is used to only hit once, and properly increment animation frames

            Projectile.ai[0]++;

            if (Main.player[Projectile.owner].GetModPlayer<CharmStatPlayer>().longNail)
            {
                longNail = true;
				if (Projectile.ai[0] == 1)
				{
					Projectile.scale *= 1.5f;
				}
            }
            if (Main.player[Projectile.owner].GetModPlayer<CharmStatPlayer>().mark)
            {
                mark = true;
                if (Projectile.ai[0] == 1)
                {
                    Projectile.scale *= 2f;
                }
            }

            //make sure it can only hit once
            if (!canHit)
			{
				Projectile.damage = 0;
            }

			//change size based on longnail/MoP
            if ((longNail || mark) && Projectile.ai[0] == 1f)
            {
                width = (int)((1 + Main.player[Projectile.owner].GetModPlayer<CharmStatPlayer>().extraSize / 100f) * width);
                height = (int)((1 + Main.player[Projectile.owner].GetModPlayer<CharmStatPlayer>().extraSize / 100f) * height);
                Projectile.width = width;
                Projectile.height = height;
            }

			Projectile.position.X += 16f;

			if (Main.player[Projectile.owner].direction == 1)
			{
				rightSwing = true;
			}
			if (Main.player[Projectile.owner].controlDown == true)
			{
				downSwing = true;
			}
			if (Main.player[Projectile.owner].controlUp == true)
			{
				upSwing = true;
			}

            // put projectile right in front of player

            // Loop through the 4 animation frames, spending 6 ticks on each
            // Projectile.frame — index of current frame
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
				// Or more compactly Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
				if (++Projectile.frame >= Main.projFrames[Projectile.type])
					Projectile.frame = 0;
			}

			// Despawn this projectile after 24 ticks
			// You can use Projectile.timeLeft = 24f in SetDefaults() for same goal
			if (Projectile.ai[0] >= 24f) 
			{
				canHit = true;
				Projectile.Kill();
			}

			// Set both direction and spriteDirection to 1 or -1 (right and left respectively)
			// Projectile.direction is automatically set correctly in Projectile.Update, but we need to set it here or the textures will draw incorrectly on the 1st frame.
			Projectile.direction = Projectile.spriteDirection = (Projectile.velocity.X > 0f) ? 1 : -1;

			Projectile.rotation = Projectile.velocity.ToRotation();

            if (upSwing)
            {
                Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, -90f);

				if (mark)
				{
					Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, -144f);
                }
				if (longNail)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, -96f);
                }
                if (longNail && mark)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, -176);
                }

                Projectile.Resize(height, width); //original projectiles width and height, now flipped 
            }
            else if (downSwing)
            {
                Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, 90f);

                if (mark)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, 144f);
                }
                if (longNail)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, 96f);
                }
                if (longNail && mark)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(0, 176);
                }

                Projectile.Resize(height, width); //original projectiles width and height, now flipped 
            }
            else if (rightSwing)
            {
                Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(74f, 0);

                if (mark)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(144f, 0);
                }
                if (longNail)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(96f, 0);
                }
                if (longNail && mark)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(176, 0);
                }

            }
            // this last one would naturally be left swing 
            else
            {
                Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(-74f, 0);

                if (mark)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(-144f, 0);
                }
                if (longNail)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(-96f, 0);
                }
                if (longNail && mark)
                {
                    Projectile.Center = Main.player[Projectile.owner].Center + new Vector2(-176, 0);
                }

            }

            // Since our sprite has an orientation, we need to adjust rotation to compensate for the draw flipping
            if (upSwing)
			{
				Projectile.rotation -= MathHelper.Pi / 2;
				if (Main.player[Projectile.owner].direction == 1)
				{
					Projectile.rotation += MathHelper.Pi;
				}
			}else if (downSwing)
			{
				Projectile.rotation += MathHelper.Pi / 2;
                if (Main.player[Projectile.owner].direction == 1)
                {
                    Projectile.rotation += -MathHelper.Pi;
                }
            }
            else if (Projectile.spriteDirection == -1)
            {
                Projectile.rotation += MathHelper.Pi;
                // For vertical sprites use MathHelper.PiOver2
            }

            Projectile.Center += new Vector2(0, 16f);

            if(Projectile.frame == 0)
            {
                Projectile.Center += new Vector2(0, 8f);
                Projectile.rotation += MathHelper.Pi / 10;
            }
            if (Projectile.frame == 1)
            {
                Projectile.Center += new Vector2(0, -8f);
            }
            if (Projectile.frame == 2)
            {
                Projectile.Center += new Vector2(0, -32f);
                Projectile.rotation -= MathHelper.Pi / 10;
            }
            if (Projectile.frame == 3)
            {
                Projectile.Center += new Vector2(0, -12f);
            }
        }

        // this part launches player upwards after successfully landing down swing (aka pogo)
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if(upSwing)
            {
                Main.player[Projectile.owner].velocity.Y += 4f;
            }else if (downSwing)
			{
                Main.player[Projectile.owner].velocity.Y = -8f;
            }else if (rightSwing)
			{
				Main.player[Projectile.owner].velocity.X = -16f;
			}
			else
            {
                Main.player[Projectile.owner].velocity.X = 16f;
            }
            canHit = false;
        }   

		// Some advanced drawing because the texture image isn't centered or symmetrical
		// If you don't want to manually draw you can use vanilla projectile rendering offsets
		// Here you can check it https://github.com/tModLoader/tModLoader/wiki/Basic-Projectile#horizontal-sprite-example
		public override bool PreDraw(ref Color lightColor) {
			// SpriteEffects helps to flip texture horizontally and vertically
			SpriteEffects spriteEffects = SpriteEffects.None;
			if (Projectile.spriteDirection == -1)
				spriteEffects = SpriteEffects.FlipHorizontally;

			// Getting texture of projectile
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
			float offsetX = 62f;
			origin.X = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Width - offsetX : offsetX);

			// If sprite is vertical
			// float offsetY = 20f;
			// origin.Y = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Height - offsetY : offsetY);

			// Applying lighting and draw current frame
			Color drawColor = Projectile.GetAlpha(lightColor);
			Main.EntitySpriteDraw(texture,
				Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
				sourceRectangle, drawColor, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

			// It's important to return false, otherwise we also draw the original texture.
			return false;
		}
    }
}
