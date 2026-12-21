using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ShopPage { Collector, Backpack }

// The shop window on your own screen. ShopTerminal opens it; E, Esc or the X button closes it.
// Buying goes to the host through your PlayerLoadout, and the window redraws from the synced values.
public class ShopUI : MonoBehaviour
{
    public static ShopUI Instance { get; private set; }

    [Header("Window")]
    [SerializeField] private GameObject window;
    [SerializeField] private CanvasGroup windowGroup;
    [SerializeField] private RectTransform panel;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Button closeButton;
    [SerializeField] private float fadeTime = 0.15f;
    [SerializeField] private float popTime = 0.25f;

    [Header("Tabs")]
    [SerializeField] private ShopTab collectorTab;
    [SerializeField] private ShopTab backpackTab;

    [Header("List")]
    [SerializeField] private TMP_Text listTitle;
    [SerializeField] private ShopRow rowTemplate;

    [Header("Details card")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Image icon;
    [SerializeField] private GameObject collectorStats;
    [SerializeField] private ShopStatBar radiusBar;
    [SerializeField] private ShopStatBar rateBar;
    [SerializeField] private ShopStatBar reachBar;
    [SerializeField] private GameObject backpackStats;
    [SerializeField] private ShopStatBar capacityBar;
    [SerializeField] private Button buyButton;
    [SerializeField] private TMP_Text buyLabel;
    [SerializeField] private GameObject buyPriceRow;
    [SerializeField] private TMP_Text buyPrice;

    [Header("Upgrades (collectors only)")]
    [SerializeField] private GameObject upgrades;
    [SerializeField] private ShopUpgradeCard radiusCard;
    [SerializeField] private ShopUpgradeCard rateCard;

    private readonly List<ShopRow> rows = new List<ShopRow>();
    private PlayerInputReader input;
    private PlayerLoadout loadout;
    private Wallet wallet;
    private ShopPage page;
    private int selected;
    private float maxRadius;
    private float maxRate;
    private float maxReach;
    private float maxCapacity;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        Instance = this;
        window.SetActive(false);

        closeButton.onClick.AddListener(Close);
        buyButton.onClick.AddListener(BuySelected);
        collectorTab.Init(() => OpenPage(ShopPage.Collector));
        backpackTab.Init(() => OpenPage(ShopPage.Backpack));
        radiusCard.Init(() => BuyUpgrade(CollectorUpgrade.Radius));
        rateCard.Init(() => BuyUpgrade(CollectorUpgrade.Rate));
    }

    private void OnEnable()
    {
        NetworkPlayer.LocalPlayerSpawned += Bind;
        NetworkPlayer.LocalPlayerDespawned += Unbind;

        if (NetworkPlayer.LocalPlayer != null)
        {
            Bind(NetworkPlayer.LocalPlayer);
        }
    }

    private void OnDisable()
    {
        NetworkPlayer.LocalPlayerSpawned -= Bind;
        NetworkPlayer.LocalPlayerDespawned -= Unbind;
        Unbind();
    }

    // Cache your own player's parts once, when it spawns.
    private void Bind(NetworkPlayer player)
    {
        Unbind();

        input = player.GetComponent<PlayerInputReader>();
        loadout = player.GetComponent<PlayerLoadout>();
        wallet = Wallet.Instance;

        if (rows.Count == 0) BuildRows(loadout.Catalog);
        loadout.Changed += Refresh;
        if (wallet != null) wallet.GoldChanged += OnGoldChanged;
    }

    private void Unbind()
    {
        if (IsOpen)
        {
            // Your player is gone: just hide. Its input reader frees the cursor itself.
            IsOpen = false;
            windowGroup.DOKill();
            panel.DOKill();
            window.SetActive(false);
        }

        if (input != null) input.CloseMenuPressed -= Close;
        if (loadout != null) loadout.Changed -= Refresh;
        if (wallet != null) wallet.GoldChanged -= OnGoldChanged;
        input = null;
        loadout = null;
        wallet = null;
    }

    // Both tabs share the rows, so make enough for the longer list.
    private void BuildRows(ShopCatalog catalog)
    {
        int count = Mathf.Max(catalog.collectors.Length, catalog.backpacks.Length);
        for (int i = 0; i < count; i++)
        {
            ShopRow row = Instantiate(rowTemplate, rowTemplate.transform.parent);
            int index = i;
            row.Init(i + 1, () => Select(index));
            rows.Add(row);
        }

        // A full bar = the best value any item reaches.
        maxRadius = maxRate = maxReach = maxCapacity = 0.01f;
        foreach (CollectorData data in catalog.collectors)
        {
            maxRadius = Mathf.Max(maxRadius, data.ValueAt(CollectorUpgrade.Radius, data.radiusLevels.Length));
            maxRate = Mathf.Max(maxRate, data.ValueAt(CollectorUpgrade.Rate, data.rateLevels.Length));
            maxReach = Mathf.Max(maxReach, data.reach);
        }
        foreach (BackpackData data in catalog.backpacks)
        {
            maxCapacity = Mathf.Max(maxCapacity, data.capacity);
        }
    }

    // ---------- Open / close ----------

    public void Open()
    {
        if (IsOpen || loadout == null) return;

        IsOpen = true;
        input.SetMenuOpen(true);
        input.CloseMenuPressed += Close;

        window.SetActive(true);
        OpenPage(ShopPage.Collector);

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
        if (!IsOpen) return;

        IsOpen = false;
        input.CloseMenuPressed -= Close;
        input.SetMenuOpen(false);

        windowGroup.interactable = false;
        windowGroup.DOKill();
        windowGroup.DOFade(0f, fadeTime).OnComplete(() => window.SetActive(false));
    }

    // ---------- Buying: the host checks the price and applies it ----------

    private void BuySelected()
    {
        if (page == ShopPage.Collector) loadout.BuyCollectorRpc(selected);
        else loadout.BuyBackpackRpc(selected);
    }

    private void BuyUpgrade(CollectorUpgrade upgrade)
    {
        loadout.BuyUpgradeRpc(upgrade, loadout.Level(upgrade));
    }

    // ---------- Drawing ----------

    // Each tab starts on what you have equipped.
    private void OpenPage(ShopPage newPage)
    {
        page = newPage;
        selected = page == ShopPage.Collector ? loadout.CollectorIndex : loadout.BackpackIndex;
        Refresh();
    }

    private void Select(int index)
    {
        selected = index;
        Refresh();
    }

    private void OnGoldChanged(int gold)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (!IsOpen) return;

        int gold = wallet != null ? wallet.Gold : 0;
        goldText.text = gold.ToString();

        bool onCollectors = page == ShopPage.Collector;
        collectorTab.Show(onCollectors);
        backpackTab.Show(!onCollectors);
        listTitle.text = onCollectors ? "YOUR COLLECTOR" : "YOUR BACKPACK";
        collectorStats.SetActive(onCollectors);
        backpackStats.SetActive(!onCollectors);
        upgrades.SetActive(onCollectors);

        if (onCollectors) ShowCollectors(gold);
        else ShowBackpacks(gold);
    }

    private void ShowCollectors(int gold)
    {
        CollectorData[] collectors = loadout.Catalog.collectors;
        int equipped = loadout.CollectorIndex;
        for (int i = 0; i < rows.Count; i++)
        {
            ShowRow(i, i < collectors.Length ? collectors[i].displayName : null, equipped);
        }

        CollectorData data = collectors[selected];
        ShowItem(data.displayName, data.description, data.icon, data.price, equipped, gold);

        // Your own collector shows its upgrades; a later one is compared with what you have now.
        bool isEquipped = selected == equipped;
        bool isLater = selected > equipped;
        float radius = isEquipped ? loadout.DigRadius : data.digRadius;
        float rate = isEquipped ? loadout.HitsPerSecond : data.hitsPerSecond;
        radiusBar.Show(isLater ? loadout.DigRadius : radius, radius, maxRadius, "m");
        rateBar.Show(isLater ? loadout.HitsPerSecond : rate, rate, maxRate, "/s");
        reachBar.Show(isLater ? loadout.Reach : data.reach, data.reach, maxReach, "m");

        ShowUpgrade(radiusCard, data, CollectorUpgrade.Radius, equipped, gold, "m");
        ShowUpgrade(rateCard, data, CollectorUpgrade.Rate, equipped, gold, "/s");
    }

    private void ShowBackpacks(int gold)
    {
        BackpackData[] backpacks = loadout.Catalog.backpacks;
        int equipped = loadout.BackpackIndex;
        for (int i = 0; i < rows.Count; i++)
        {
            ShowRow(i, i < backpacks.Length ? backpacks[i].displayName : null, equipped);
        }

        BackpackData data = backpacks[selected];
        ShowItem(data.displayName, data.description, data.icon, data.price, equipped, gold);

        float now = selected > equipped ? loadout.Backpack.capacity : data.capacity;
        capacityBar.Show(now, data.capacity, maxCapacity, "kg");
    }

    // No name = this tab has fewer items, so the row is hidden.
    private void ShowRow(int index, string displayName, int equipped)
    {
        rows[index].gameObject.SetActive(displayName != null);
        if (displayName != null) rows[index].Show(displayName, RowState(index, equipped), index == selected);
    }

    // The parts of the details card that both tabs use.
    private void ShowItem(string displayName, string description, Sprite sprite, int price, int equipped, int gold)
    {
        nameText.text = displayName;
        descriptionText.text = description;
        icon.sprite = sprite;
        icon.enabled = sprite != null;

        if (selected < equipped) ShowBuyButton("Replaced", 0, false);
        else if (selected == equipped) ShowBuyButton("Owned", 0, false);
        else if (selected > equipped + 1) ShowBuyButton("Locked", 0, false);
        else if (gold < price) ShowBuyButton("Need", price, false);
        else ShowBuyButton("Buy", price, true);
    }

    private static ShopRowState RowState(int index, int equipped)
    {
        if (index < equipped) return ShopRowState.Replaced;
        if (index == equipped) return ShopRowState.Equipped;
        return index == equipped + 1 ? ShopRowState.Next : ShopRowState.Locked;
    }

    private void ShowBuyButton(string label, int price, bool canBuy)
    {
        buyButton.interactable = canBuy;
        buyLabel.text = label;
        buyLabel.color = canBuy ? ShopStyle.Brown : ShopStyle.LockedText;
        buyPriceRow.SetActive(price > 0);
        buyPrice.text = price.ToString();
        buyPrice.color = buyLabel.color;
    }

    // Upgrades belong to one collector: only your equipped one can buy them.
    private void ShowUpgrade(ShopUpgradeCard card, CollectorData data, CollectorUpgrade upgrade, int equipped, int gold, string unit)
    {
        CollectorData.UpgradeLevel[] levels = data.Levels(upgrade);
        int level = selected == equipped ? loadout.Level(upgrade) : 0;
        bool maxed = level >= levels.Length;
        float now = data.ValueAt(upgrade, level);
        string value = ShopStyle.Change(now, maxed ? now : levels[level].value, unit);

        if (selected < equipped) card.Show(level, levels.Length, value, "Replaced", false);
        else if (selected > equipped) card.Show(level, levels.Length, value, "Locked", false);
        else if (maxed) card.Show(level, levels.Length, value, "Maxed", false);
        else if (gold < levels[level].price) card.Show(level, levels.Length, value, "Need " + levels[level].price, false);
        else card.Show(level, levels.Length, value, "Buy \u00B7 " + levels[level].price, true);
    }
}
