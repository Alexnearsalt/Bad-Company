using System.Collections.Generic;
using UnityEngine;
using Steamworks;
public class ExitClass : MonoBehaviour
{
    public void Exit()
    {
        if (SteamClient.IsValid) SteamClient.Shutdown();
        Application.Quit();
    }
}