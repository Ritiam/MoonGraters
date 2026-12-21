using UnityEngine;

// The upgrade paths in buying order. Every player starts with the first collector and backpack.
[CreateAssetMenu(menuName = "Cheese Moon/Shop Catalog", fileName = "Shop Catalog")]
public class ShopCatalog : ScriptableObject
{
    public CollectorData[] collectors;
    public BackpackData[] backpacks;
}
