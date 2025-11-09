using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HollowKnight.Content.NPCs.Shaman
{
    [AutoloadHead]
    public class ShamanNPC : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.Wizard];
            NPCID.Sets.ActsLikeTownNPC[NPC.type] = true;
            NPCID.Sets.ExtraFramesCount[NPC.type] = 9;
            NPCID.Sets.AttackFrameCount[NPC.type] = 4;
            NPCID.Sets.HatOffsetY[NPC.type] = 4;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = 7;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Wizard;
        }

        public override string GetChat()
        {
            int choice = Main.rand.Next(4);
            return choice switch
            {
                0 => "The spirits whisper of great power within you.",
                1 => "Bind your will, and the world will obey.",
                2 => "Not all power is found in weapons, traveler.",
                3 => "Heya pal, you want some bologna?",
                _ => "The stones hum with forgotten magic tonight..."
            };
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("LegacyInterface.28"); // "Shop"
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                shopName = "Shop";
        }

        public override void AddShops()
        {
            var shop = new NPCShop(Type, "Shop");

            // Always available
            shop.Add<Content.Items.Consumables.SilkSpearRune>();

            // After defeating Eye of Cthulhu
            shop.Add<Content.Items.Consumables.RuneRageRune>(Condition.DownedEyeOfCthulhu);

            // After defeating Eater of Worlds / Brain of Cthulhu
            shop.Add<Content.Items.Consumables.PaleNailsRune>(Condition.DownedBrainOfCthulhu);
            shop.Add<Content.Items.Consumables.PaleNailsRune>(Condition.DownedEaterOfWorlds);

            // After defeating Skeletron
            shop.Add<Content.Items.Consumables.SharpDartRune>(Condition.Hardmode);

            // After defeating Wall of Flesh
            shop.Add<Content.Items.Consumables.ThreadStormRune>(Condition.DownedSkeletron);

            // After defeating Mechs
            shop.Add<Content.Items.Consumables.CrossStitchRune>(Condition.DownedMechBossAll);

            shop.Register();
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement("Shell creature, worshipper of void and vendor of spells and skills.")
            });
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            return true;
        }

        public override ITownNPCProfile TownNPCProfile()
        {
            return new ShamanProfile();
        }

        private class ShamanProfile : ITownNPCProfile
        {
            public int RollVariation() => 0;
            public string GetNameForVariant(NPC npc) => "Shaman";
            public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
                => ModContent.Request<Texture2D>("HollowKnight/Content/NPCs/Shaman/ShamanNPC");
            public int GetHeadTextureIndex(NPC npc)
                => ModContent.GetModHeadSlot("HollowKnight/Content/NPCs/Shaman/ShamanNPC_Head");
        }
    }
}
