using System.Collections.Generic;
using Steamworks;
using Steamworks.Data;
using UnityEngine;
using Zenject;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] private PlayerSlotUI[] slots;
    [SerializeField] private GameObject startButton;

    [Inject] private SteamLobbyManager lobbyManager;
    private readonly Dictionary<ulong, int> volumes = new();

    private void OnEnable()
    {
        if (lobbyManager == null)
            return;

        foreach (var slot in slots)
            if (slot != null)
                slot.VolumeChanged += OnVolumeChanged;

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

        foreach (var slot in slots)
            if (slot != null)
                slot.VolumeChanged -= OnVolumeChanged;

        lobbyManager.LobbyEntered -= OnLobbyEntered;
        lobbyManager.MemberJoined -= OnMemberJoined;
        lobbyManager.MemberLeft -= OnMemberLeft;
        lobbyManager.OwnerChanged -= Refresh;
        lobbyManager.LeftLobby -= Refresh;
    }

    private void OnLobbyEntered(Lobby lobby) => Refresh();
    private void OnMemberJoined(Friend friend) => Refresh();
    private void OnVolumeChanged(ulong id, int percent) => volumes[id] = percent;

    private void OnMemberLeft(Friend friend)
    {
        volumes.Remove(friend.Id.Value);
        Refresh(friend.Id.Value);
    }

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
                if (member.Id.Value == leaverId)
                    continue;
                while (i < slots.Length && slots[i] == null)
                    i++;
                if (i >= slots.Length)
                    break;

                slots[i].gameObject.SetActive(true);
                slots[i].Setup(member, volumes.TryGetValue(member.Id.Value, out var volume) ? volume : 100);
                i++;
            }
        }
        else
            volumes.Clear();

        startButton.SetActive(isHost);
        for (; i < slots.Length; i++)
            if (slots[i] != null)
                slots[i].gameObject.SetActive(false);
    }
}
