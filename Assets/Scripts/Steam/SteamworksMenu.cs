using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using System.Linq;
using JetBrains.Annotations;

public class SteamworksMenu : MonoBehaviour
{
    [SerializeField] private ConnectionManagerSteamworks ConnectionManagerSteamworks;
    [SerializeField] private GameObject PanelPrefab;
    [SerializeField] private PanelPlayer PanelPlayer;
    private List<GameObject> _playersFriendsList = new List<GameObject>();
    

    private void OnEnable()
    {
        ConnectionManagerSteamworks.OnCreateLobbySteam += CreateLobbySteam;
    }

    private void OnDisable()
    {
        ConnectionManagerSteamworks.OnCreateLobbySteam -= CreateLobbySteam;
    }

    private void CreateLobbySteam()
    {
        _playersFriendsList.Add(PanelPrefab);
        if (ConnectionManagerSteamworks.Lobby == null) return;
        foreach (var friend in ConnectionManagerSteamworks.Lobby.Value.Members)
        {
            string playerName = friend.Name;
            var SteamID = friend.Id;
            bool isMe = friend.IsMe;
            PanelPlayer.ChangePlayerName(playerName);
            Debug.Log($"playerName: {playerName}, SteamID: {SteamID}, isMe: {isMe}");
        }
    }



    public void ShowFriendsList()
    {
        
        Debug.Log($"{ConnectionManagerSteamworks.Lobby.Value.MemberCount}");

        foreach (var friend in ConnectionManagerSteamworks.Lobby.Value.Members)
        {
            string playerName = friend.Name;
            var SteamID = friend.Id;
            bool isMe = friend.IsMe;
            Debug.Log($"playerName: {playerName}, SteamID: {SteamID}, isMe: {isMe}");
        }
    }

    private IEnumerator FetchAvatar(SteamId steamId)
    {
        var avatarInt = SteamFriends.GetLargeAvatarAsync(steamId);
        yield return null;
    }
}