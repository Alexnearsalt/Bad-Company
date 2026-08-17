using FishNet.Managing;
using UnityEngine;
using FishNet.Object;
using TMPro;
using UnityEngine.Serialization;

public class ConnectionScripts : NetworkBehaviour
{
    [SerializeField] private TMP_InputField inputFieldID;
    [SerializeField] private NetworkManager networkManager;

    public void RunHost()
    {
        networkManager.ServerManager.StartConnection();
        networkManager.ClientManager.StartConnection();
    }

    public void RunClient()
    {
        Debug.Log($"FFDFDF");
        networkManager.TransportManager.Transport.SetClientAddress(inputFieldID.text);
        networkManager.ClientManager.StartConnection();
    }
}