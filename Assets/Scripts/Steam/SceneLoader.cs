using System;
using System.Collections;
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
    [SerializeField] private ConnectionManagerSteamworks ConnectionManagerSteamworks;

    private Coroutine LoadingRoutine;
    public Action OnSceneLoad;
    private void Awake()
    {
        if (ConnectionManagerSteamworks == null)
            ConnectionManagerSteamworks = FindObjectOfType<ConnectionManagerSteamworks>();
    }
    
    public void SceneLoad()
    {
        if (!ConnectionManagerSteamworks.CurrentLobby.HasValue) return;
        if (NetworkManager.ServerManager.Started) return;
        NetworkManager.ServerManager.StartConnection();
        NetworkManager.ClientManager.StartConnection();
       
        LoadingRoutine = StartCoroutine(LoadScene());
        var i = ConnectionManagerSteamworks.CurrentLobby.Value.Data;
    }

    private IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(1.5f);
        var sldData = new SceneLoadData("TestingWork 1");
        OnSceneLoad.Invoke();
        NetworkManager.SceneManager.LoadGlobalScenes(sldData);
        Debug.Log($"SceneLoad");
        yield return null;
    }
}