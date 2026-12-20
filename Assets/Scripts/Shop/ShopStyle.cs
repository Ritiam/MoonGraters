using UnityEngine;

// Colours from the Cheese Shop UI pack (Sprites/UI/Shop/README.md) and how the shop writes numbers.
public static class ShopStyle
{
    public static readonly Color Night = new Color32(0x1B, 0x1D, 0x2E, 0xFF);
    public static readonly Color Cream = new Color32(0xFF, 0xF4, 0xD6, 0xFF);
    public static readonly Color Orange = new Color32(0xE8, 0xA9, 0x3B, 0xFF);
    public static readonly Color ShadowOrange = new Color32(0xB9, 0x7A, 0x1C, 0xFF);
    public static readonly Color Disabled = new Color32(0xE2, 0xCD, 0x95, 0xFF);
    public static readonly Color Brown = new Color32(0x4A, 0x2E, 0x12, 0xFF);
    public static readonly Color MidBrown = new Color32(0x7A, 0x55, 0x30, 0xFF);
    public static readonly Color LockedText = new Color32(0x6E, 0x56, 0x34, 0xFF);
    public static readonly Color Green = new Color32(0x3F, 0x9A, 0x5B, 0xFF);
    public static readonly Color GoldText = new Color32(0xFF, 0xD4, 0x5C, 0xFF);

    public static string Number(float value)
    {
        return value.ToString("0.##");
    }

    // "1.2 m", or "1.2 » 1.5 m" with a better value in dark green. (Fredoka has no → glyph.)
    public static string Change(float now, float next, string unit)
    {
        if (Mathf.Approximately(now, next)) return Number(now) + " " + unit;

        string nextText = next > now ? "<color=#2F7A45>" + Number(next) + "</color>" : Number(next);
        return Number(now) + " \u00BB " + nextText + " " + unit;
    }
}
