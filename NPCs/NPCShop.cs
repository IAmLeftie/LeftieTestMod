using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using LeftieTestMod.Items.Weapons;
using LeftieTestMod.Items.Ammo;

namespace LeftieTestMod.NPCs
{
    public class NPCShop : GlobalNPC
    {
        public override void ModifyShop(Terraria.ModLoader.NPCShop shop)
        {
            if (shop.NpcType == NPCID.GoblinTinkerer)
            {
                //Add the basic Potato Cannon to the shop
                shop.Add<PotatoCannon>().Add<Potato>();
                //items[items.Length-2].SetDefaults(ModContent.ItemType<PotatoCannon>());
                //nextSlot++;
                //As well as potatoes
                //items[items.Length-1].SetDefaults(ModContent.ItemType<Potato>());
            }

            if (shop.NpcType == NPCID.Cyborg)
            {
                //Add the Mortar Shell to the shop (We shouldnt need to add a condition for Plantera to be dead, because
                //the Cyborg only appears once Plantera is dead anyways)
                shop.Add<MortarShell>().Add<TankBuster>([Condition.TimeNight]);
                //items[items.Length].SetDefaults(ModContent.ItemType<MortarShell>());
                //nextSlot++;

                //Add the Tank Buster if it is currently nighttime
                //if (Main.dayTime == false)
                //{
                //    //items[items.Length-1].SetDefaults(ModContent.ItemType<TankBuster>());
                //    //nextSlot++;
                //}
            }
        }
    }
}
