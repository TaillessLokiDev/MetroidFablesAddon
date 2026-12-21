using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MetroidFablesAddon.Content.Armor.WulfrumSuitPrototype
{
    [AutoloadEquip(EquipType.Head)]
    public class WulfrumSuitPrototypeHelmet : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.rare = ItemRarityID.Blue;
            Item.defense = 2; 
        }
    }
}