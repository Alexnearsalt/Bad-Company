using Steamworks;
using Steamworks.Data;
using UnityEngine;
using Zenject;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] private PlayerSlotUI[] slots;

    [Inject] private SteamLobbyManager lobbyManager;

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
        if (lobbyManager.CurrentLobby.HasValue)
        {
            var lobby = lobbyManager.CurrentLobby.Value;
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
        for (; i < slots.Length; i++)
            slots[i].gameObject.SetActive(false);
    }
}