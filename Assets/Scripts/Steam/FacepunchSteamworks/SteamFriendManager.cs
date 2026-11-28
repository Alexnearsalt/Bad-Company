using Steamworks;
using Steamworks.Data;
using UnityEngine;

public class SteamFriendManager : MonoBehaviour
{
    [SerializeField] private SteamLobbyManager lobbyManager;

    public void OnEnable()
    {
        SteamFriends.OnGameLobbyJoinRequested += OnGameLobbyJoinRequested;
        SteamMatchmaking.OnLobbyInvite += OnLobbyInvite;
    }

    public void OnDisable()
    {
        SteamFriends.OnGameLobbyJoinRequested -= OnGameLobbyJoinRequested;
        SteamMatchmaking.OnLobbyInvite -= OnLobbyInvite;
    }

    private void OnGameLobbyJoinRequested(Lobby lobby, SteamId steamId)
    {
        SteamLobbyManager.Instance.JoinLobby(lobby.Id);

    }

    private void OnLobbyInvite(Friend friend, Lobby lobby)
    {
        Debug.Log($"Инвайт от {friend.Name}");
    }
}