using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ChaosStone.Content.Items.Weapons
{
    public class ReallyLongStick : ModItem
    {
        public override void SetStaticDefaults()
        {
            // Optional: Tooltip.SetDefault("A powerful melee weapon.");
        }

        public override void SetDefaults()
        {
            Item.damage = 9999999;
            Item.DamageType = DamageClass.Melee;
            Item.width = 200;
            Item.height = 200;
            Item.useTime = 100;
            Item.useAnimation = 100;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.buyPrice(silver: 1);
            Item.rare = ItemRarityID.Master;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }
    }
}