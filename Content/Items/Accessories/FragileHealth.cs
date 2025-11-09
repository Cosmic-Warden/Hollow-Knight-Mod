using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class FragileHealth : ModItem
	{
		public static readonly int ExtraHealthPercent = 25;
        public static readonly int HealthRegen = -2;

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
            player.lifeRegen += HealthRegen;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Glass, 3);
            recipe.AddIngredient(ItemID.GlowingMushroom, 12);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}