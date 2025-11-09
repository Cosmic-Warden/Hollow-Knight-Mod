using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Placeable
{
	public class PaleOre : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
			ItemID.Sets.SortingPriorityMaterials[Item.type] = 58;

			// This ore can spawn in slime bodies like other pre-boss ores. (copper, tin, iron, etch)
			// It will drop in amount from 3 to 13.
			ItemID.Sets.OreDropsFromSlime[Type] = (3, 13);
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.PaleOre>());
			Item.width = 12;
			Item.height = 12;
			Item.value = 3000;
		}
        public override void AddRecipes()
        {
			CreateRecipe()
				.AddIngredient(ItemID.PlatinumOre, 3)
				.AddIngredient(ItemID.Obsidian)
				.Register();
        }
	}
}