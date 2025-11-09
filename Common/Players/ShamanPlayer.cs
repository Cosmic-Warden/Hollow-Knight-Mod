using HollowKnight.Common.Systems;
using HollowKnight.Content.Items.Consumables;
using HollowKnight.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace HollowKnight.Content.Players
{
    public class ShamanPlayer : ModPlayer
    {
        // Dash configuration
        public bool hasSharpDart;
        public bool hasThreadStorm;
        public bool hasSilkSpear;
        public bool has;
        private int cooldown;
        private int dashTimer;
        private const int dashDuration = 35;
        private const int dashSpeed = 22;
        private const int cooldownTime = 60;

        public override void ResetEffects()
        {
            // reset every tick
            hasSharpDart = false;
            hasThreadStorm = false;
            hasSilkSpear = false;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            // Handle dash key input
            if (KeybindSystem.UseShamanAbilityKey.JustPressed && cooldown <= 0)
            {
                if (hasSharpDart)
                {
                    DashForward();
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.position, new Vector2(Player.velocity.X, 0), ModContent.ProjectileType<SharpDart>(), 60, 6);
                }
                if (hasThreadStorm)
                {
                    ThreadStorm();
                }
            }
        }

        public void ThreadStorm()
        {
            if(cooldown <= 0)
            {
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.position, Vector2.Zero, ModContent.ProjectileType<ThreadStorm>(), 12, 0.5f);
                cooldown = 120;
            }
            cooldown--;
        }

        public override void PreUpdateMovement()
        {
            if (dashTimer > 0)
            {
                DoDashEffects();
            }

            if (cooldown > 0)
                cooldown--;
        }

        private void DashForward()
        {
            dashTimer = dashDuration;
            cooldown = cooldownTime;
            Player.velocity.X = Player.direction * dashSpeed;
            Player.immune = true;
            Player.immuneTime = 40;

            // Play sound or dust
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item37, Player.Center);
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.MagicMirror, Player.velocity.X * 0.5f, Player.velocity.Y * 0.5f, 150, default, 1.2f);
            }
        }

        private void DoDashEffects()
        {
            dashTimer--;
            Player.velocity.X = Player.direction * dashSpeed * 0.8f;

            if (dashTimer <= 0)
                Player.immune = false;
        }
    }
}
