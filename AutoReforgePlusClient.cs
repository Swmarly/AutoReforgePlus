using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace AutoReforgePlusClient;

public class AutoReforgePlusClient : Mod
{
    public override object Call(params object[] args)
    {
        if (args is ["RegisterReforgePool", Func<Item, IEnumerable<int>> provider])
        {
            ModContent.GetInstance<ReforgePools>().Register(provider);
            return true;
        }

        return base.Call(args);
    }
}
