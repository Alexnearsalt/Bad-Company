using System;
using FishNet;
using FishNet.Managing.Scened;
using FishNet.Transporting;
using Steamworks;
using UnityEngine;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

[DefaultExecutionOrder(-100)]
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private SteamLobbyManager lobbyManager;
    [SerializeField] private string menuScene = "ConnectionSceneSteam";
    private SceneLoadData pendingLoad;

    public string MenuScene => menuScene;
    public bool InGame { get; private set; }
    public event Action<bool> InGameChanged;

    private void Awake()
    {
        if (Instance != null) 
            return;
        Instance = this;
    }

    private void Start()
    {
        if (Instance != this) 
            return;
        InstanceFinder.ClientManager.OnClientConnectionState += OnClientState;
        InstanceFinder.SceneManager.OnLoadEnd += OnSceneLoadEnd;
    }

    private void OnDestroy()
    {
        if (Instance == this && InstanceFinder.NetworkManager != null)
            InstanceFinder.ClientManager.OnClientConnectionState -= OnClientState;
    }

    private void OnSceneLoadEnd(SceneLoadEndEventArgs args)
    {
        if (!InGame && args.LoadedScenes.Length > 0) 
            SetInGame(true);
    }

    public void Load(string sceneName)
    {
        var nm = InstanceFinder.NetworkManager;
        var sld = new SceneLoadData(sceneName) { ReplaceScenes = ReplaceOption.All };
        SetInGame(true);
        if (nm.IsServerStarted)
        {
            nm.SceneManager.LoadGlobalScenes(sld);
            return;
        }
        pendingLoad = sld;
        nm.ClientManager.OnAuthenticated += OnClientAuthenticated;
        nm.ServerManager.StartConnection();
        nm.ClientManager.StartConnection(SteamClient.SteamId.ToString());
    }

    private void OnClientAuthenticated()
    {
        var nm = InstanceFinder.NetworkManager;
        nm.ClientManager.OnAuthenticated -= OnClientAuthenticated;
        if (pendingLoad == null) 
            return;
        var sld = pendingLoad;
        pendingLoad = null;
        nm.SceneManager.LoadGlobalScenes(sld);
    }

    public void GoToMenu()
    {
        if (!InGame) 
            return;
        SetInGame(false);
        lobbyManager.LeaveLobby();
        UnitySceneManager.LoadScene(menuScene);
    }

    private void OnClientState(ClientConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Stopped)
            GoToMenu();
    }

    private void SetInGame(bool value)
    {
        InGame = value;
        InGameChanged?.Invoke(value);
    }
}