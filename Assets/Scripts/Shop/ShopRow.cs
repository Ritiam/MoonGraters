using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum ShopRowState { Equipped, Replaced, Next, Locked }

// One line in the shop's collector list. Clicking it shows that collector on the right.
public class ShopRow : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private Sprite ownedSprite;
    [SerializeField] private Sprite nextSprite;
    [SerializeField] private Sprite lockedSprite;

    [Header("Badge")]
    [SerializeField] private Image badge;
    [SerializeField] private TMP_Text badgeNumber;
    [SerializeField] private Image badgeIcon;
    [SerializeField] private Sprite checkSprite;
    [SerializeField] private Sprite lockSprite;

    [Header("Text")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject selectedMarker;

    public void Init(int number, UnityAction onClick)
    {
        badgeNumber.text = number.ToString();
        button.onClick.AddListener(onClick);
    }

    public void Show(string displayName, ShopRowState state, bool selected)
    {
        bool muted = state == ShopRowState.Replaced || state == ShopRowState.Locked;

        background.sprite = state == ShopRowState.Equipped ? ownedSprite
                          : state == ShopRowState.Next ? nextSprite
                          : lockedSprite;

        // The badge shows a check (owned), the tier number (next) or a lock.
        badge.color = state == ShopRowState.Equipped ? ShopStyle.Green
                    : state == ShopRowState.Next ? ShopStyle.Brown
                    : ShopStyle.Disabled;
        badgeNumber.gameObject.SetActive(state == ShopRowState.Next);
        badgeIcon.gameObject.SetActive(state != ShopRowState.Next);
        badgeIcon.sprite = state == ShopRowState.Locked ? lockSprite : checkSprite;
        badgeIcon.color = state == ShopRowState.Equipped ? Color.white : ShopStyle.LockedText;

        nameText.text = displayName;
        nameText.color = muted ? ShopStyle.LockedText : ShopStyle.Brown;
        statusText.text = Status(state);
        statusText.color = state == ShopRowState.Equipped ? ShopStyle.Green
                         : muted ? ShopStyle.LockedText
                         : ShopStyle.MidBrown;

        selectedMarker.SetActive(selected);
    }

    private static string Status(ShopRowState state)
    {
        switch (state)
        {
            case ShopRowState.Equipped: return "Equipped";
            case ShopRowState.Replaced: return "Replaced";
            case ShopRowState.Next: return "Next upgrade";
            default: return "Locked";
        }
    }
}
