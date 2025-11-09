using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class DeepFocus : ModItem
	{
		public static readonly int ExtraHealthPercent = 10;

		// Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ExtraHealthPercent);

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(gold: 3);
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.statLifeMax2 += (int)((player.statLifeMax2 * ExtraHealthPercent) / 100f);
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.TitaniumBar, 5);
            recipe.AddIngredient(ItemID.CrystalShard, 5);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}