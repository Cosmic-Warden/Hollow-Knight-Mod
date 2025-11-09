using HollowKnight.Content.DamageClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Weapons
{
	public class SentrySpear : ModItem
	{
		public override void SetDefaults() {
			// Alter any of these values as you see fit, but you should probably keep useStyle on 1, as well as the noUseGraphic and noMelee bools

			// Common Properties
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(silver: 50);
			Item.maxStack = 1;

			// Use Properties
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 25;
			Item.useTime = 25;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.consumable = false;

			// Weapon Properties			
			Item.damage = 33;
			Item.knockBack = 5f;
			Item.noUseGraphic = true; // The item should not be visible when used
			Item.noMelee = true; // The projectile will do the damage and not the item
			Item.DamageType = ModContent.GetInstance<PaleDamage>();

			// Projectile Properties
			Item.shootSpeed = 18f;
			Item.shoot = ModContent.ProjectileType<Projectiles.SentrySpearProjectile>(); // The projectile that will be thrown
		}

		// Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
		public override void AddRecipes() 
		{
			CreateRecipe()
                .AddIngredient(ItemID.Spike, 2)
                .AddIngredient(ItemID.Bone, 8)
                .AddTile(TileID.WorkBenches)
				.Register();
        }
	}
}