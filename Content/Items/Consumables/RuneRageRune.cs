using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace HollowKnight.Content.Items.Consumables
{
    public class RuneRageRune : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 75);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.consumable = false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(Mod, "Name", "Rune Rage Rune") { OverrideColor = Color.OrangeRed });
            tooltips.Add(new TooltipLine(Mod, "Tooltip", "Use while carrying a Shaman Stone to bind the Rune Rage ability."));
        }

        public override bool? UseItem(Player player)
        {
            for (int i = 0; i < 58; i++)
            {
                if (player.inventory[i].ModItem is Content.Items.Accessories.ShamanStone stone)
                {
                    stone.BoundAbility = "Rune Rage";
                    Main.NewText("The Shaman Stone seethes with fiery rage.", Color.OrangeRed);
                    return true;
                }
            }

            Main.NewText("You must have a Shaman Stone in your inventory to bind this rune.", Color.Gray);
            return false;
        }
    }
}
