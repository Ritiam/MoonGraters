using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// A Mine Radius or Mine Rate card: level pips, "now » next" and a buy button.
public class ShopUpgradeCard : MonoBehaviour
{
    [SerializeField] private Image pipTemplate;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text buttonLabel;

    private readonly List<Image> pips = new List<Image>();

    public void Init(UnityAction onBuy)
    {
        button.onClick.AddListener(onBuy);
    }

    public void Show(int level, int maxLevel, string value, string buttonText, bool canBuy)
    {
        while (pips.Count < maxLevel)
        {
            pips.Add(Instantiate(pipTemplate, pipTemplate.transform.parent));
        }

        for (int i = 0; i < pips.Count; i++)
        {
            pips[i].gameObject.SetActive(i < maxLevel);
            pips[i].color = i < level ? ShopStyle.Green : ShopStyle.Disabled;
        }

        valueText.text = value;
        button.interactable = canBuy;
        buttonLabel.text = buttonText;
        buttonLabel.color = canBuy ? ShopStyle.Brown : ShopStyle.LockedText;
    }
}
