using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The local player's HUD. Finds your player when it spawns and shows your cheese and the team's gold.
public class PlayerCamUI : MonoBehaviour
{
    [Header("Cheese")]
    [SerializeField] private Image cheeseFill;
    [SerializeField] private TMP_Text cheeseLabel;
    [SerializeField] private float cheeseFillTime = 0.25f;

    [Header("Gold")]
    [SerializeField] private TMP_Text goldLabel;
    [SerializeField] private float goldCountTime = 0.4f;

    private PlayerInventory inventory;
    private Wallet wallet;
    private float shownGold;
    private Tween goldTween;

    private void OnEnable()
    {
        NetworkPlayer.LocalPlayerSpawned += OnLocalPlayerSpawned;
        NetworkPlayer.LocalPlayerDespawned += Unbind;

        if (NetworkPlayer.LocalPlayer != null)
        {
            OnLocalPlayerSpawned(NetworkPlayer.LocalPlayer);
        }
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

        inventory = player.GetComponent<PlayerInventory>();
        if (inventory != null)
        {
            inventory.CheeseChanged += OnCheeseChanged;
            ShowCheese(inventory.Cheese);
            cheeseFill.fillAmount = inventory.Fill;
        }

        wallet = Wallet.Instance;
        if (wallet != null)
        {
            wallet.GoldChanged += OnGoldChanged;
            shownGold = wallet.Gold;
            goldLabel.text = wallet.Gold.ToString();
        }
    }

    private void Unbind()
    {
        if (inventory != null) inventory.CheeseChanged -= OnCheeseChanged;
        if (wallet != null) wallet.GoldChanged -= OnGoldChanged;
        inventory = null;
        wallet = null;

        cheeseFill.DOKill();
        goldTween?.Kill();
    }

    private void OnCheeseChanged(float cheese)
    {
        ShowCheese(cheese);
        cheeseFill.DOKill();
        cheeseFill.DOFillAmount(inventory.Fill, cheeseFillTime).SetEase(Ease.OutQuad);
    }

    private void ShowCheese(float cheese)
    {
        cheeseLabel.text = $"{cheese:F1} / {inventory.Capacity:F0} kg";
    }

    private void OnGoldChanged(int gold)
    {
        goldTween?.Kill();
        goldTween = DOTween.To(() => shownGold, x =>
        {
            shownGold = x;
            goldLabel.text = Mathf.RoundToInt(x).ToString();
        }, gold, goldCountTime).SetEase(Ease.OutCubic);
    }
}