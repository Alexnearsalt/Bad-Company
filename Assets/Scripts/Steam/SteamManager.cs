using UnityEngine;
using Steamworks;
public class SteamManager : MonoBehaviour
{
    
    void Update()
    {
        SteamClient.RunCallbacks();
    }

    void OnDisable()
    {
        SteamClient.Shutdown();
    }
}

