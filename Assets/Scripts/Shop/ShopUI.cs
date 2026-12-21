using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The shop window on your own screen. ShopTerminal opens it; E, Esc or the X button closes it.
// Buying goes to the host through your PlayerLoadout, and the window redraws from the synced values.
public class ShopUI : MonoBehaviour
{
    public static ShopUI Instance { get; private set; }

    // From Sprites/UI/Shop/README.md
    public static readonly Color Brown = new Color32(0x4A, 0x2E, 0x12, 0xFF);
    public static readonly Color MidBrown = new Color32(0x7A, 0x55, 0x30, 0xFF);
    public static readonly Color LockedText = new Color32(0x6E, 0x56, 0x34, 0xFF);
    public static readonly Color Disabled = new Color32(0xE2, 0xCD, 0x95, 0xFF);
    public static readonly Color Green = new Color32(0x3F, 0x9A, 0x5B, 0xFF);

    // One line in the list on the left.
    [Serializable]
    private class Row
    {
        public Button button;
        public Image badge;
        public TMP_Text number;
        public Image icon;
        public TMP_Text title;
        public TMP_Text status;
        public GameObject marker;   // the arrow on the selected row
    }

    // Orange = what you have now, green = what you'd gain.
    [Serializable]
    private class StatBar
    {
        public RectTransform fill;
        public RectTransform gain;
        public TMP_Text value;
    }

    [Serializable]
    private class UpgradeCard
    {
        public Image[] pips;   // one per level
        public TMP_Text value;
        public Button button;
        public TMP_Text label;
    }

    [Header("Window")]
    [SerializeField] private GameObject window;
    [SerializeField] private CanvasGroup windowGroup;
    [SerializeField] private RectTransform panel;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Button closeButton;
    [SerializeField] private float fadeTime = 0.15f;
    [SerializeField] private float popTime = 0.25f;
    [SerializeField] private float barTime = 0.25f;

    [Header("Tabs")]
    [SerializeField] private Button collectorTab;
    [SerializeField] private Button backpackTab;
    [SerializeField] private Sprite activeTab;
    [SerializeField] private Sprite idleTab;

    [Header("List")]
    [SerializeField] private TMP_Text listTitle;
    [SerializeField] private Row[] rows;   // unused ones are hidden
    [SerializeField] private Sprite equippedRow;
    [SerializeField] private Sprite nextRow;
    [SerializeField] private Sprite lockedRow;
    [SerializeField] private Sprite checkIcon;
    [SerializeField] private Sprite lockIcon;

    [Header("Details card")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Image icon;
    [SerializeField] private Button buyButton;
    [SerializeField] private TMP_Text buyLabel;
    [SerializeField] private GameObject buyPriceRow;
    [SerializeField] private TMP_Text buyPrice;

    [Header("Collector tab")]
    [SerializeField] private GameObject collectorStats;
    [SerializeField] private StatBar radiusBar;
    [SerializeField] private StatBar rateBar;
    [SerializeField] private StatBar reachBar;
    [SerializeField] private GameObject upgrades;
    [SerializeField] private UpgradeCard radiusCard;
    [SerializeField] private UpgradeCard rateCard;

    [Header("Backpack tab")]
    [SerializeField] private GameObject backpackStats;
    [SerializeField] private StatBar capacityBar;

    private PlayerInputReader input;
    private PlayerLoadout loadout;
    private Wallet wallet;
    private bool isOpen;
    private bool onBackpacks;   // which tab
    private int selected;

    private void Awake()
    {
        Instance = this;
        window.SetActive(false);

        closeButton.onClick.AddListener(Close);
        collectorTab.onClick.AddListener(() => OpenTab(false));
        backpackTab.onClick.AddListener(() => OpenTab(true));
        buyButton.onClick.AddListener(BuySelected);
        radiusCard.button.onClick.AddListener(() => BuyUpgrade(CollectorUpgrade.Radius));
        rateCard.button.onClick.AddListener(() => BuyUpgrade(CollectorUpgrade.Rate));

        for (int i = 0; i < rows.Length; i++)
        {
            int index = i;
            rows[i].button.onClick.AddListener(() => Select(index));
        }
    }

    private void OnEnable()
    {
        NetworkPlayer.LocalPlayerSpawned += OnLocalPlayerSpawned;
        NetworkPlayer.LocalPlayerDespawned += Unbind;
        if (NetworkPlayer.LocalPlayer != null) OnLocalPlayerSpawned(NetworkPlayer.LocalPlayer);
    }

    private void OnDisable()
    {
        NetworkPlayer.LocalPlayerSpawned -= OnLocalPlayerSpawned;
        NetworkPlayer.LocalPlayerDespawned -= Unbind;
        Unbind();
    }

    private void OnLocalPlayerSpawned(NetworkPlayer player)
    {
        Unbind();
        input = player.GetComponent<PlayerInputReader>();
        loadout = player.GetComponent<PlayerLoadout>();
        wallet = Wallet.Instance;
        loadout.Changed += Refresh;
        if (wallet != null) wallet.GoldChanged += OnGoldChanged;
    }

    private void Unbind()
    {
        if (input != null) input.CloseMenuPressed -= Close;
        if (loadout != null) loadout.Changed -= Refresh;
        if (wallet != null) wallet.GoldChanged -= OnGoldChanged;
        input = null;
        loadout = null;
        wallet = null;

        // Your player is gone: just hide. Its input reader frees the cursor itself.
        isOpen = false;
        windowGroup.DOKill();
        panel.DOKill();
        window.SetActive(false);
    }

    // ---------- Open and close ----------

    public void Open()
    {
        if (isOpen || loadout == null) return;

        isOpen = true;
        input.SetMenuOpen(true);
        input.CloseMenuPressed += Close;

        window.SetActive(true);
        OpenTab(false);

        windowGroup.DOKill();
        panel.DOKill();
        windowGroup.interactable = true;
        windowGroup.alpha = 0f;
        windowGroup.DOFade(1f, fadeTime);
        panel.localScale = Vector3.one * 0.9f;
        panel.DOScale(1f, popTime).SetEase(Ease.OutBack);
    }

    public void Close()
    {
        if (!isOpen) return;

        isOpen = false;
        input.CloseMenuPressed -= Close;
        input.SetMenuOpen(false);

        windowGroup.interactable = false;
        windowGroup.DOKill();
        windowGroup.DOFade(0f, fadeTime).OnComplete(() => window.SetActive(false));
    }

    // ---------- Clicks ----------

    // Each tab starts on what you have equipped.
    private void OpenTab(bool backpacks)
    {
        onBackpacks = backpacks;
        Select(backpacks ? loadout.BackpackIndex : loadout.CollectorIndex);
    }

    private void Select(int index)
    {
        selected = index;
        Refresh();
    }

    private void BuySelected()
    {
        if (onBackpacks) loadout.BuyBackpackRpc(selected);
        else loadout.BuyCollectorRpc(selected);
    }

    private void BuyUpgrade(CollectorUpgrade upgrade)
    {
        loadout.BuyUpgradeRpc(upgrade, loadout.Level(upgrade));
    }

    // ---------- Drawing ----------

    private void OnGoldChanged(int gold)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (!isOpen) return;

        int gold = wallet != null ? wallet.Gold : 0;
        goldText.text = gold.ToString();

        collectorTab.image.sprite = onBackpacks ? idleTab : activeTab;
        backpackTab.image.sprite = onBackpacks ? activeTab : idleTab;
        listTitle.text = onBackpacks ? "YOUR BACKPACK" : "YOUR COLLECTOR";
        collectorStats.SetActive(!onBackpacks);
        upgrades.SetActive(!onBackpacks);
        backpackStats.SetActive(onBackpacks);

        if (onBackpacks) ShowBackpacks(gold);
        else ShowCollectors(gold);
    }

    private void ShowCollectors(int gold)
    {
        CollectorData[] collectors = loadout.Collectors;
        int equipped = loadout.CollectorIndex;
        for (int i = 0; i < rows.Length; i++)
        {
            ShowRow(i, i < collectors.Length ? collectors[i].displayName : null, equipped);
        }

        CollectorData data = collectors[selected];
        ShowItem(data.displayName, data.description, data.icon, data.price, equipped, gold);

        // A full bar = the last collector, fully upgraded.
        CollectorData best = collectors[collectors.Length - 1];
        float bestRadius = best.ValueAt(CollectorUpgrade.Radius, best.radiusLevels.Length);
        float bestRate = best.ValueAt(CollectorUpgrade.Rate, best.rateLevels.Length);

        // Your own collector shows its upgrades; a later one is compared with what you have now.
        bool isLater = selected > equipped;
        float radius = selected == equipped ? loadout.DigRadius : data.digRadius;
        float rate = selected == equipped ? loadout.HitsPerSecond : data.hitsPerSecond;
        ShowStat(radiusBar, isLater ? loadout.DigRadius : radius, radius, bestRadius, "m");
        ShowStat(rateBar, isLater ? loadout.HitsPerSecond : rate, rate, bestRate, "/s");
        ShowStat(reachBar, isLater ? loadout.Reach : data.reach, data.reach, best.reach, "m");

        ShowUpgrade(radiusCard, data, CollectorUpgrade.Radius, equipped, gold, "m");
        ShowUpgrade(rateCard, data, CollectorUpgrade.Rate, equipped, gold, "/s");
    }

    private void ShowBackpacks(int gold)
    {
        BackpackData[] backpacks = loadout.Backpacks;
        int equipped = loadout.BackpackIndex;
        for (int i = 0; i < rows.Length; i++)
        {
            ShowRow(i, i < backpacks.Length ? backpacks[i].displayName : null, equipped);
        }

        BackpackData data = backpacks[selected];
        ShowItem(data.displayName, data.description, data.icon, data.price, equipped, gold);

        float now = selected > equipped ? loadout.Backpack.capacity : data.capacity;
        ShowStat(capacityBar, now, data.capacity, backpacks[backpacks.Length - 1].capacity, "kg");
    }

    private void ShowRow(int index, string title, int equipped)
    {
        Row row = rows[index];
        row.button.gameObject.SetActive(title != null);
        if (title == null) return;

        bool isEquipped = index == equipped;
        bool isNext = index == equipped + 1;

        // The badge shows a check (owned), the number (next) or a lock.
        row.button.image.sprite = isEquipped ? equippedRow : isNext ? nextRow : lockedRow;
        row.badge.color = isEquipped ? Green : isNext ? Brown : Disabled;
        row.number.gameObject.SetActive(isNext);
        row.icon.gameObject.SetActive(!isNext);
        row.icon.sprite = index > equipped ? lockIcon : checkIcon;
        row.icon.color = isEquipped ? Color.white : LockedText;

        row.title.text = title;
        row.title.color = isEquipped || isNext ? Brown : LockedText;
        row.status.text = isEquipped ? "Equipped"
            : isNext ? "Next upgrade"
            : index < equipped ? "Replaced"
            : "Locked";
        row.status.color = isEquipped ? Green : isNext ? MidBrown : LockedText;
        row.marker.SetActive(index == selected);
    }

    private void ShowItem(string title, string description, Sprite sprite, int price, int equipped, int gold)
    {
        nameText.text = title;
        descriptionText.text = description;
        icon.sprite = sprite;
        icon.enabled = sprite != null;

        bool isNext = selected == equipped + 1;
        bool canBuy = isNext && gold >= price;
        buyButton.interactable = canBuy;
        buyLabel.text = canBuy ? "Buy"
            : isNext ? "Need"
            : selected == equipped ? "Owned"
            : selected < equipped ? "Replaced"
            : "Locked";
        buyLabel.color = canBuy ? Brown : LockedText;
        buyPriceRow.SetActive(isNext);
        buyPrice.text = price.ToString();
        buyPrice.color = buyLabel.color;
    }

    private void ShowStat(StatBar bar, float now, float shown, float max, string unit)
    {
        SetBar(bar.fill, now / max);
        SetBar(bar.gain, shown / max);
        bar.value.text = Change(now, shown, unit);
    }

    private void SetBar(RectTransform bar, float amount)
    {
        bar.DOKill();
        bar.DOAnchorMax(new Vector2(Mathf.Clamp01(amount), 1f), barTime).SetEase(Ease.OutQuad);
    }

    // Upgrades belong to one collector: only your equipped one can buy them.
    private void ShowUpgrade(UpgradeCard card, CollectorData data, CollectorUpgrade upgrade,
        int equipped, int gold, string unit)
    {
        CollectorData.UpgradeLevel[] levels = data.Levels(upgrade);
        int level = selected == equipped ? loadout.Level(upgrade) : 0;
        bool maxed = level >= levels.Length;
        bool canBuy = selected == equipped && !maxed && gold >= levels[level].price;

        for (int i = 0; i < card.pips.Length; i++)
        {
            card.pips[i].gameObject.SetActive(i < levels.Length);
            card.pips[i].color = i < level ? Green : Disabled;
        }

        card.value.text = Change(data.ValueAt(upgrade, level), data.ValueAt(upgrade, level + 1), unit);
        card.button.interactable = canBuy;
        card.label.text = selected < equipped ? "Replaced"
            : selected > equipped ? "Locked"
            : maxed ? "Maxed"
            : canBuy ? $"Buy \u00B7 {levels[level].price}"
            : $"Need {levels[level].price}";
        card.label.color = canBuy ? Brown : LockedText;
    }

    // "1.2 m", or "1.2 >> 1.5 m" with a better value in dark green. (The font has no arrow.)
    private static string Change(float now, float next, string unit)
    {
        if (Mathf.Approximately(now, next)) return $"{now:0.##} {unit}";
        string nextText = next > now ? $"<color=#2F7A45>{next:0.##}</color>" : $"{next:0.##}";
        return $"{now:0.##} \u00BB {nextText} {unit}";
    }
}
