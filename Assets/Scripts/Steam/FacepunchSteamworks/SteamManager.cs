using Steamworks;
using System;
using UnityEngine;

public class SteamManager : MonoBehaviour
{
    [SerializeField] private uint appId = 480; //Spacewar

    public void Awake()
    {
        if (SteamClient.IsValid) 
            return;
        try
        {
            SteamClient.Init(appId, false);
            Debug.Log("Steam инициализирован");
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public void OnDestroy()
    {
        try
        {
            if (SteamClient.IsValid)
                SteamClient.Shutdown();
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    private void Update()
    {
        if (SteamClient.IsValid)
            SteamClient.RunCallbacks();
    }
}