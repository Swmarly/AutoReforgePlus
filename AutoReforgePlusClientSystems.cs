using AutoReforgePlusClient.Gadgets;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace AutoReforgePlusClient;

internal class AutoReforgePlusClientSystems : ModSystem
{
    private UserInterface userInterface;
    private ReforgeMachineUI menu;
    private Point screenSize;
    private float uiScale;

    public override void Load() => userInterface = new UserInterface();

    internal void Open(NPC npc)
    {
        if (menu != null)
            return;

        Main.recBigList = false;
        Main.playerInventory = true;
        Main.hidePlayerCraftingMenu = true;
        menu = new ReforgeMachineUI(userInterface, npc);
        userInterface.SetState(menu);
    }

    private void Close()
    {
        if (menu == null)
            return;

        userInterface.SetState(null);
        menu = null;
    }

    public override void PreSaveAndQuit() => Close();

    public override void UpdateUI(GameTime gameTime)
    {
        if (menu == null)
            return;

        if (!menu.IsOpen)
        {
            Close();
            return;
        }

        userInterface.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (menu == null)
            return;

        int mouseTextIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (mouseTextIndex >= 0)
            layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer("Auto Reforge Plus: Reforge",
                DrawMenu, InterfaceScaleType.UI));
    }

    private bool DrawMenu()
    {
        if (menu?.IsOpen != true)
            return true;

        var size = new Point(Main.screenWidth, Main.screenHeight);
        if (screenSize != size || uiScale != Main.UIScale)
        {
            screenSize = size;
            uiScale = Main.UIScale;
            userInterface.Recalculate();
        }

        userInterface.Draw(Main.spriteBatch, Main._drawInterfaceGameTime);
        return true;
    }
}
