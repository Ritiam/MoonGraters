using UnityEngine;

// The upgrade path in buying order. Every player starts with the first collector.
[CreateAssetMenu(menuName = "Cheese Moon/Shop Catalog", fileName = "Shop Catalog")]
public class ShopCatalog : ScriptableObject
{
    public CollectorData[] collectors;
}
