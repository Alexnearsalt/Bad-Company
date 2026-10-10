using FishNet.Connection;
using UnityEngine;
using FishNet.Object;
using UnityEngine.SceneManagement;

public class SpawnManager : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;

    private void Awake()
    {
        var obj =  this.gameObject;
        obj.SetActive(true);
    }
    
    

    public override void OnSpawnServer(NetworkConnection connection)
    {
        // gameObject.scene здесь — это уже GameScene, а не Bootstrap
        NetworkObject obj = Instantiate(playerPrefab);
        Spawn(obj, connection, gameObject.scene);
    }
}
