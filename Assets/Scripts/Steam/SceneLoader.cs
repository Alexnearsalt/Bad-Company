using System;
using System.Collections;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Transporting;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private NetworkManager NetworkManager;
    //[SerializeField] private ConnectionManagerSteamworks ConnectionManagerSteamworks;

    private Coroutine LoadingRoutine;
    public Action OnSceneLoad;

    private void Awake()
    {
      //  if (ConnectionManagerSteamworks == null)
         //   ConnectionManagerSteamworks = FindObjectOfType<ConnectionManagerSteamworks>();
    }

    public void SceneLoad()
    {
       // if (!ConnectionManagerSteamworks.CurrentLobby.HasValue) return;
        if (NetworkManager.ServerManager.Started) return;
       // var steamLobbyData = ConnectionManagerSteamworks.CurrentLobby.Value.Data;
        LoadingRoutine = StartCoroutine(LoadScene());
        NetworkManager.ServerManager.StartConnection();
        NetworkManager.ClientManager.StartConnection();
    }

    private IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(0f);
        var sldData = new SceneLoadData("TestingWork 1");
        sldData.ReplaceScenes = ReplaceOption.None;
        InstanceFinder.SceneManager.LoadGlobalScenes(sldData);
        OnSceneLoad.Invoke();
    }
}