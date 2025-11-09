using HollowKnight.Common.Players;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Consumables
{
	// This file showcases how to create an item that increases the player's maximum mana on use.
	// Within your ModPlayer, you need to save/load a count of usages. You also need to sync the data to other players.
	// The overlay used to display the custom mana crystals can be found in Common/UI/ResourceDisplay/VanillaManaOverlay.cs
	internal class CharmNotch4 : ModItem
	{
		public static readonly int Power = 4;

		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Power);

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.CloneDefaults(ItemID.ManaCrystal);
            Item.color = Color.LightGreen;
        }

		public override bool CanUseItem(Player player) {
			// This check prevents this item from being used before vanilla mana upgrades are maxed out.
			return !player.GetModPlayer<CharmStatPlayer>().slots[Power - 1];
		}

		public override bool? UseItem(Player player) {
			// Moving the exampleManaCrystals check from CanUseItem to here allows this example crystal to still "be used" like Mana Crystals can be
			// when at the max allowed, but it will just play the animation and not affect the player's max mana
			if (player.GetModPlayer<CharmStatPlayer>().slots[Power-1]) {
				// Returning null will make the item not be consumed
				return null;
			}
			// This field tracks how many of the example crystals have been consumed
			player.GetModPlayer<CharmStatPlayer>().AddSlot(Power - 1);

			return true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
    }
}
