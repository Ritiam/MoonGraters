using UnityEngine;

// One backpack. The shop catalog lists them in buying order;
// buying the next one replaces the current one.
[CreateAssetMenu(menuName = "Cheese Moon/Backpack Data", fileName = "Backpack")]
public class BackpackData : ScriptableObject
{
    public string displayName = "Backpack";
    [TextArea] public string description;
    public Sprite icon;
    public int price = 100;
    public float capacity = 50f;   // kg of cheese
}
