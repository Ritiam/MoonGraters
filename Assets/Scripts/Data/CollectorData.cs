using System;
using UnityEngine;

public enum CollectorUpgrade : byte { Radius, Rate }

// One collector (digging tool). The shop catalog lists them in buying order;
// buying the next one replaces the current one.
[CreateAssetMenu(menuName = "Cheese Moon/Collector Data", fileName = "Collector")]
public class CollectorData : ScriptableObject
{
    [Serializable]
    public struct UpgradeLevel
    {
        public int price;
        public float value;   // the stat at this level
    }

    public string displayName = "Collector";
    [TextArea] public string description;
    public Sprite icon;
    public int price = 100;

    [Header("Digging")]
    public float digRadius = 0.75f;   // metres
    public float digDepth = 0.05f;    // metres at the centre, per hit
    public float hitsPerSecond = 6f;
    public float reach = 3.5f;        // metres

    [Header("Upgrades")]
    public UpgradeLevel[] radiusLevels = new UpgradeLevel[0];   // Mine Radius: dig radius in metres
    public UpgradeLevel[] rateLevels = new UpgradeLevel[0];     // Mine Rate: hits per second

    public UpgradeLevel[] Levels(CollectorUpgrade upgrade)
    {
        return upgrade == CollectorUpgrade.Radius ? radiusLevels : rateLevels;
    }

    // The stat at an upgrade level (0 = nothing bought yet).
    public float ValueAt(CollectorUpgrade upgrade, int level)
    {
        UpgradeLevel[] levels = Levels(upgrade);
        if (level <= 0 || levels.Length == 0) return upgrade == CollectorUpgrade.Radius ? digRadius : hitsPerSecond;
        return levels[Mathf.Min(level, levels.Length) - 1].value;
    }
}
