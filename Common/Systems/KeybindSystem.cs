using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework.Input;

namespace HollowKnight.Common.Systems
{
    public class KeybindSystem : ModSystem
    {
        public static ModKeybind UseShamanAbilityKey;

        public override void Load()
        {
            UseShamanAbilityKey = KeybindLoader.RegisterKeybind(Mod, "Use Shaman Ability", Keys.Q);
        }

        public override void Unload()
        {
            UseShamanAbilityKey = null;
        }
    }
}
