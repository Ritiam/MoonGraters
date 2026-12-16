using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Reuses network objects instead of creating and destroying them.
// Put one in the scene (no NetworkObject needed). Every computer runs its own pool.
public class NetworkObjectPool : MonoBehaviour
{
    public static NetworkObjectPool Instance { get; private set; }

    [Serializable]
    private struct PoolSetting
    {
        public NetworkObject prefab;
        public int prewarm;   // how many to create up front
    }

    [SerializeField] private PoolSetting[] pools;

    private readonly Dictionary<NetworkObject, Queue<NetworkObject>> free = new Dictionary<NetworkObject, Queue<NetworkObject>>();
    [SerializeField] private NetworkManager networkManager;

    private void Awake()
    {
        Instance = this;

        foreach (PoolSetting setting in pools)
        {
            free[setting.prefab] = new Queue<NetworkObject>();
            networkManager.PrefabHandler.AddHandler(setting.prefab, new Handler(this, setting.prefab));
        }

        // Prewarm after the network starts, so Netcode doesn't mistake the pooled
        // objects for objects placed in the scene. Runs on the host and on clients.
        networkManager.OnClientStarted += Prewarm;
    }

    private void OnDestroy()
    {
        if (networkManager == null) return;
        networkManager.OnClientStarted -= Prewarm;
        foreach (PoolSetting setting in pools)
        {
            networkManager.PrefabHandler.RemoveHandler(setting.prefab);
        }
    }

    private void Prewarm()
    {
        foreach (PoolSetting setting in pools)
        {
            for (int i = 0; i < setting.prewarm; i++)
            {
                NetworkObject obj = Instantiate(setting.prefab, transform);
                obj.gameObject.SetActive(false);
                free[setting.prefab].Enqueue(obj);
            }
        }
    }

    // HOST: take an object from the pool. Call Spawn() on it afterwards.
    public NetworkObject Get(NetworkObject prefab, Vector3 position, Quaternion rotation)
    {
        Queue<NetworkObject> queue = free[prefab];
        NetworkObject obj = queue.Count > 0 ? queue.Dequeue() : Instantiate(prefab);
        
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.gameObject.SetActive(true);
        return obj;
    }

    private void Return(NetworkObject prefab, NetworkObject obj)
    {
        obj.gameObject.SetActive(false);
        free[prefab].Enqueue(obj);
    }

    // What Netcode calls on every computer when the prefab spawns or despawns.
    private class Handler : INetworkPrefabInstanceHandler
    {
        private readonly NetworkObjectPool pool;
        private readonly NetworkObject prefab;

        public Handler(NetworkObjectPool pool, NetworkObject prefab)
        {
            this.pool = pool;
            this.prefab = prefab;
        }

        public NetworkObject Instantiate(ulong ownerClientId, Vector3 position, Quaternion rotation)
        {
            return pool.Get(prefab, position, rotation);
        }

        public void Destroy(NetworkObject networkObject)
        {
            pool.Return(prefab, networkObject);
        }
    }
}