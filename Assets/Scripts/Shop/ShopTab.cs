using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// A tab button at the top of the shop.
public class ShopTab : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite idleSprite;

    public void Init(UnityAction onClick)
    {
        button.onClick.AddListener(onClick);
    }

    public void Show(bool active)
    {
        background.sprite = active ? activeSprite : idleSprite;
        label.color = active ? ShopStyle.Brown : ShopStyle.LockedText;
    }
}
