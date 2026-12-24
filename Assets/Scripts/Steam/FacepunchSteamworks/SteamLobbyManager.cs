using System;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class SteamLobbyManager : MonoBehaviour
{
    private const string GameHostKey = "game_host";
    [SerializeField] private int maxPlayers = 4;
    private SteamId owner;
    private bool cancelEntry;

    public Lobby? CurrentLobby { get; private set; }
    public bool IsEntering { get; private set; }
    public bool IsOwner => CurrentLobby.HasValue && CurrentLobby.Value.Owner.Id == SteamClient.SteamId;

    public event Action<Lobby> LobbyEntered;
    public event Action<Friend> MemberJoined;
    public event Action<Friend> MemberLeft;
    public event Action OwnerChanged;
    public event Action<SteamId> GameStarted;
    public event Action LeftLobby;

    private void OnEnable()
    {
        SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoined;
        SteamMatchmaking.OnLobbyMemberLeave += OnMemberGone;
        SteamMatchmaking.OnLobbyMemberDisconnected += OnMemberGone;
        SteamMatchmaking.OnLobbyDataChanged += OnLobbyDataChanged;
    }

    private void OnDisable()
    {
        SteamMatchmaking.OnLobbyMemberJoined -= OnLobbyMemberJoined;
        SteamMatchmaking.OnLobbyMemberLeave -= OnMemberGone;
        SteamMatchmaking.OnLobbyMemberDisconnected -= OnMemberGone;
        SteamMatchmaking.OnLobbyDataChanged -= OnLobbyDataChanged;
        cancelEntry = true;
    }

    public void CreateLobby() => EnterLobby(null);
    public void JoinLobby(Lobby invitation) => EnterLobby(invitation);

    private async void EnterLobby(Lobby? invitation)
    {
        if (IsEntering || CurrentLobby.HasValue || !SteamClient.IsValid)
            return;

        IsEntering = true;
        cancelEntry = false;
        Lobby? result = null;
        try
        {
            if (invitation.HasValue)
            {
                var status = await invitation.Value.Join();
                if (status != RoomEnter.Success)
                {
                    Debug.LogWarning($"Steam отказал во входе в лобби ({status})");
                    return;
                }
                result = invitation;
            }
            else
            {
                result = await SteamMatchmaking.CreateLobbyAsync(maxPlayers);
                if (!result.HasValue)
                {
                    Debug.LogWarning("Не удалось создать лобби Steam");
                    return;
                }
            }

            if (cancelEntry || !SteamClient.IsValid)
                return;

            var lobby = result.Value;
            if (!invitation.HasValue)
            {
                lobby.SetFriendsOnly();
                lobby.SetJoinable(true);
            }
            owner = lobby.Owner.Id;
            CurrentLobby = lobby;
            result = null;
            NotifyLobbyEntered(lobby);
            OnLobbyDataChanged(lobby);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            IsEntering = false;
            if (result.HasValue && SteamClient.IsValid)
                result.Value.Leave();
        }
    }

    private void NotifyLobbyEntered(Lobby lobby)
    {
        var handlers = LobbyEntered;
        if (handlers == null)
            return;

        foreach (Action<Lobby> handler in handlers.GetInvocationList())
        {
            try
            {
                handler(lobby);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }
    }

    public bool PublishGameHost()
    {
        return IsOwner && CurrentLobby.Value.SetData(GameHostKey, SteamClient.SteamId.ToString());
    }

    public void LeaveLobby()
    {
        cancelEntry = true;
        if (!CurrentLobby.HasValue)
            return;

        var lobby = CurrentLobby.Value;
        CurrentLobby = null;
        owner = default;
        if (SteamClient.IsValid)
            lobby.Leave();
        LeftLobby?.Invoke();
    }

    private bool IsCurrent(Lobby lobby) => CurrentLobby.HasValue && CurrentLobby.Value.Id == lobby.Id;

    private void OnLobbyDataChanged(Lobby lobby)
    {
        if (!IsCurrent(lobby))
            return;

        if (owner != lobby.Owner.Id)
        {
            owner = lobby.Owner.Id;
            OwnerChanged?.Invoke();
        }

        // После передачи лобби Steam может ещё хранить ID прежнего хоста.
        if (owner.Value != 0 && owner != SteamClient.SteamId && lobby.GetData(GameHostKey) == owner.ToString())
            GameStarted?.Invoke(owner);
    }

    private void OnLobbyMemberJoined(Lobby lobby, Friend friend)
    {
        if (IsCurrent(lobby))
            MemberJoined?.Invoke(friend);
    }

    private void OnMemberGone(Lobby lobby, Friend friend)
    {
        if (!IsCurrent(lobby))
            return;
        if (friend.Id == SteamClient.SteamId)
            LeaveLobby();
        else
            MemberLeft?.Invoke(friend);
    }
}
