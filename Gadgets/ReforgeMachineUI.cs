using AutoReforgePlusClient;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace AutoReforgePlusClient.Gadgets;

internal class ReforgeMachineUI : UIState
{
    internal UIPanel reforgePanel;
    internal UIFancyButton lockButton;
    internal UIItemSlot reforgeSlot;
    internal UIFancyButton reforgeButton;
    internal UIPanel reforgeListPanel;
    internal UIList reforgeList;
    internal UIMoneyPanel moneyPanel;
    private readonly UserInterface userInterface;
    private readonly NPC goblin;
    private readonly HashSet<int> selectedPrefixes = new();
    private readonly List<UIReforgeLabel> modifiers = new();
    private readonly Config config = GetConfig();
    private UISearchBar search;
    private UIPanel searchPanel;
    private string query = "";
    private GameCulture culture;
    private int reforgePrice;
    private bool autoReforge;
    private bool rollRequested;
    private double tickCounter;
    private double soundTimer;

    internal ReforgeMachineUI(UserInterface userInterface, NPC goblin)
    {
        this.userInterface = userInterface;
        this.goblin = goblin;
    }

    internal bool IsOpen => !Main.gameMenu && !Main.ingameOptionsWindow && !Main.InGameUI.IsVisible &&
        Main.playerInventory && !Main.recBigList &&
        !Main.LocalPlayer.dead && Main.LocalPlayer.talkNPC == goblin.whoAmI &&
        goblin.active && goblin.type == NPCID.GoblinTinkerer &&
        Main.LocalPlayer.chest == -1 && Main.npcShop == 0 && !Main.InGuideCraftMenu;

    public override void OnInitialize()
    {
        reforgePanel = new UIReforgePanel(() => reforgeSlot.item, () => reforgePrice);
        reforgePanel.SetPadding(4);
        reforgePanel.Left.Set(config.UIPosition.X, 0);
        reforgePanel.Top.Set(config.UIPosition.Y, 0);


        var state = config.Lock ? "Lock" : "Unlock";
        lockButton = new UIFancyButton(GetTexture($"Button{state}"));
        lockButton.Left.Set(-24, 1);
        lockButton.Top.Set(1, 0);
        lockButton.HoverText = GetText($"ReforgeUI.{state}.Tooltip");
        lockButton.OnLeftMouseDown += OnLockButtonClick;
        reforgePanel.Append(lockButton);

        reforgeSlot = new UIItemSlot(0.85f);
        reforgeSlot.Left.Set(12, 0);
        reforgeSlot.Top.Set(12, 0);
        reforgeSlot.CanClick += () => Main.mouseItem.type == ItemID.None || Main.mouseItem.Prefix(-3);
        reforgeSlot.OnLeftMouseDown += (a, b) => OnItemChanged();
        reforgePanel.Append(reforgeSlot);

        moneyPanel = new UIMoneyPanel();
        moneyPanel.Left.Set(170, 0);
        moneyPanel.Top.Set(48, 0);
        moneyPanel.BackgroundColor = Color.Transparent;
        moneyPanel.BorderColor = Color.Transparent;
        moneyPanel.Visible = false;
        reforgePanel.Append(moneyPanel);

        reforgeButton = new UIFancyButton(TextureAssets.Reforge[0], TextureAssets.Reforge[1]);
        reforgeButton.Left.Set(64, 0);
        reforgeButton.Top.Set(20, 0);

        reforgeButton.OnLeftMouseDown += OnReforgeButtonClick;
        reforgeButton.HoverText = Language.GetTextValue("LegacyInterface.19");
        reforgePanel.Append(reforgeButton);

        searchPanel = new UIPanel();
        searchPanel.SetPadding(0);
        searchPanel.Left.Set(12, 0);
        searchPanel.Top.Set(80, 0);
        searchPanel.Width.Set(-24, 1);
        searchPanel.Height.Set(30, 0);
        searchPanel.BackgroundColor = new Color(29, 42, 75);
        search = new UISearchBar(Language.GetText("Mods.AutoReforgePlusClient.ReforgeUI.Search"), 0.85f);
        search.Width.Set(0, 1);
        search.Height.Set(0, 1);
        search.OnContentsChanged += text =>
        {
            string filter = text?.Trim() ?? "";
            if (query == filter)
                return;

            query = filter;
            FilterModifiers();
        };
        search.OnLeftMouseDown += (evt, _) =>
        {
            if (!search.IsWritingText && !PlayerInput.UsingGamepad)
                search.ToggleTakingText();
        };
        search.OnRightMouseDown += (evt, _) => search.SetContents("");
        searchPanel.Append(search);
        reforgePanel.Append(searchPanel);
        search.SetContents("", forced: true);
        culture = Language.ActiveCulture;

        reforgeListPanel = new UIPanel();
        reforgeListPanel.SetPadding(6);
        reforgeListPanel.Left.Set(12, 0);
        reforgeListPanel.Top.Set(116, 0);
        reforgeListPanel.Width.Set(-24, 1);
        reforgeListPanel.Height.Set(-118, 1);
        reforgeListPanel.BackgroundColor = Color.CadetBlue;
        reforgePanel.Append(reforgeListPanel);

        reforgeList = new UIList();
        reforgeList.Width.Set(-24, 1);
        reforgeList.Height.Set(0, 1);
        reforgeList.ListPadding = 2;
        reforgeListPanel.Append(reforgeList);

        var reforgeListScrollbar = new FixedUIScrollbar(userInterface);
        reforgeListScrollbar.SetView(100f, 1000f);
        reforgeListScrollbar.Left.Set(-20, 1f);
        reforgeListScrollbar.Top.Set(4, 0);
        reforgeListScrollbar.Height.Set(-8, 1f);
        reforgeListPanel.Append(reforgeListScrollbar);
        reforgeList.SetScrollbar(reforgeListScrollbar);
        Append(reforgePanel);
    }

    public override void OnDeactivate()
    {
        BlurSearch();
        Stop();
        if (reforgeSlot.item.IsAir)
            return;

        Player player = Main.LocalPlayer;
        Item item = reforgeSlot.item;
        item.Center = player.Center;
        Item remaining = player.GetItem(player.whoAmI, item, GetItemSettings.GetItemInDropItemCheck);
        if (!remaining.IsAir)
            player.TryDroppingSingleItem(new EntitySource_OverfullInventory(player), remaining);

        reforgeSlot.item = new Item();
    }

    public override void Update(GameTime gameTime)
    {
        if (!Main.hasFocus || Main.drawingPlayerChat || Main.editChest || Main.editSign ||
            PlayerInput.UsingGamepad || (Main.mouseLeft &&
                !searchPanel.ContainsPoint(Main.MouseScreen)))
            BlurSearch();

        if (culture != Language.ActiveCulture)
        {
            culture = Language.ActiveCulture;
            search.SetContents(query, forced: true);
            RebuildModifiers();
        }

        base.Update(gameTime);

        Item item = reforgeSlot.item;
        Player player = Main.LocalPlayer;
        reforgePrice = item.ReforgePrice(player);
        if (!IsOpen || !Main.hasFocus || item.IsAir || selectedPrefixes.Contains(item.prefix))
        {
            Stop();
            return;
        }

        if (!autoReforge && !rollRequested)
            return;

        double elapsed = gameTime.ElapsedGameTime.TotalMilliseconds;
        double interval = 1000d / Math.Clamp(config.ReforgePerSec, 1, 100);
        tickCounter += Math.Min(elapsed, 1000d / 60);
        soundTimer += elapsed;
        if (autoReforge)
            reforgeButton.Rotation += (float)(elapsed * 0.01);

        while (rollRequested || (autoReforge && tickCounter >= interval))
        {
            rollRequested = false;
            tickCounter -= interval;
            int type = item.type;
            int stack = item.stack;
            ReforgeResult result = GadgetMethods.TryReforge(
                ref reforgeSlot.item, player, moneyPanel.GetMoneyValue(), soundTimer < 200);
            if (result == ReforgeResult.Blocked && autoReforge)
            {
                // Reforge hooks can veto temporarily, such as during a cooldown.
                tickCounter = Math.Min(0, interval - 100);
                break;
            }

            if (result != ReforgeResult.Rolled)
            {
                Stop();
                break;
            }

            if (soundTimer >= 200)
                soundTimer = 0;

            item = reforgeSlot.item;
            if (item.type != type || item.stack != stack)
            {
                OnItemChanged();
                break;
            }

            if (!IsOpen || item.IsAir || selectedPrefixes.Contains(item.prefix))
                Stop();
        }
    }

    private void BlurSearch()
    {
        if (!search.IsWritingText)
            return;

        search.ToggleTakingText();
        if (ReferenceEquals(Main.CurrentInputTextTakerOverride, search))
            Main.CurrentInputTextTakerOverride = null;
    }

    private void Stop()
    {
        autoReforge = false;
        rollRequested = false;
        tickCounter = 0;
        soundTimer = 200;
        reforgeButton.Rotation = 0;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        Main.hidePlayerCraftingMenu = true;
        if (reforgePanel.ContainsPoint(Main.MouseScreen))
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("Auto Reforge Plus");
            Main.HoverItem.TurnToAir();
            Main.hoverItemName = "";
        }
        reforgeButton.Visible = !reforgeSlot.item.IsAir;
        moneyPanel.Visible = !reforgeSlot.item.IsAir;
    }

    private void OnLockButtonClick(UIMouseEvent evt, UIElement listeningElement)
    {
        config.Lock = !config.Lock;
        var newState = config.Lock ? "Lock" : "Unlock";
        lockButton.SetImage(GetTexture($"Button{newState}"));
        lockButton.HoverText = GetText($"ReforgeUI.{newState}.Tooltip");
        SaveConfig();
    }

    private void OnReforgeButtonClick(UIMouseEvent evt, UIElement listeningElement)
    {
        if (autoReforge)
        {
            Stop();
            return;
        }

        autoReforge = selectedPrefixes.Count > 0;
        rollRequested = !autoReforge;
        soundTimer = 200;
    }

    private void OnItemChanged()
    {
        Stop();
        selectedPrefixes.Clear();
        RebuildModifiers();
    }

    private void RebuildModifiers()
    {
        modifiers.Clear();
        if (!reforgeSlot.item.IsAir)
        {
            Item baseline = reforgeSlot.item.Clone();
            baseline.ResetPrefix();
            var candidates = ModContent.GetInstance<ReforgePools>().GetCandidates(baseline);
            foreach (int prefix in candidates.Distinct())
            {
                if (prefix <= 0 || prefix >= PrefixLoader.PrefixCount || !baseline.CanApplyPrefix(prefix))
                    continue;
                Item preview = baseline.Clone();
                preview.Prefix(prefix);

                var label = new UIReforgeLabel(prefix, preview) { selected = selectedPrefixes.Contains(prefix) };
                if (label.Text.Length == 0)
                    continue;

                label.SetPadding(10);
                label.OnLeftMouseDown += ChooseReforge;
                modifiers.Add(label);
            }
        }

        FilterModifiers();
    }

    private void FilterModifiers()
    {
        reforgeList.Clear();
        if (query.Length == 0)
            reforgeList.AddRange(modifiers);
        else
            reforgeList.AddRange(modifiers.Where(label => culture.CultureInfo.CompareInfo.IndexOf(
                label.Text, query, CompareOptions.IgnoreCase) >= 0));
        reforgeList.ViewPosition = 0;
    }

    private void ChooseReforge(UIMouseEvent evt, UIElement listeningElement)
    {
        Stop();
        var label = (UIReforgeLabel)listeningElement;
        label.selected = selectedPrefixes.Add(label.PrefixId);
        if (!label.selected)
            selectedPrefixes.Remove(label.PrefixId);

        reforgeList.UpdateOrder();
        SoundEngine.PlaySound(SoundID.MenuTick);
    }
}
