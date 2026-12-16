using Unity.Netcode;
using UnityEngine;

// Starts and stops game sessions.
// Single player = hosting alone (works offline).
// Multiplayer = hosting with friends joining (Join and Steam come later).
public class SessionManager : MonoBehaviour
{
    [Tooltip("Start hosting as soon as the scene loads. TWe should turn this off when we have a main menu")]
    [SerializeField] private bool startHostOnLoad = true;

    private void Start()
    {
        if (startHostOnLoad)
        {
            StartHost();
        }
    }

    public void StartHost()
    {
        NetworkManager network = NetworkManager.Singleton;

        if (network == null)
        {
            Debug.LogError("SessionManager: No NetworkManager found in the scene.");
            return;
        }

        // Avoid starting twice (for example after a scene reload).
        if (network.IsListening)
        {
            Debug.LogWarning("SessionManager: A session is already running.");
            return;
        }

        if (network.StartHost())
        {
            Debug.Log("SessionManager: Host started.");
        }
        else
        {
            Debug.LogError("SessionManager: Failed to start host.");
        }
    }

    // Joining a friend's game. Filled in at step 15.
    public void JoinGame()
    {
        Debug.Log("SessionManager: Join is not implemented yet.");
    }

    // Leaves the current session, whether hosting or joined.
    public void LeaveSession()
    {
        NetworkManager network = NetworkManager.Singleton;

        if (network != null && network.IsListening)
        {
            network.Shutdown();
            Debug.Log("SessionManager: Session ended.");
        }
    }
}