using System;
using System.Collections;
using FishNet;
using FishNet.Managing;
using FishNet.Managing.Scened;
using UnityEngine;
using FishNet.Object;
using TMPro;
using UnityEngine.Serialization;

public class ConnectionManager : NetworkBehaviour
{
    [FormerlySerializedAs("networkManager")] [SerializeField] private NetworkManager _networkManager;
    [SerializeField] private TMP_InputField ipInputField;
    [SerializeField] private Canvas  canvas;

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
            _networkManager.TransportManager.Transport.SetClientAddress(ipInputField.text);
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
}