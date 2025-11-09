using HollowKnight.Content.Items.Accessories;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Common.Players
{

    public class CharmSlot : ModAccessorySlot
    {
        public override bool DrawDyeSlot => false;
        public override bool DrawVanitySlot => false;

        public override string FunctionalBackgroundTexture => "Terraria/Images/Inventory_Back13";

        public override string FunctionalTexture => "HollowKnight/Content/Items/Consumables/CharmNotch";
        public static LocalizedText CharmText { get; private set; }
        public static LocalizedText CharmDyeText { get; private set; }

        public override void SetupContent()
        {
            CharmText = Mod.GetLocalization($"{nameof(CharmSlot)}.Charm");
            CharmDyeText = Mod.GetLocalization($"{nameof(CharmSlot)}.CharmDye");
        }

        public override bool CanAcceptItem(Item item, AccessorySlotType context)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if ithe loaded charms tag list contains type listed in CharmStatPlayer.cs, then can go in slot
                return true;

            return false; // Otherwise nothing in slot
        }

        // Designates our slot to be a priority for putting charms in to. NOTE: use ItemLoader.CanEquipAccessory if aiming for restricting other slots from having wings!
        public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then prioritized
                return true;

            return false;
        }

        public override bool IsEnabled()
        {
            if (Player.GetModPlayer<CharmStatPlayer>().NumSlots() > 0)
                return true; // Then can use Slot

            return false; // Can't use slot
        }

        // Can be used to modify stuff while the Mouse is hovering over the slot.
        public override void OnMouseHover(AccessorySlotType context)
        {
            // We will modify the hover text while an item is not in the slot, so that it says "Wings".
            switch (context)
            {
                case AccessorySlotType.FunctionalSlot:
                    // Main.hoverItemName = CharmText.Value;
                    Main.hoverItemName = "Charm";
                    break;
            }
        }
    }
    public class CharmSlot2 : ModAccessorySlot
    {
        public override bool DrawDyeSlot => false;
        public override bool DrawVanitySlot => false;

        public override string FunctionalBackgroundTexture => "Terraria/Images/Inventory_Back13";

        public override string FunctionalTexture => "HollowKnight/Content/Items/Consumables/CharmNotch";
        public static LocalizedText CharmText { get; private set; }
        public static LocalizedText CharmDyeText { get; private set; }

        public override void SetupContent()
        {
            CharmText = Mod.GetLocalization($"{nameof(CharmSlot)}.Charm");
            CharmDyeText = Mod.GetLocalization($"{nameof(CharmSlot)}.CharmDye");
        }

        public override bool CanAcceptItem(Item item, AccessorySlotType context)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then can go in slot
                return true;

            return false; // Otherwise nothing in slot
        }

        // Designates our slot to be a priority for putting charms in to. NOTE: use ItemLoader.CanEquipAccessory if aiming for restricting other slots from having wings!
        public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then prioritized
                return true;

            return false;
        }

        public override bool IsEnabled()
        {
            if (Player.GetModPlayer<CharmStatPlayer>().NumSlots() > 1)
                return true; // Then can use Slot

            return false; // Can't use slot
        }

        // Can be used to modify stuff while the Mouse is hovering over the slot.
        public override void OnMouseHover(AccessorySlotType context)
        {
            // We will modify the hover text while an item is not in the slot, so that it says "Wings".
            switch (context)
            {
                case AccessorySlotType.FunctionalSlot:
                    // Main.hoverItemName = CharmText.Value;
                    Main.hoverItemName = "Charm";
                    break;
            }
        }
    }
    public class CharmSlot3 : ModAccessorySlot
    {
        public override bool DrawDyeSlot => false;
        public override bool DrawVanitySlot => false;

        public override string FunctionalBackgroundTexture => "Terraria/Images/Inventory_Back13";

        public override string FunctionalTexture => "HollowKnight/Content/Items/Consumables/CharmNotch";
        public static LocalizedText CharmText { get; private set; }
        public static LocalizedText CharmDyeText { get; private set; }

        public override void SetupContent()
        {
            CharmText = Mod.GetLocalization($"{nameof(CharmSlot)}.Charm");
            CharmDyeText = Mod.GetLocalization($"{nameof(CharmSlot)}.CharmDye");
        }

        public override bool CanAcceptItem(Item item, AccessorySlotType context)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then can go in slot
                return true;

            return false; // Otherwise nothing in slot
        }

        // Designates our slot to be a priority for putting charms in to. NOTE: use ItemLoader.CanEquipAccessory if aiming for restricting other slots from having wings!
        public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then prioritized
                return true;

            return false;
        }

        public override bool IsEnabled()
        {
            if (Player.GetModPlayer<CharmStatPlayer>().NumSlots() > 2)
                return true; // Then can use Slot

            return false; // Can't use slot
        }

        // Can be used to modify stuff while the Mouse is hovering over the slot.
        public override void OnMouseHover(AccessorySlotType context)
        {
            // We will modify the hover text while an item is not in the slot, so that it says "Wings".
            switch (context)
            {
                case AccessorySlotType.FunctionalSlot:
                    // Main.hoverItemName = CharmText.Value;
                    Main.hoverItemName = "Charm";
                    break;
            }
        }
    }
    public class CharmSlot4 : ModAccessorySlot
    {
        public override bool DrawDyeSlot => false;
        public override bool DrawVanitySlot => false;

        public override string FunctionalBackgroundTexture => "Terraria/Images/Inventory_Back13";

        public override string FunctionalTexture => "HollowKnight/Content/Items/Consumables/CharmNotch";
        public static LocalizedText CharmText { get; private set; }
        public static LocalizedText CharmDyeText { get; private set; }

        public override void SetupContent()
        {
            CharmText = Mod.GetLocalization($"{nameof(CharmSlot)}.Charm");
            CharmDyeText = Mod.GetLocalization($"{nameof(CharmSlot)}.CharmDye");
        }

        public override bool CanAcceptItem(Item item, AccessorySlotType context)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then can go in slot
                return true;

            return false; // Otherwise nothing in slot
        }

        // Designates our slot to be a priority for putting charms in to. NOTE: use ItemLoader.CanEquipAccessory if aiming for restricting other slots from having wings!
        public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then prioritized
                return true;

            return false;
        }

        public override bool IsEnabled()
        {
            if (Player.GetModPlayer<CharmStatPlayer>().NumSlots() > 3)
                return true; // Then can use Slot

            return false; // Can't use slot
        }

        // Can be used to modify stuff while the Mouse is hovering over the slot.
        public override void OnMouseHover(AccessorySlotType context)
        {
            // We will modify the hover text while an item is not in the slot, so that it says "Wings".
            switch (context)
            {
                case AccessorySlotType.FunctionalSlot:
                    // Main.hoverItemName = CharmText.Value;
                    Main.hoverItemName = "Charm";
                    break;
            }
        }
    }
    public class CharmSlot5 : ModAccessorySlot
    {
        public override bool DrawDyeSlot => false;
        public override bool DrawVanitySlot => false;

        public override string FunctionalBackgroundTexture => "Terraria/Images/Inventory_Back13";

        public override string FunctionalTexture => "HollowKnight/Content/Items/Consumables/CharmNotch";
        public static LocalizedText CharmText { get; private set; }
        public static LocalizedText CharmDyeText { get; private set; }

        public override void SetupContent()
        {
            CharmText = Mod.GetLocalization($"{nameof(CharmSlot)}.Charm");
            CharmDyeText = Mod.GetLocalization($"{nameof(CharmSlot)}.CharmDye");
        }

        public override bool CanAcceptItem(Item item, AccessorySlotType context)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then can go in slot
                return true;

            return false; // Otherwise nothing in slot
        }

        // Designates our slot to be a priority for putting charms in to. NOTE: use ItemLoader.CanEquipAccessory if aiming for restricting other slots from having wings!
        public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
        {
            if (Player.GetModPlayer<CharmStatPlayer>().charms.Contains(item.type)) // if is charm, then prioritized
                return true;

            return false;
        }

        public override bool IsEnabled()
        {
            if (Player.GetModPlayer<CharmStatPlayer>().NumSlots() > 4)
                return true; // Then can use Slot

            return false; // Can't use slot
        }

        // Can be used to modify stuff while the Mouse is hovering over the slot.
        public override void OnMouseHover(AccessorySlotType context)
        {
            // We will modify the hover text while an item is not in the slot, so that it says "Wings".
            switch (context)
            {
                case AccessorySlotType.FunctionalSlot:
                    // Main.hoverItemName = CharmText.Value;
                    Main.hoverItemName = "Charm";
                    break;
            }
        }
    }
}
