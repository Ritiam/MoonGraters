using DG.Tweening;
using TMPro;
using UnityEngine;

// One stat line on the collector card. Orange = what you have now, green = what you'd gain.
public class ShopStatBar : MonoBehaviour
{
    [SerializeField] private RectTransform fill;
    [SerializeField] private RectTransform gain;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private float tweenTime = 0.25f;

    public void Show(float now, float shown, float max, string unit)
    {
        SetWidth(fill, now / max);
        SetWidth(gain, shown / max);
        valueText.text = ShopStyle.Change(now, shown, unit);
    }

    private void SetWidth(RectTransform bar, float amount)
    {
        bar.DOKill();
        bar.DOAnchorMax(new Vector2(Mathf.Clamp01(amount), 1f), tweenTime).SetEase(Ease.OutQuad);
    }
}
