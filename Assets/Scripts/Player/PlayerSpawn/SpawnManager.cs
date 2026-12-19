using System.Collections.Generic;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Object;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;

    [Zenject.Inject] private NetworkManager nm;
    [Zenject.Inject] private List<SpawnPoint> spawnPoints;
    private readonly HashSet<NetworkConnection> spawned = new();

    private void Start()
    {
        if (nm == null || !nm.IsServerStarted)
            return;

        spawnPoints.RemoveAll(point => !point.gameObject.activeInHierarchy);
        spawnPoints.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.CurrentCulture));

        nm.SceneManager.OnClientPresenceChangeEnd += OnPresenceChanged;

        // те, кто уже в этой сцене
        foreach (var conn in nm.ServerManager.Clients.Values)
        {
            if (conn.Scenes.Contains(gameObject.scene))
                SpawnFor(conn);
        }
    }

    private void OnDestroy()
    {
        if (nm != null)
            nm.SceneManager.OnClientPresenceChangeEnd -= OnPresenceChanged;
    }

    private void OnPresenceChanged(ClientPresenceChangeEventArgs args)
    {
        if (!args.Added) return;
        if (args.Scene != gameObject.scene) return;
        SpawnFor(args.Connection);
    }

    private void SpawnFor(NetworkConnection conn)
    {
        if (!spawned.Add(conn)) return; // защита от дублей

        Debug.Log($"[Spawn] conn={conn.ClientId} spawner={GetInstanceID()} " +
             $"scene={gameObject.scene.name}/{gameObject.scene.handle}\n{System.Environment.StackTrace}");

        Vector3 pos;
        Quaternion rot;
        if (spawnPoints.Count > 0)
        {
            var point = spawnPoints[(spawned.Count - 1) % spawnPoints.Count].transform;
            pos = point.position;
            rot = point.rotation;
        }
        else
        {
            Debug.LogWarning("[Spawn] В сцене нет ни одного SpawnPoint, спавним в позиции спавнера");
            pos = transform.position;
            rot = Quaternion.identity;
        }

        Debug.Log($"[Spawn] points={spawnPoints.Count}, pos={pos}");

        var nob = Instantiate(playerPrefab, pos, rot);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(nob.gameObject, gameObject.scene);
        nm.ServerManager.Spawn(nob, conn);
    }
}