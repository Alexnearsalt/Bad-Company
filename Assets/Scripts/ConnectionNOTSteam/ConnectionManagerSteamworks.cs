using System;
using FishNet.Managing;
using FishNet.Managing.Scened;
using UnityEngine;
using FishNet.Object;
using TMPro;
using UnityEngine.Serialization;
using Steamworks;


public class ConnectionManagerSteamworks : NetworkBehaviour
{
    [FormerlySerializedAs("networkManager")] [SerializeField]
    private NetworkManager _networkManager;
    
    [SerializeField] private Canvas canvas;


    public void StartHost()
    {
        _networkManager.ServerManager.StartConnection();
        _networkManager.ClientManager.StartConnection();
        _networkManager.ServerManager.OnServerConnectionState += OnServerConnectionState;
    }

    public void ConnectionClient()
    {
        try
        {
            _networkManager.ClientManager.StartConnection();
            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private void OnServerConnectionState(FishNet.Transporting.ServerConnectionStateArgs args)
    {
        if (args.ConnectionState == FishNet.Transporting.LocalConnectionState.Started)
        {
            _networkManager.ServerManager.OnServerConnectionState -= OnServerConnectionState;
            canvas.gameObject.SetActive(false);
            LoadScene();
        }
    }

    private void LoadScene()
    {
        SceneLoadData sld = new SceneLoadData("TestingWork");
        _networkManager.SceneManager.LoadGlobalScenes(sld);
    }

    public void InfoClient()
    {
        Debug.Log($"SteamClient.IsValid: {SteamClient.IsValid}");
        if (SteamClient.IsValid)
        {
            Debug.Log($"My Steam ID: {SteamClient.AppId}");
            Debug.Log($"My Steam Username: {SteamClient.Name}");
            Debug.Log($"My Friend Count: {SteamClient.State}");
            
        }
    }
    /*
     * Невозможно (пока) сделать в начальной сцене запуск игры в стим тк запусе через FishyFacepunch и TransportManager
     * нужно обсуждение с другими на счет Main сцены и дальнейшего переключение между ними
     * 1 сделать общую сцену как в PEAK и там собирать всех
     * 2 сделать эту сцену на клиенте и запускать тольно в игровой сцене
     */
}