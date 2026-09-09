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
    [SerializeField] private NetworkManager networkManager;

    [SerializeField] private int maxPlayers = 2;
    [SerializeField] private GameObject dontDestroyObject;
    public Action OnCreateLobbySteam;
    public Lobby? Lobby { get; private set; }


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
            networkManager.ClientManager.StartConnection();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public void StartPlay()
    {
        networkManager.ServerManager.StartConnection();
        networkManager.ClientManager.StartConnection();
        networkManager.ServerManager.OnServerConnectionState += OnServerConnectionState;
    }


    private void OnServerConnectionState(FishNet.Transporting.ServerConnectionStateArgs args)
    {
        if (args.ConnectionState == FishNet.Transporting.LocalConnectionState.Started)
        {
            networkManager.ServerManager.OnServerConnectionState -= OnServerConnectionState;
            LoadScene();
        }
    }

    private void LoadScene()
    {
        SceneLoadData sld = new SceneLoadData("TestingWork");
        networkManager.SceneManager.LoadGlobalScenes(sld);
    }

    public async void CreateLobby()
    {
        var lobby = await SteamMatchmaking.CreateLobbyAsync(maxMembers: maxPlayers);
        if (lobby.HasValue) Lobby = lobby ?? default(Lobby);
        OnCreateLobbySteam.Invoke();
    }

    public void DestroyLobby()
    {
        SteamClient.Shutdown();
        Debug.Log($" SteamClient.Shutdown");
    }
    
}