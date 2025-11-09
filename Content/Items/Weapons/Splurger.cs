using HollowKnight.Content.DamageClasses;
using HollowKnight.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Weapons
{
	public class Splurger : ModItem
	{
		public override void SetDefaults() {
			// Modders can use Item.DefaultToRangedWeapon to quickly set many common properties, such as: useTime, useAnimation, useStyle, autoReuse, DamageType, shoot, shootSpeed, useAmmo, and noMelee.
			// See ExampleGun.SetDefaults to see comments explaining those properties
			Item.autoReuse = true;
			Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 15;
            Item.useTime = 15;
			Item.shootSpeed = 16f;
			Item.noMelee = true;
			Item.DamageType = ModContent.GetInstance<PaleDamage>();

            // Item.SetWeaponValues can quickly set damage, knockBack, and crit
            Item.SetWeaponValues(29, 1f);

			Item.width = 54; // Hitbox width of the item.
			Item.height = 22; // Hitbox height of the item.
			Item.rare = ItemRarityID.Green; // The color that the item's name will be in-game.
			Item.UseSound = SoundID.Item11; // The sound that this item plays when used.
			Item.shoot = ModContent.ProjectileType<Splurge>();
		}

		// Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
		public override void AddRecipes() {
			CreateRecipe()
                .AddIngredient(ItemID.BeetleHusk)
                .AddIngredient(ItemID.SoulofMight, 3)
                .AddTile(TileID.WorkBenches)
				.Register();
		}

		// The following method gives this gun a 38% chance to not consume ammo
		public override bool CanConsumeAmmo(Item ammo, Player player) {
			return Main.rand.NextFloat() >= 1f;
		}

		// The following method allows this gun to shoot when having no ammo, as long as the player has at least 10 example items in their inventory.
		// The gun will then shoot as if the default ammo for it, in this case the musket ball, is being used.
		public override bool NeedsAmmo(Player player) {
			return false;
		}

		// The following method makes the gun slightly inaccurate
		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			velocity = velocity.RotatedByRandom(MathHelper.ToRadians(1));
		}

		// This method lets you adjust position of the gun in the player's hands. Play with these values until it looks good with your graphics.
		public override Vector2? HoldoutOffset() {
			return new Vector2(-6f, -2f);
		}
	}
}
