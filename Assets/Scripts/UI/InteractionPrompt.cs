using TMPro;
using UnityEngine;

// One shared world-space prompt that floats above whatever you're focused on.
// Local to each player; no NetworkObject.
public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private GameObject content;
    [SerializeField] private TMP_Text actionLabel;
    [SerializeField] private float sizePerMetre = 0.15f;

    private PlayerInteractor interactor;
    private Transform playerCamera;

    private void Awake()
    {
        content.SetActive(false);
    }

    private void OnEnable()
    {
        NetworkPlayer.LocalPlayerSpawned += OnLocalPlayerSpawned;
        NetworkPlayer.LocalPlayerDespawned += Unbind;
        if (NetworkPlayer.LocalPlayer != null) OnLocalPlayerSpawned(NetworkPlayer.LocalPlayer);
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
        interactor = player.GetComponent<PlayerInteractor>();
        playerCamera = player.GetComponentInChildren<Camera>().transform;
        interactor.FocusChanged += OnFocusChanged;
        OnFocusChanged(interactor.Focused);
    }

    private void Unbind()
    {
        if (interactor != null) interactor.FocusChanged -= OnFocusChanged;
        interactor = null;
        playerCamera = null;
        content.SetActive(false);
    }

    private void OnFocusChanged(Interactable focused)
    {
        content.SetActive(focused != null);
        if (focused != null) actionLabel.text = focused.PromptText;
    }

    private void LateUpdate()
    {
        if (interactor == null || interactor.Focused == null) return;

        transform.position = interactor.Focused.PromptPosition;
        transform.rotation = playerCamera.rotation;   // always face the camera

        // Same size on screen no matter how far away.
        float distance = Vector3.Distance(transform.position, playerCamera.position);
        transform.localScale = Vector3.one * (distance * sizePerMetre * 0.01f);
    }
}