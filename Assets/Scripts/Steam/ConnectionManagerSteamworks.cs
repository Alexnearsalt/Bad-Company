using System;
using Steamworks;
using Steamworks.Data;
using UnityEngine;


public class ConnectionManagerSteamworks : MonoBehaviour
{
    [SerializeField] private int MaxPlayers = 2;
    [SerializeField] private SteamworksMenu SteamworksMenu;
    [SerializeField] private FishyFacepunch.FishyFacepunch FishyFacepunch;
    public Lobby? CurrentLobby { get; private set; }
    public static ConnectionManagerSteamworks Instance { get; private set; } = null;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (!SteamClient.IsValid)
            SteamClient.Init(appid: 480, asyncCallbacks: true);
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
        SteamFriends.OnGameLobbyJoinRequested += SteamFriends_OnGameLobbyJoinRequested;
    }

    private void OnDestroy()
    {
        SteamMatchmaking.OnLobbyCreated -= SteamMatchmaking_OnLobbyCreated;
        SteamMatchmaking.OnLobbyEntered -= SteamMatchmaking_OnLobbyEntered;
        SteamMatchmaking.OnLobbyMemberJoined -= SteamMatchmaking_OnLobbyJoined;
        SteamMatchmaking.OnLobbyMemberLeave -= SteamMatchmaking_OnLobbyLeave;
        SteamMatchmaking.OnLobbyInvite -= SteamMatchmaking_OnOnLobbyInvite;
        SteamMatchmaking.OnLobbyGameCreated -= SteamMatchmaking_OnOnLobbyGameCreated;
        SteamFriends.OnGameLobbyJoinRequested -= SteamFriends_OnGameLobbyJoinRequested;
    }

    public async void StartHost()
    {
        try
        {
            var lobby = await SteamMatchmaking.CreateLobbyAsync(MaxPlayers);
            CurrentLobby = lobby;
            lobby?.SetData("host", SteamClient.SteamId.ToString());
            lobby?.SetData("address", SteamClient.SteamId.ToString());
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    private void OnApplicationQuit()
    {
        try
        {
            SteamClient.Shutdown();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    public void Disconnect()
    {
        try
        {
            CurrentLobby?.Leave();
            CurrentLobby = null;
            Debug.Log($"CurrentLobby Value: {CurrentLobby.HasValue}");
            //SteamClient.Shutdown();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public void InviteFriends()
    {
        try
        {
            if (CurrentLobby != null)
                SteamFriends.OpenGameInviteOverlay(CurrentLobby.Value.Id);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public void StartClient(SteamId hostSteamId)
    {
        FishyFacepunch.SetClientAddress(hostSteamId.ToString());
        FishyFacepunch.StartConnection(false);
    }

    #region Steam Callbacks

    private async void SteamFriends_OnGameLobbyJoinRequested(Lobby lobby, SteamId steamId)
    {
        var enter = await lobby.Join();
        if (enter != RoomEnter.Success)
        {
            Debug.LogError($"Failed to join lobby: {enter}");
            return;
        }
    }

    public void SteamMatchmaking_OnLobbyCreated(Result result, Lobby lobby)
    {
        if (result != Result.OK) return;

        SteamworksMenu.AddingToFriendsList(lobby);
        Debug.Log($"Lobby Created {lobby.Data}");
    }

    private void SteamMatchmaking_OnLobbyEntered(Lobby lobby)
    {
        
        if (lobby.Owner.Id == SteamClient.SteamId) return;
        
        var hostSteamId = lobby.GetData("host");
        var address = lobby.GetData("address");

        if (string.IsNullOrEmpty(hostSteamId)) return;

        FishyFacepunch.SetClientAddress(address);
        FishyFacepunch.StartConnection(false);
        SteamworksMenu.AddingToFriendsList(lobby);
    }

    private void SteamMatchmaking_OnLobbyJoined(Lobby lobby, Friend friend)
    {
        Debug.Log($"Lobby Joined {lobby.Id}, Friend {friend.Name}");
    }

    private void SteamMatchmaking_OnLobbyLeave(Lobby lobby, Friend friend)
    {
        Debug.Log($"Lobby Leave {lobby.Id}, Friend {friend.Name} ");
    }

    private void SteamMatchmaking_OnOnLobbyGameCreated(Lobby lobby, uint arg2, ushort arg3, SteamId steamId)
    {
        Debug.Log($"Lobby Created {lobby.Id}, arg2: {arg2}, arg3: {arg3}, SteamId: {steamId} ");
    }

    private void SteamMatchmaking_OnOnLobbyInvite(Friend friend, Lobby lobby)
    {
        Debug.Log($"You invite from {friend.Id},Lobby: {lobby.Id}");
        
    }

    #endregion
}