using HollowKnight.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class MarkOfPride : ModItem
	{
		//this is a percent extra
		public static readonly float extraNailSize = 100f;

		// Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(extraNailSize);

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

			Item.rare = ItemRarityID.Green;
			Item.value = Item.buyPrice(gold: 7);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<CharmStatPlayer>().extraSize += extraNailSize;
			player.GetModPlayer<CharmStatPlayer>().mark = true;
        }
		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ModContent.ItemType<LongNail>(), 1);
			recipe.AddIngredient(ItemID.SoulofNight, 5);
			recipe.AddIngredient(ItemID.SoulofLight, 5);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}