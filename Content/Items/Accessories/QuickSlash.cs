using HollowKnight.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class QuickSlash : ModItem
	{
		public static readonly float AttackSpeed = 0.35f;

		// Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(AttackSpeed);

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

			Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(gold: 4);
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetAttackSpeed<GenericDamageClass>() += AttackSpeed;
            player.GetModPlayer<CharmStatPlayer>().attackSpeedBonus = 15;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<FastSlash>(), 1);
            recipe.AddIngredient(ItemID.LightShard, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}