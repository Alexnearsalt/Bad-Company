using System;
using FishNet;
using FishNet.Managing.Scened;
using Steamworks;
using UnityEngine;

public class LobbyActions : MonoBehaviour
{
    private const string GameScene = "NewWorkScene";
    private const string TutorialScene = "TutorialScene";
    private const string HubScene = "HubScene";
    private static SteamLobbyManager Lobby => SteamLobbyManager.Instance;
    public event Action<bool> SwitchScenes;
    public void CreateLobby() => Lobby.CreateLobby();
    public void LeaveLobby() => Lobby.LeaveLobby();
    public void BackToMenu() => SceneLoader.Instance.GoToMenu();
    public void GoToFactory() => SceneLoader.Instance.Load(GameScene);
    public void GoToHub() => SceneLoader.Instance.Load(HubScene);
    
    public static LobbyActions Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void OpenInviteOverlay()
    {
        if (!Lobby.CurrentLobby.HasValue)
        {
            Debug.LogWarning("Лобби не создано");
            return;
        }
        SteamFriends.OpenGameInviteOverlay(Lobby.CurrentLobby.Value.Id);
    }

    public void StartGame()
    {
        if (!InstanceFinder.IsServerStarted || !Lobby.CurrentLobby.HasValue)
            return;
        if (Lobby.CurrentLobby.Value.Owner.Id != SteamClient.SteamId)
            return;
        SceneLoader.Instance.Load(HubScene);
    }
    
    public void OpenTutorial()
    {
        if (Lobby.CurrentLobby.HasValue) 
            return;
        SceneLoader.Instance.Load(TutorialScene);
    }
}