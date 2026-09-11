using System;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Transporting;
using Steamworks;
using Steamworks.Data;
using UnityEngine;


public class ConnectionManagerSteamworks : NetworkBehaviour
{
    [SerializeField] private NetworkManager NetworkManager;
    [SerializeField] private int MaxPlayers = 2;
    public Lobby? CurrentLobby { get; private set; }
    public static ConnectionManagerSteamworks Instance { get; private set; } = null;

    private Transport transport = null;

    private void Awake()
    {
        if (!SteamClient.IsValid)
        {
            SteamClient.Init(appid: 480, asyncCallbacks: true);
        }
    }

    private void Start()
    {
        transport = GetComponent<Transport>();
        SteamMatchmaking.OnLobbyCreated += SteamMatchmaking_OnLobbyCreated;
        SteamMatchmaking.OnLobbyEntered += SteamMatchmaking_OnLobbyEntered;
        SteamMatchmaking.OnLobbyMemberJoined += SteamMatchmaking_OnLobbyJoined;
        SteamMatchmaking.OnLobbyMemberLeave += SteamMatchmaking_OnLobbyLeave;
        SteamMatchmaking.OnLobbyInvite += SteamMatchmakingOnOnLobbyInvite;
        SteamMatchmaking.OnLobbyGameCreated += SteamMatchmakingOnOnLobbyGameCreated;
        SteamFriends.OnGameLobbyJoinRequested += SteamFriendsOnOnGameLobbyJoinRequested;
    }

    private void OnDestroy()
    {
        SteamMatchmaking.OnLobbyCreated -= SteamMatchmaking_OnLobbyCreated;
        SteamMatchmaking.OnLobbyEntered -= SteamMatchmaking_OnLobbyEntered;
        SteamMatchmaking.OnLobbyMemberJoined -= SteamMatchmaking_OnLobbyJoined;
        SteamMatchmaking.OnLobbyMemberLeave -= SteamMatchmaking_OnLobbyLeave;
        SteamMatchmaking.OnLobbyInvite -= SteamMatchmakingOnOnLobbyInvite;
        SteamMatchmaking.OnLobbyGameCreated -= SteamMatchmakingOnOnLobbyGameCreated;
    }

    public async void StartHost()
    {
        if (NetworkManager == null) return;


        CurrentLobby = await SteamMatchmaking.CreateLobbyAsync(MaxPlayers);
        if (!NetworkManager.ServerManager.Started)
        {
            NetworkManager.ServerManager.StartConnection();
        }

        

        if (CurrentLobby.HasValue)
        {
            Debug.Log($"Created lobby. LobbyID: {CurrentLobby.Value.Id},Lobby Owner: {CurrentLobby.Value.Owner}");
        }
        else
        {
            Debug.Log($"CurrentLobby Value: {CurrentLobby.HasValue}");
        }
    }

    public void Disconnect()
    {
        CurrentLobby?.Leave();
        CurrentLobby = null;
        Debug.Log($"CurrentLobby Value: {CurrentLobby.HasValue}");
        if (NetworkManager == null) return;

        if (NetworkManager.IsServer)
        {
            NetworkManager.ServerManager.StopConnection(true);
        }
        else if (NetworkManager.IsClient)
            NetworkManager.ClientManager.StopConnection();

        //SteamClient.Shutdown();
    }

    #region Steam Callbacks

    private void SteamFriendsOnOnGameLobbyJoinRequested(Lobby lobby, SteamId steamId)
    {
        throw new NotImplementedException();
    }


    private void SteamMatchmaking_OnLobbyCreated(Result result, Lobby lobby)
    {
        Debug.Log($"SteamMatchmaking_OnLobbyCreated. Result: {result}, LobbyID: {lobby.Id}");
    }

    private void SteamMatchmaking_OnLobbyEntered(Lobby lobby)
    {
        Debug.Log($"You goi invite from {lobby.Id}");
    }

    private void SteamMatchmaking_OnLobbyJoined(Lobby lobby, Friend friend)
    {
    }

    private void SteamMatchmaking_OnLobbyLeave(Lobby lobby, Friend friend)
    {
    }

    private void SteamMatchmakingOnOnLobbyGameCreated(Lobby lobby, uint arg2, ushort arg3, SteamId steamId)
    {
    }

    private void SteamMatchmakingOnOnLobbyInvite(Friend friend, Lobby lobby)
    {
        Debug.Log($"You goi invite from {friend.Id}");
    }

    #endregion
}