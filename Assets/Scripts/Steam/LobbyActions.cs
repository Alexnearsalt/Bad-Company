using System;
using FishNet;
using FishNet.Managing.Scened;
using Steamworks;
using UnityEngine;

public class LobbyActions : MonoBehaviour
{
    [SerializeField] private SteamLobbyManager lobbyManager;
    //public event Action<bool> SwitchScenes;
    //public event Action<bool> SceneLoaded; 
    public void CreateLobby() => lobbyManager.CreateLobby();
    public void LeaveLobby() => lobbyManager.LeaveLobby();

    public void OpenInviteOverlay()
    {
        if (!lobbyManager.CurrentLobby.HasValue)
        {
            Debug.LogWarning("Лобби не создано");
            return;
        }
        SteamFriends.OpenGameInviteOverlay(lobbyManager.CurrentLobby.Value.Id);
    }

    public void StartGame()
    {
        if (!InstanceFinder.IsServerStarted)
            return;
        var sld = new SceneLoadData("NewWorkScene") { ReplaceScenes = ReplaceOption.All };
        InstanceFinder.SceneManager.LoadGlobalScenes(sld);
        //SwitchScenes?.Invoke(true); 
    }
}