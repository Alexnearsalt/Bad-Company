using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Object;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;

    private Transform[] spawnPoints;
    private NetworkManager nm;
    private readonly HashSet<NetworkConnection> spawned = new();

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => InstanceFinder.NetworkManager != null);
        nm = InstanceFinder.NetworkManager;

        // на чистом клиенте спавнить нечего
        if (!nm.IsServerStarted) yield break;

        // точки спавна берём из этой же сцены, вручную назначать не нужно
        spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None)
            .Where(p => p.gameObject.scene == gameObject.scene)
            .OrderBy(p => p.name)
            .Select(p => p.transform)
            .ToArray();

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
        if (spawnPoints.Length > 0)
        {
            var point = spawnPoints[(spawned.Count - 1) % spawnPoints.Length];
            pos = point.position;
            rot = point.rotation;
        }
        else
        {
            Debug.LogWarning("[Spawn] В сцене нет ни одного SpawnPoint, спавним в позиции спавнера");
            pos = transform.position;
            rot = Quaternion.identity;
        }

        Debug.Log($"[Spawn] points={spawnPoints.Length}, pos={pos}");

        var nob = Instantiate(playerPrefab, pos, rot);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(nob.gameObject, gameObject.scene);
        nm.ServerManager.Spawn(nob, conn);
    }
}