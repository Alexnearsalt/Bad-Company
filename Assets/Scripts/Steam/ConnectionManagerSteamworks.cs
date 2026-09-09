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

    [SerializeField] private int maxPlayers = 2;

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
        SteamClient.Shutdown();
    }

    private void OnGameLobbyJoinRequested(Lobby lobby, SteamId id)
    {
        
    }

    private void OnLobbyInvite(Friend friend, Lobby lobby)
    {
        SteamMatchmaking.JoinLobbyAsync(lobby.Id);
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
        _networkManager.ServerManager.StartConnection();
        _networkManager.ClientManager.StartConnection();
        _networkManager.ServerManager.OnServerConnectionState += OnServerConnectionState;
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
    
    public async void CreateLobby()
    {
        Debug.Log("Creating lobby button");
        var lobbyResult = await SteamMatchmaking.CreateLobbyAsync(maxMembers: maxPlayers);
        if (lobbyResult.HasValue)
        {
            var lobby = lobbyResult;
            Debug.Log($"Lobby created! ID: {lobby.Value}, lobby ID: {lobby.Value.Id}");
        }
    }

    public void DestroyLobby()
    {
        SteamClient.Shutdown();
        Debug.Log($" SteamClient.Shutdown");
    }
    
}