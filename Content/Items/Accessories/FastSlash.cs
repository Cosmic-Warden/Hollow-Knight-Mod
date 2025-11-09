using HollowKnight.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class FastSlash : ModItem
	{
		public static readonly float AttackSpeed = 0.2f;

		// Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(AttackSpeed);

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

			Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(gold: 1, silver:50);
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetAttackSpeed<GenericDamageClass>() += AttackSpeed;
            player.GetModPlayer<CharmStatPlayer>().attackSpeedBonus = 10;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.IronBar, 7);
            recipe.AddIngredient(ItemID.AntlionMandible, 5);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();

            CreateRecipe()
            .AddIngredient(ItemID.LeadBar, 7)
            .AddIngredient(ItemID.AntlionMandible, 5)
            .AddTile(TileID.Anvils)
            .Register();
        }
    }
}