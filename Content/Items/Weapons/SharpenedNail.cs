using HollowKnight.Content.DamageClasses;
using HollowKnight.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Weapons
{ 
	// This is a basic item template.
	// Please see tModLoader's ExampleMod for every other example:
	// https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
	public class SharpenedNail : ModItem
    {

        // The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.HollowKnight.hjson' file.
        public override void SetDefaults()
		{
			Item.damage = 57;
			Item.DamageType = ModContent.GetInstance<PaleDamage>();
            Item.knockBack = 6;
            Item.crit = 14;

            Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = SoundID.Item1;
			Item.noMelee = true;
			Item.noUseGraphic = true;

            Item.value = Item.buyPrice(gold: 9);
			Item.rare = ItemRarityID.Green;
			Item.autoReuse = true;
            Item.width = 40;
            Item.height = 40;

			Item.shoot = ModContent.ProjectileType<NailSwing>();
        }

		public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ModContent.ItemType<OldNail>())
            .AddIngredient(ItemID.ShadowScale, 5)
            .AddTile(TileID.Anvils)
            .Register();

            CreateRecipe()
            .AddIngredient(ModContent.ItemType<OldNail>())
            .AddIngredient(ItemID.TissueSample, 5)
            .AddTile(TileID.Anvils)
            .Register();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
			// Using the shoot function, we override the swing projectile to set ai[0] (which attack it is)
			// if(Player.controlDown)
			if (player.direction == 1)
			{
				Projectile.NewProjectile(source, position + new Vector2(90, 0), velocity, type, damage, knockback);
			}
			else
			{
                Projectile.NewProjectile(source, position + new Vector2(-90, 0), velocity, type, damage, knockback);
            }
            return false; // return false to prevent original projectile from being shot
        }
        public override bool MeleePrefix()
        {
            return true; // return true to allow weapon to have melee prefixes (e.g. Legendary)
        }
    }
}
