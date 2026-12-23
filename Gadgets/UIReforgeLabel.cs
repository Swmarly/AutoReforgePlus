using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace AutoReforgePlusClient.Gadgets;

internal class UIReforgeLabel : UILeftAlignedLabel
{
    internal bool selected;
    private readonly Item shownItem;
    internal int PrefixId { get; }

    private static Dictionary<int, Color> rarityColors = new Dictionary<int, Color>()
    {
        [-11] = Colors.RarityAmber,
        [-1] = Colors.RarityTrash,
        [0] = Colors.RarityNormal,
        [1] = Colors.RarityBlue,
        [2] = Colors.RarityGreen,
        [3] = Colors.RarityOrange,
        [4] = Colors.RarityRed,
        [5] = Colors.RarityPink,
        [6] = Colors.RarityPurple,
        [7] = Colors.RarityLime,
        [8] = Colors.RarityYellow,
        [9] = Colors.RarityCyan,
        [10] = new Color(255, 40, 100),
        [11] = new Color(180, 40, 255)
    };

    public UIReforgeLabel(int prefixId, Item shownItem) : base(Lang.prefix[prefixId].Value, Color.White)
    {
        this.shownItem = shownItem;
        PrefixId = prefixId;

        if (Text.StartsWith("("))
        {
            Text = Text.Split('(', ')')[1];
        }
    }

    public override int CompareTo(object obj)
    {
        UIReforgeLabel other = obj as UIReforgeLabel;
        int diffSelected = -selected.CompareTo(other.selected);
        int diffValue = -shownItem.value.CompareTo(other.shownItem.value);
        return diffSelected != 0 ? diffSelected :
            diffValue != 0 ? diffValue : PrefixId.CompareTo(other.PrefixId);
    }

    public override void MouseOver(UIMouseEvent evt)
    {
        Main.HoverItem = shownItem.Clone();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        BackgroundColor = selected ? Color.LightSkyBlue : Color.CornflowerBlue;
        TextColor = Color.White;
        if (shownItem.master || shownItem.rare == ItemRarityID.Master)
        {
            TextColor = new Color(255, (int)(Main.masterColor * 200f), 0);
        }
        else if (shownItem.expert || shownItem.rare == ItemRarityID.Expert)
        {
            TextColor = Main.DiscoColor;
        }
        else if (rarityColors.TryGetValue(shownItem.rare, out var color))
        {
            TextColor = color;
        }
        else if (shownItem.rare >= ItemRarityID.Count)
        {
            TextColor = RarityLoader.GetRarity(shownItem.rare).RarityColor;
        }

        base.DrawSelf(spriteBatch);
        if (GetDimensions().ToRectangle().Contains(Main.mouseX, Main.mouseY))
        {
            Main.HoverItem = shownItem.Clone();
            Main.hoverItemName = Main.HoverItem.Name;
        }
    }
}