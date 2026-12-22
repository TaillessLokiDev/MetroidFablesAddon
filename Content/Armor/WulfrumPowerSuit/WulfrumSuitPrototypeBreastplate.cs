using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityFables.Content.Items.Wulfrum;
using MetroidMod.Content.Items.Miscellaneous;

namespace MetroidFablesAddon.Content.Armor.WulfrumSuitPrototype
{
    [AutoloadEquip(EquipType.Body)]
    public class WulfrumSuitPrototypeBreastplate : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 22;
            Item.rare = ItemRarityID.Blue;
            Item.defense = 2; 
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ModContent.ItemType<WulfrumMetalScrap>(), 12)
            .AddIngredient(ModContent.ItemType<EnergyCore>())
            .AddIngredient(ModContent.ItemType<EnergyShard>(), 6)
            .AddTile(TileID.Anvils)
            .Register();
        }
    }
}