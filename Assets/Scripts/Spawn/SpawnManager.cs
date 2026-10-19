using System;
using FishNet;
using FishNet.Connection;
using UnityEngine;
using FishNet.Object;
using FishNet.Transporting;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class SpawnManager : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;
    [SerializeField] private SceneLoader sceneLoader;

    public override void OnStartServer()
    {
        base.OnStartServer();
        InstanceFinder.ServerManager.OnRemoteConnectionState += OnRemoteConnectionState;
    }

    public override void OnStopServer()
    {
        if (InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.OnRemoteConnectionState -= OnRemoteConnectionState;
        base.OnStopServer();
    }

    private void OnRemoteConnectionState(NetworkConnection conn, RemoteConnectionStateArgs args)
    {
        if (args.ConnectionState == RemoteConnectionState.Started)
            SpawnPlayer(conn);
    }

    private void SpawnPlayer(NetworkConnection conn)
    {
        var pos = new Vector3();
        try
        {
            pos = FindAnyObjectByType<SpawnPoint>().transform.position;
        }
        catch (Exception e)
        {
            pos = new Vector3(0, 0, 0);
        }
        NetworkObject nob = Instantiate(playerPrefab, pos, Quaternion.identity);
        InstanceFinder.ServerManager.Spawn(nob, conn);
    }
}