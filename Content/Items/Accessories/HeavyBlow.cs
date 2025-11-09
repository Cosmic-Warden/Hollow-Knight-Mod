using HollowKnight.Common.Players;
using HollowKnight.Content.DamageClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HollowKnight.Content.Items.Accessories
{
	public class HeavyBlow : ModItem
	{
		// By declaring these here, changing the values will alter the effect, and the tooltip
		public static readonly int AdditiveDamageBonus = 15;
		public static readonly int BaseDamageBonus = 35;
		public static readonly int PaleCritBonus = 20;
        public static readonly float AttackSpeed = 0.4f;

        // Insert the modifier values into the tooltip localization. More info on this approach can be found on the wiki: https://github.com/tModLoader/tModLoader/wiki/Localization#binding-values-to-localizations

        public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.accessory = true;

            Item.rare = ItemRarityID.Pink;
            Item.value = Item.buyPrice(gold: 18);
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			// GetDamage returns a reference to the specified damage class' damage StatModifier.
			// Since it doesn't return a value, but a reference to it, you can freely modify it with mathematics operators (+, -, *, /, etc.).
			// StatModifier is a structure that separately holds float additive and multiplicative modifiers, as well as base damage and flat damage.
			// When StatModifier is applied to a value, its additive modifiers are applied before multiplicative ones.
			// Base damage is added directly to the weapon's base damage and is affected by damage bonuses, while flat damage is applied after all other calculations.
			// In this case, we're doing a number of things:
			// - Adding 25% damage, additively. This is the typical "X% damage increase" that accessories use, use this one.
			// - Adding 12% damage, multiplicatively. This effect is almost never used in Terraria, typically you want to use the additive multiplier above. It is extremely hard to correctly balance the game with multiplicative bonuses.
			// - Adding 4 base damage.
			// - Adding 5 flat damage.
			// Since we're using DamageClass.Generic, these bonuses apply to ALL damage the player deals.
			player.GetDamage(DamageClass.Generic) += AdditiveDamageBonus / 100f;
			player.GetDamage(ModContent.GetInstance<PaleDamage>()).Base += BaseDamageBonus;

			// GetCrit, similarly to GetDamage, returns a reference to the specified damage class' crit chance.
			// In this case, we're adding 10% crit chance, but only for the melee DamageClass (as such, only melee weapons will receive this bonus).
			// NOTE: Once all crit calculations are complete, a weapon or class' total crit chance is typically cast to an int. Plan accordingly.
			player.GetCritChance(ModContent.GetInstance<PaleDamage>()) += PaleCritBonus;

            player.GetAttackSpeed<GenericDamageClass>() += AttackSpeed;
            player.GetModPlayer<CharmStatPlayer>().attackSpeedBonus = 15;
        }
        public override void AddRecipes()
        {
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnbreakableStrength>())
				.AddIngredient(ModContent.ItemType<QuickSlash>())
				.AddIngredient(ItemID.LunarBar)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

}