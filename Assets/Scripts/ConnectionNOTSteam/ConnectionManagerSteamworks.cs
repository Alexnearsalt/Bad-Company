using System;
using FishNet.Managing;
using FishNet.Managing.Scened;
using UnityEngine;
using FishNet.Object;
using UnityEngine.Serialization;
using Steamworks;
using Steamworks.Data;


public class ConnectionManagerSteamworks : NetworkBehaviour
{
    [FormerlySerializedAs("networkManager")] [SerializeField]
    private NetworkManager _networkManager;
    

    private void Awake()
    {
 
    }

    private void Start()
    {
        
    }

    private void OnEnable()
    {
        SteamMatchmaking.OnLobbyInvite += OnLobbyInvite;
        SteamFriends.OnGameLobbyJoinRequested += OnGameLobbyJoinRequested;

    }

    private void OnDisable()
    {
        SteamMatchmaking.OnLobbyInvite -= OnLobbyInvite;
    }

    private void OnDestroy()
    {
        //SteamClient.Shutdown();
    }

    private void OnGameLobbyJoinRequested(Lobby lobby, SteamId id)
    {
        
    }

    private void OnLobbyInvite(Friend friend, Lobby lobby)
    {
        SteamMatchmaking.JoinLobbyAsync(lobby.Id);
    }

    private void StartHost()
    {
        _networkManager.ServerManager.StartConnection();
        _networkManager.ClientManager.StartConnection();
        _networkManager.ServerManager.OnServerConnectionState += OnServerConnectionState;
    }
    

    public void ConnectionClient()
    {
        try
        {
            _networkManager.ClientManager.StartConnection();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public void StartPlay()
    {
        
    }

    private void OnServerConnectionState(FishNet.Transporting.ServerConnectionStateArgs args)
    {
        if (args.ConnectionState == FishNet.Transporting.LocalConnectionState.Started)
        {
            _networkManager.ServerManager.OnServerConnectionState -= OnServerConnectionState;
            LoadScene();
        }
    }

    private void LoadScene()
    {
        SceneLoadData sld = new SceneLoadData("TestingWork");
        _networkManager.SceneManager.LoadGlobalScenes(sld);
    }
}