
// MAKE SURE TO CHANGE THE BOOL TO THE HASH SET SOMEHOW 



using HollowKnight.Common.Players;
using HollowKnight.Content.Items.Placeable;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class LongNail : ModItem
	{
		//this is a percent extra
		public static readonly float extraNailSize = 50f;

		// Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(extraNailSize);

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(gold: 1);
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<CharmStatPlayer>().extraSize += extraNailSize;
			player.GetModPlayer<CharmStatPlayer>().longNail = true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
            .AddIngredient(ModContent.ItemType<PaleOre>(), 3);
            recipe.AddIngredient(ItemID.JungleSpores, 5);
            recipe.AddTile(TileID.Solidifier);
            recipe.Register();
        }
    }
}