using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using System.Linq;

public class SteamworksMenu : MonoBehaviour
{
    private List<string> _playersFriendsList = new List<string>();
    [SerializeField] private ConnectionManagerSteamworks _connectionManagerSteamworks;

    private void Start()
    {
        foreach (var friend in SteamFriends.GetFriends())
        {
            _playersFriendsList.Add(friend.Id.ToString());
        }
    }


    public void ShowFriendsList()
    {
        Debug.Log(_playersFriendsList.Count);
        /*

       Debug.Log(_playersFriendsList.Count);
        foreach (var friend in _playersFriendsList)
        {
            Debug.Log($"{friend.Name}");
        }
        */
    }
}