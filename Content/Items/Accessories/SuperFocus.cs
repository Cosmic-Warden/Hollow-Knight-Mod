using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class SuperFocus : ModItem
	{
		public static readonly int ExtraHealthPercent = 15;
        public static readonly int HealthRegen = 6;

        // Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ExtraHealthPercent);

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

            Item.rare = ItemRarityID.Pink;
            Item.value = Item.buyPrice(gold: 14);
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.statLifeMax2 += (int)((player.statLifeMax2 * ExtraHealthPercent) / 100f);
            player.lifeRegen += HealthRegen;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<DeepFocus>(), 1);
            recipe.AddIngredient(ModContent.ItemType<QuickFocus>(), 1);
            recipe.AddIngredient(ItemID.HallowedBar, 5);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}