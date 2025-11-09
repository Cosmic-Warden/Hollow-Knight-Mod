using HollowKnight.Content.Players;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace HollowKnight.Content.Items.Accessories
{
    // The Shaman Stone is an accessory that serves as a "binding focus"
    // for various magical abilities or skills. It initially provides no bonuses,
    // but other scripts or systems will allow abilities to be bound to it.
    public class ShamanStone : ModItem
    {
        // The key that determines which ability (if any) is bound to the stone
        public string BoundAbility = string.Empty;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;
            Item.accessory = true;

            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var shaman = player.GetModPlayer<ShamanPlayer>();
            if (BoundAbility == "Silk Spear")
            {
                shaman.hasSilkSpear = true;
            }
            else if (BoundAbility == "Rune Rage")
            {
                // player.GetModPlayer<YourPlayer>().RuneRageEnabled = true;
            }
            else if (BoundAbility == "Pale Nails")
            {
                // player.GetModPlayer<YourPlayer>().PaleNailsEnabled = true;
            }
            else if (BoundAbility == "Sharp Dart")
            {
                shaman.hasSharpDart = true;
            }
            else if (BoundAbility == "Thread Storm")
            {
                shaman.hasThreadStorm = true;
                // player.GetModPlayer<YourPlayer>().ThreadStormEnabled = true;
            }
        }

        // Right-click to “unbind” the current ability
        /*public override bool CanRightClick() => !string.IsNullOrEmpty(BoundAbility);

        public override void RightClick(Player player)
        {
            if (!string.IsNullOrEmpty(BoundAbility))
            {
                Main.NewText($"The Shaman Stone releases the {BoundAbility} binding.", Color.LightCyan);
                BoundAbility = string.Empty;
                UpdateTooltip();
            }
        }*/

        // Dynamically updates tooltip to reflect bound ability
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(Mod, "Tooltip", "An ancient stone that hums with dormant power.\n" +
                               "Use it to bind mystical 'silk skills'."));

            string bindingStatus = string.IsNullOrEmpty(BoundAbility)
                ? "Currently unbound."
                : $"Bound to: {BoundAbility}";

            tooltips.Add(new TooltipLine(Mod, "BoundStatus", bindingStatus)
            {
                OverrideColor = string.IsNullOrEmpty(BoundAbility) ? Color.Gray : Color.Cyan
            });
        }

        // For mod-saving functionality
        public override void SaveData(TagCompound tag)
        {
            if (!string.IsNullOrEmpty(BoundAbility))
                tag["BoundAbility"] = BoundAbility;
        }

        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("BoundAbility"))
                BoundAbility = tag.GetString("BoundAbility");
        }

        // Optional visual or crafting hooks
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FallenStar, 3)
                .AddIngredient(ItemID.Topaz)
                .AddTile(TileID.WorkBenches)
                .Register();
        }

        private void UpdateTooltip()
        {
            // Forces tooltip refresh on next frame
            if (Main.netMode != NetmodeID.Server)
                Item.SetNameOverride(DisplayName.ToString());
        }
    }
}
