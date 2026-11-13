using FishNet;
using Steamworks;
using Steamworks.Data;
using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class SteamLobbyManager : MonoBehaviour
{
    [SerializeField] private int maxPlayers = 4;
    private Lobby? currentLobby;
    private SteamId hostId;
    public event Action<Lobby> LobbyEntered;
    public event Action<Friend> MemberJoined;
    public event Action<Friend> MemberLeft;
    public event Action LeftLobby;

    public Lobby? CurrentLobby => currentLobby;

    public static SteamLobbyManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null) 
            return;
        Instance = this;
    }

    public void OnEnable()
    {
        SteamMatchmaking.OnLobbyCreated += OnLobbyCreated;
        SteamMatchmaking.OnLobbyEntered += OnLobbyEntered;
        SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoined;
        SteamMatchmaking.OnLobbyMemberLeave += OnLobbyMemberLeave;
        SteamMatchmaking.OnLobbyMemberDisconnected += OnLobbyMemberDisconnected;
    }

    public void OnDisable()
    {
        SteamMatchmaking.OnLobbyCreated -= OnLobbyCreated;
        SteamMatchmaking.OnLobbyEntered -= OnLobbyEntered;
        SteamMatchmaking.OnLobbyMemberJoined -= OnLobbyMemberJoined;
        SteamMatchmaking.OnLobbyMemberLeave -= OnLobbyMemberLeave;
        SteamMatchmaking.OnLobbyMemberDisconnected -= OnLobbyMemberDisconnected;
    }

    public async void CreateLobby()
    {
        if (currentLobby.HasValue)
            return;
        try
        {
            var result = await SteamMatchmaking.CreateLobbyAsync(maxPlayers);
            if (!result.HasValue)
            {
                Debug.Log("Не удалось создать лобби");
                return;
            }
            currentLobby = result.Value;
            currentLobby.Value.SetFriendsOnly();
            currentLobby.Value.SetJoinable(true);
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public async void JoinLobby(SteamId lobbyId)
    {
        if (currentLobby.HasValue && currentLobby.Value.Id == lobbyId)
            return;
        LeaveLobby();
        try
        {
            var result = await SteamMatchmaking.JoinLobbyAsync(lobbyId);
            if (!result.HasValue)
            {
                Debug.Log("Не удалось присоединиться");
                return;
            }
            currentLobby = result.Value;
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public void LeaveLobby()
    {
        hostId = default;
        if (InstanceFinder.IsClientStarted)
        {
            InstanceFinder.ClientManager.StopConnection();
            Debug.Log("Client stopped");
        }

        if (InstanceFinder.IsServerStarted)
        {
            InstanceFinder.ServerManager.StopConnection(true);
            Debug.Log("Server stopped");
        }

        if (!currentLobby.HasValue)
            return;
        currentLobby.Value.Leave();
        currentLobby = null;
    }

    private void OnLobbyCreated(Result result, Lobby lobby)
    {
        if (result != Result.OK) 
            return;
        Debug.Log("Запускаем сервер");
        InstanceFinder.ServerManager.StartConnection();
        InstanceFinder.ClientManager.StartConnection(SteamClient.SteamId.ToString());
    }

    private void OnLobbyEntered(Lobby lobby)
    {
        currentLobby = lobby;
        LobbyEntered?.Invoke(lobby);
        if (lobby.Owner.Id == SteamClient.SteamId)
            return;
        hostId = lobby.Owner.Id;
        InstanceFinder.ClientManager.StartConnection(lobby.Owner.Id.ToString());

    }

    private void OnLobbyMemberJoined(Lobby lobby, Friend friend)
    {
        MemberJoined?.Invoke(friend);
    }

    private void OnLobbyMemberLeave(Lobby lobby, Friend friend)
    {
        OnMemberGone(friend);
    }

    private void OnLobbyMemberDisconnected(Lobby lobby, Friend friend)
    {
        OnMemberGone(friend);
    }

    private void OnMemberGone(Friend friend)
    {
        if (hostId.Value != 0 && friend.Id == hostId)
        {
            LeaveLobby();
            LeftLobby?.Invoke();
            return;
        }
        MemberLeft?.Invoke(friend);
    }
}