using Steamworks;
using Steamworks.Data;
using UnityEngine;
using Zenject;

public class SteamFriendManager : MonoBehaviour
{
    [Inject] private NetworkSession session;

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
        session?.JoinLobby(lobby);
    }

    private void OnLobbyInvite(Friend friend, Lobby lobby)
    {
        Debug.Log($"Инвайт от {friend.Name}");
    }
}
