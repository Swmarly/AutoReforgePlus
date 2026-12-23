using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AutoReforgePlusClient;

class AutoReforgePlusClientGoblin : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        => entity.type == NPCID.GoblinTinkerer;

    public override bool PreChatButtonClicked(NPC npc, bool firstButton)
    {
        if (firstButton)
            return true;

        Main.npcChatText = "";
        ModContent.GetInstance<AutoReforgePlusClientSystems>().Open(npc);
        return !GetConfig().HideDefaultReforgeMenu;
    }
}
