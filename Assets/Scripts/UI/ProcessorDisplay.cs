using TMPro;
using UnityEngine;

// World-space text above the processor: input, progress, and a warning when the output is full.
public class ProcessorDisplay : MonoBehaviour
{
    [SerializeField] private CheeseProcessor processor;
    [SerializeField] private TMP_Text label;
    [SerializeField] private float heightAboveStation = 0.5f;

    private void Start()
    {
        PlaceAboveStation();
    }

    private void OnEnable()
    {
        processor.StateChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        processor.StateChanged -= Refresh;
    }

    private void Refresh()
    {
        string state = processor.OutputFull ? "Output full!"
            : processor.IsProcessing ? $"Next product {processor.Progress * 100f:F0}%"
            : "Waiting for cheese";

        label.text = $"Processor\n{processor.Input:F1} / {processor.InputCapacity:F0} kg\n{state}";
    }

    private void PlaceAboveStation()
    {
        Renderer[] renderers = processor.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            transform.position = processor.transform.position + Vector3.up * heightAboveStation;
            return;
        }

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
        transform.position = new Vector3(bounds.center.x, bounds.max.y + heightAboveStation, bounds.center.z);
    }
}