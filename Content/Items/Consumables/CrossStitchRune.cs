using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace HollowKnight.Content.Items.Consumables
{
    public class CrossStitchRune : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.consumable = false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(Mod, "Name", "Cross Stitch Rune") { OverrideColor = Color.LightSkyBlue });
            tooltips.Add(new TooltipLine(Mod, "Tooltip", "Use while carrying a Shaman Stone to bind the Cross Stitch ability."));
        }

        public override bool? UseItem(Player player)
        {
            for (int i = 0; i < 58; i++)
            {
                if (player.inventory[i].ModItem is Content.Items.Accessories.ShamanStone stone)
                {
                    stone.BoundAbility = "Cross Stitch";
                    Main.NewText("The Shaman Stone gains a retaliatory energy.", Color.MediumPurple);
                    return true;
                }
            }

            Main.NewText("You must have a Shaman Stone in your inventory to bind this rune.", Color.Gray);
            return false;
        }
    }
}
