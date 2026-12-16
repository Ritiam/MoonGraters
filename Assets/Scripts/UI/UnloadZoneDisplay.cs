using TMPro;
using UnityEngine;

// World-space text above the unload zone showing how much cheese is waiting.
// Places itself above the station's model when the game starts.
public class UnloadZoneDisplay : MonoBehaviour
{
    [SerializeField] private UnloadZone zone;
    [SerializeField] private TMP_Text storedLabel;
    [SerializeField] private float heightAboveStation = 0.5f;

    private void Start()
    {
        PlaceAboveStation();
    }

    private void OnEnable()
    {
        zone.StoredChanged += OnStoredChanged;
        OnStoredChanged(zone.StoredCheese);
    }

    private void OnDisable()
    {
        zone.StoredChanged -= OnStoredChanged;
    }

    private void OnStoredChanged(float kg)
    {
        storedLabel.text = $"Cheese waiting\n{kg:F1} kg";
    }

    // Finds the top of everything drawn on the station and sits just above it.
    private void PlaceAboveStation()
    {
        Renderer[] renderers = zone.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            transform.position = zone.transform.position + Vector3.up * heightAboveStation;
            return;
        }

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);

        transform.position = new Vector3(bounds.center.x, bounds.max.y + heightAboveStation, bounds.center.z);
    }
}