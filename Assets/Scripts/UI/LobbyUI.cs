using Steamworks;
using Steamworks.Data;
using UnityEngine;
using Zenject;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] private PlayerSlotUI[] slots;
    [SerializeField] private GameObject startButton;

    [Inject] private SteamLobbyManager lobbyManager;

    private void OnEnable()
    {
        if (lobbyManager == null)
            return;
        lobbyManager.LobbyEntered += OnLobbyEntered;
        lobbyManager.MemberJoined += OnMemberJoined;
        lobbyManager.MemberLeft += OnMemberLeft;
        lobbyManager.OwnerChanged += Refresh;
        lobbyManager.LeftLobby += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (lobbyManager == null)
            return;
        lobbyManager.LobbyEntered -= OnLobbyEntered;
        lobbyManager.MemberJoined -= OnMemberJoined;
        lobbyManager.MemberLeft -= OnMemberLeft;
        lobbyManager.OwnerChanged -= Refresh;
        lobbyManager.LeftLobby -= Refresh;
    }

    private void OnLobbyEntered(Lobby lobby) => Refresh();
    private void OnMemberJoined(Friend friend) => Refresh();
    private void OnMemberLeft(Friend friend) => Refresh(friend.Id.Value);
    private void Refresh() => Refresh(0);

    private void Refresh(ulong leaverId)
    {
        var i = 0;
        var isHost = false;
        if (lobbyManager.CurrentLobby.HasValue)
        {
            var lobby = lobbyManager.CurrentLobby.Value;
            isHost = lobbyManager.IsOwner;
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
