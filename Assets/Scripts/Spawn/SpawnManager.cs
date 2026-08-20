using FishNet.Connection;
using UnityEngine;
using FishNet.Object;

public class SpawnManager : NetworkBehaviour
{
    [SerializeField] private NetworkObject spawnPrefab;
    public override void OnSpawnServer(NetworkConnection connection)
    {
        NetworkObject obj = Instantiate(spawnPrefab);
        Spawn(obj, connection, gameObject.scene);
    }
}
