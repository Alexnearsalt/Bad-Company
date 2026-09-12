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
    [SerializeField] private SteamworksMenu SteamworksMenu;
    public Lobby? CurrentLobby { get; private set; }
    public static ConnectionManagerSteamworks Instance { get; private set; } = null;

    private Transport transport = null;

    private void Awake()
    {
        if (!SteamClient.IsValid)
        {
            SteamClient.Init(appid: 480, asyncCallbacks: true);
        }
        transport = GetComponent<Transport>();
        
    }

    private void Update()
    {
        
        SteamClient.RunCallbacks();
    }

    private void OnEnable()
    {
        SteamMatchmaking.OnLobbyCreated += SteamMatchmaking_OnLobbyCreated;
        SteamMatchmaking.OnLobbyEntered += SteamMatchmaking_OnLobbyEntered;
        SteamMatchmaking.OnLobbyMemberJoined += SteamMatchmaking_OnLobbyJoined;
        SteamMatchmaking.OnLobbyMemberLeave += SteamMatchmaking_OnLobbyLeave;
        SteamMatchmaking.OnLobbyInvite += SteamMatchmaking_OnOnLobbyInvite;
        SteamMatchmaking.OnLobbyGameCreated += SteamMatchmaking_OnOnLobbyGameCreated;
        SteamFriends.OnGameLobbyJoinRequested += SteamFriendsOnOnGameLobbyJoinRequested;
    }

    private void OnDestroy()
    {
        SteamMatchmaking.OnLobbyCreated -= SteamMatchmaking_OnLobbyCreated;
        SteamMatchmaking.OnLobbyEntered -= SteamMatchmaking_OnLobbyEntered;
        SteamMatchmaking.OnLobbyMemberJoined -= SteamMatchmaking_OnLobbyJoined;
        SteamMatchmaking.OnLobbyMemberLeave -= SteamMatchmaking_OnLobbyLeave;
        SteamMatchmaking.OnLobbyInvite -= SteamMatchmaking_OnOnLobbyInvite;
        SteamMatchmaking.OnLobbyGameCreated -= SteamMatchmaking_OnOnLobbyGameCreated;
    }

    public async void StartHost()
    {
        if (NetworkManager == null) return;


        CurrentLobby = await SteamMatchmaking.CreateLobbyAsync(MaxPlayers);
        if (!NetworkManager.ServerManager.Started)
        {
            NetworkManager.ServerManager.StartConnection();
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
    }

    private void SteamMatchmaking_OnLobbyCreated(Result result, Lobby lobby)
    {
       // Debug.Log($"SteamMatchmaking_OnLobbyCreated. Result: {result}, LobbyID: {lobby.Id}");
        SteamworksMenu.AddingToFriendsList(lobby);
    }

    private void SteamMatchmaking_OnLobbyEntered(Lobby lobby)
    {
        //Debug.Log($"You Lobby Entered {lobby.Id}");
        SteamworksMenu.AddingToFriendsList(lobby);
    }

    private void SteamMatchmaking_OnLobbyJoined(Lobby lobby, Friend friend)
    {
        //Debug.Log($"Lobby Joined {lobby.Id}, Friend {friend.Name}");
    }

    private void SteamMatchmaking_OnLobbyLeave(Lobby lobby, Friend friend)
    {
       // Debug.Log($"LobbyLeave {lobby.Id}, Friend {friend.Name} ");
    }

    private void SteamMatchmaking_OnOnLobbyGameCreated(Lobby lobby, uint arg2, ushort arg3, SteamId steamId)
    {
        //Debug.Log($"Lobby Created {lobby.Id}, arg2: {arg2}, arg3: {arg3}, SteamId: {steamId} ");
    }

    private void SteamMatchmaking_OnOnLobbyInvite(Friend friend, Lobby lobby)
    {
       // Debug.Log($"You goi invite from {friend.Id},Lobby: {lobby.Id}");
    }

    #endregion
}