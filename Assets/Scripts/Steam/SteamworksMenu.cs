using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using Steamworks;
using System.Linq;

public class SteamworksMenu : NetworkBehaviour
{
    private List<string> _playersFriendsList = new List<string>();

    private void Start()
    {
       Debug.Log($"{SteamFriends.GetFriends().AsEnumerable()}");
    }

    public void ShowFriendsList()
    {
        Debug.Log(_playersFriendsList.Count);
        /*
        foreach (var friend in _playersFriendsList)
        {
            Debug.Log($"{friend.Name}");
        }
        */
    }
}