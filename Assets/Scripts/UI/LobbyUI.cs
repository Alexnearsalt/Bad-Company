using Steamworks;
using Steamworks.Data;
using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] private PlayerSlotUI[] slots;
    [SerializeField] private GameObject startButton;

    private static SteamLobbyManager lobbyManager => SteamLobbyManager.Instance;

    private void OnEnable()
    {
        lobbyManager.LobbyEntered += OnLobbyEntered;
        lobbyManager.MemberJoined += OnMemberJoined;
        lobbyManager.MemberLeft += OnMemberLeft;
        Refresh(0);
    }

    private void OnDisable()
    {
        if (lobbyManager == null)
            return;
        lobbyManager.LobbyEntered -= OnLobbyEntered;
        lobbyManager.MemberJoined -= OnMemberJoined;
        lobbyManager.MemberLeft -= OnMemberLeft;
    }

    private void OnLobbyEntered(Lobby lobby) => Refresh(0);
    private void OnMemberJoined(Friend friend) => Refresh(0);
    private void OnMemberLeft(Friend friend) => Refresh(friend.Id.Value);

    private void Refresh(ulong leaverId)
    {
        var i = 0;
        var isHost = false;
        if (lobbyManager.CurrentLobby.HasValue)
        {
            var lobby = lobbyManager.CurrentLobby.Value;
            isHost = lobby.Owner.Id == SteamClient.SteamId;
            foreach (var member in lobby.Members)
            {
                if (i >= slots.Length)
                    break;
                if (member.Id.Value == leaverId)
                    continue;
                slots[i].gameObject.SetActive(true);
                slots[i].Setup(member, member.Id == lobby.Owner.Id);
                i++;
            }
        }
        startButton.SetActive(isHost);
        for (; i < slots.Length; i++)
            slots[i].gameObject.SetActive(false);
    }
}