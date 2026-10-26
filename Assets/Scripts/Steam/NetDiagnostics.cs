using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Transporting;
using UnityEngine;

/// <summary>
/// Временная диагностика. Вешается на любой объект бутстрапа, после починки удалить.
/// В каждой строке время с запуска игры, чтобы было видно, сколько клиент жил на каждом шаге.
/// </summary>
public class NetDiagnostics : MonoBehaviour
{
    [SerializeField] private NetworkManager networkManager;

    private void Start()
    {
        networkManager.ClientManager.OnClientConnectionState += OnClientState;
        networkManager.ClientManager.OnAuthenticated += OnClientAuthenticated;
        networkManager.ServerManager.OnServerConnectionState += OnServerState;
        networkManager.ServerManager.OnRemoteConnectionState += OnRemoteState;
        networkManager.ServerManager.OnAuthenticationResult += OnServerAuth;
        networkManager.SceneManager.OnLoadStart += OnLoadStart;
        networkManager.SceneManager.OnLoadEnd += OnLoadEnd;
        networkManager.SceneManager.OnClientLoadedStartScenes += OnLoadedStartScenes;
    }

    private void OnDestroy()
    {
        if (networkManager == null)
            return;
        networkManager.ClientManager.OnClientConnectionState -= OnClientState;
        networkManager.ClientManager.OnAuthenticated -= OnClientAuthenticated;
        networkManager.ServerManager.OnServerConnectionState -= OnServerState;
        networkManager.ServerManager.OnRemoteConnectionState -= OnRemoteState;
        networkManager.ServerManager.OnAuthenticationResult -= OnServerAuth;
        networkManager.SceneManager.OnLoadStart -= OnLoadStart;
        networkManager.SceneManager.OnLoadEnd -= OnLoadEnd;
        networkManager.SceneManager.OnClientLoadedStartScenes -= OnLoadedStartScenes;
    }

    private static void Log(string message) =>
        Debug.Log($"[Net {Time.realtimeSinceStartup:F1}s] {message}");

    private void OnClientState(ClientConnectionStateArgs args) => Log($"Client state: {args.ConnectionState}");
    private void OnClientAuthenticated() => Log("Client authenticated");
    private void OnServerState(ServerConnectionStateArgs args) => Log($"Server state: {args.ConnectionState}");
    private void OnRemoteState(NetworkConnection conn, RemoteConnectionStateArgs args) =>
        Log($"Remote client {conn.ClientId}: {args.ConnectionState}");
    private void OnServerAuth(NetworkConnection conn, bool ok) => Log($"Server auth: client {conn.ClientId}, ok={ok}");
    private void OnLoadStart(SceneLoadStartEventArgs args) => Log("Scene load start");
    private void OnLoadEnd(SceneLoadEndEventArgs args) => Log("Scene load end");
    private void OnLoadedStartScenes(NetworkConnection conn, bool asServer) =>
        Log($"Loaded start scenes: client {conn.ClientId}, asServer={asServer}");
}