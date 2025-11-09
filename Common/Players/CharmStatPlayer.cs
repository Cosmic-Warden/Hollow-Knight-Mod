using HollowKnight.Content.Items.Accessories;
using System.Collections.Generic;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace HollowKnight.Common.Players
{
    public class CharmStatPlayer : ModPlayer
    {
        public float extraSize;
        public int attackSpeedBonus;
        public bool mark;
        public bool longNail;
        public bool[] slots = new bool[5];
        public HashSet<int> charms = [];

        public override void ResetEffects()
        {
            mark = false;
            longNail = false;
            extraSize = 0f;
            attackSpeedBonus = 0;
        }
        public void AddSlot(int power)
        {
            if(slots[power] == false)
            {
                slots[power] = true;
            }
        }
        public int NumSlots()
        {
            int num = 0;
            for(int i=0;i<slots.Length; i++)
            {
                if (slots[i])
                {
                    num++;
                }
            }
            return num;
        }

        public override void SaveData(TagCompound tag)
        {
            // save all charms for referencing
            tag["mark"] = ModContent.ItemType<MarkOfPride>();
            tag["longNail"] = ModContent.ItemType<LongNail>();

            tag["deepFocus"] = ModContent.ItemType<DeepFocus>();
            tag["quickFocus"] = ModContent.ItemType<QuickFocus>();
            tag["superFocus"] = ModContent.ItemType<SuperFocus>();
            tag["fHealth"] = ModContent.ItemType<FragileHealth>();
            tag["uHealth"] = ModContent.ItemType<UnbreakableHealth>();

            tag["fastSlash"] = ModContent.ItemType<FastSlash>();
            tag["quickSlash"] = ModContent.ItemType<QuickSlash>();
            tag["sprint"] = ModContent.ItemType<SprintMaster>();
            tag["dash"] = ModContent.ItemType<DashMaster>();
            tag["speed"] = ModContent.ItemType<SpeedMaster>();

            tag["fStrength"] = ModContent.ItemType<FragileStrength>();
            tag["uStrength"] = ModContent.ItemType<UnbreakableStrength>();
            tag["heavyBlow"] = ModContent.ItemType<HeavyBlow>();

            tag["shaman"] = ModContent.ItemType<ShamanStone>();


            // save number of charm slots gained
            for (int i = 0; i < slots.Length; i++)
            {
                tag["slot" + i] = slots[i];
            }
        }

        public override void LoadData(TagCompound tag)
        {
            // load all the charms currently added into the mod
            charms.Add(tag.GetInt("mark"));
            charms.Add(tag.GetInt("longNail"));

            charms.Add(tag.GetInt("deepFocus"));
            charms.Add(tag.GetInt("quickFocus"));
            charms.Add(tag.GetInt("superFocus"));
            charms.Add(tag.GetInt("fHealth"));
            charms.Add(tag.GetInt("uHealth"));

            charms.Add(tag.GetInt("fastSlash"));
            charms.Add(tag.GetInt("quickSlash"));
            charms.Add(tag.GetInt("sprint"));
            charms.Add(tag.GetInt("dash"));
            charms.Add(tag.GetInt("speed"));

            charms.Add(tag.GetInt("fStrength"));
            charms.Add(tag.GetInt("uStrength"));
            charms.Add(tag.GetInt("heavyBlow"));

            charms.Add(tag.GetInt("shaman"));

            // load number of charm slots gained
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = tag.GetBool("slot" + i);
            }
        }
    }
}