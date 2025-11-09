using HollowKnight.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class DashMaster : ModItem
	{
		// By declaring these here, changing the values will alter the effect, and the tooltip

		// Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

            Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(gold: 2, silver: 50);
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			// Some effects are applied in ExampleStatBonusAccessoryPlayer below.
			player.GetModPlayer<SpeedPlayer>().speed = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SprintMaster>())
                .AddIngredient(ItemID.Sapphire, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }

	// Some movement effects are not suitable to be modified in ModItem.UpdateAccessory due to how the math is done.
	// ModPlayer.PostUpdateRunSpeeds is suitable for these modifications.
	public class DashPlayer : ModPlayer
	{
		public bool speed = false;

		public override void ResetEffects() {
			speed = false;
		}

		public override void PostUpdateRunSpeeds() {
			// We only want our additional changes to apply if ExampleStatBonusAccessory is equipped and not on a mount.
			if (Player.mount.Active || !speed) {
				return;
			}

			// The following modifications are similar to Shadow Armor set bonus
			Player.runAcceleration *= 5f; // Modifies player run acceleration
			Player.maxRunSpeed *= 1.5f;
			Player.accRunSpeed *= 1.5f;
			Player.runSlowdown *= 5f;
		}
	}
}