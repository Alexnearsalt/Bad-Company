using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using Steamworks;

public class SteamManager : MonoBehaviour
{
    [SyncVar(OnChange = nameof(PlayerInformation))]
    private string _playerName;

    [SyncVar(OnChange = nameof(PlayerInformation))]
    private ulong _steamID; 
    [SyncVar(OnChange = nameof(PlayerInformation))]
    private string _playerIp;

    public string PlayerName => _playerName;
    private string SteamID => _playerIp;
    

    
    private void PlayerInformation(string playerName, ulong steamID, string ip)
    {
        _playerName = playerName;
        _steamID = steamID;
        _playerIp = ip;
    }

    private void PlayerInfoChane(string prev, string next, bool asServer)
    {
        
    }
}