using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using LeftieTestMod.Items.Accessories;
using LeftieTestMod.Items.Weapons;
using LeftieTestMod.Conditions;

namespace LeftieTestMod.NPCs
{
    internal class NPCLoot : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, Terraria.ModLoader.NPCLoot npcLoot)
        {
            //Pirate Invasion Enemies
            if (npc.type == NPCID.PirateCaptain || npc.type == NPCID.PirateCorsair || npc.type == NPCID.Parrot
                || npc.type == NPCID.PirateCrossbower || npc.type == NPCID.PirateDeadeye || npc.type == NPCID.PirateDeckhand
                || npc.type == NPCID.PirateGhost)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BlackPowderAccessory>(), 200));
            }

            if (npc.type == NPCID.PirateShip)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LooseCannon>(), 10));
            }

            //Hallowed Enemies
            if (npc.type == NPCID.Pixie || npc.type == NPCID.Unicorn || npc.type == NPCID.RainbowSlime
                || npc.type == NPCID.Gastropod || npc.type == NPCID.LightMummy || npc.type == NPCID.IlluminantSlime
                || npc.type == NPCID.IlluminantBat || npc.type == NPCID.ChaosElemental || npc.type == NPCID.PigronHallow
                || npc.type == NPCID.EnchantedSword || npc.type == NPCID.DesertGhoulHallow)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MagicPouchAccessory>(), 100));
            }

            //Underworld Enemies
            if (npc.type == NPCID.Hellbat || npc.type == NPCID.LavaSlime || npc.type == NPCID.FireImp
                || npc.type == NPCID.Demon || npc.type == NPCID.VoodooDemon || npc.type == NPCID.BoneSerpentHead
                || npc.type == NPCID.Lavabat || npc.type == NPCID.RedDevil)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AnnihilatorRoundsAccessory>(), 100));
            }

            //Plantera
            if (npc.type == NPCID.Plantera)
            {
                IItemDropRule boomestStickDropRule = new LeadingConditionRule(new SimpleDropCondition());

                boomestStickDropRule.OnSuccess(new CommonDrop(ModContent.ItemType<BoomestStick>(),
                    chanceNumerator: 3, chanceDenominator: 20));
                npcLoot.Add(boomestStickDropRule);
            }

            //Martian Saucer
            if (npc.type == NPCID.MartianSaucerCore)
            {
                IItemDropRule subspaceEjectorDropRule = new LeadingConditionRule(new SimpleDropCondition());

                subspaceEjectorDropRule.OnSuccess(new CommonDrop(ModContent.ItemType<SubspaceEjector>(),
                    chanceNumerator: 167, chanceDenominator: 1000));
                npcLoot.Add(subspaceEjectorDropRule);
            }

            //Moon Lord
            if (npc.type == NPCID.MoonLordCore)
            {
                IItemDropRule yeetCannonDropRule = new LeadingConditionRule(new SimpleDropCondition());

                yeetCannonDropRule.OnSuccess(new CommonDrop(ModContent.ItemType<YeetCannon>(),
                    chanceNumerator: 111, chanceDenominator: 1000));
                npcLoot.Add(yeetCannonDropRule);
            }
        }
    }
}
