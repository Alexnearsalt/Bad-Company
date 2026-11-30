using UnityEngine;
using FishNet;

public class HubButton : MonoBehaviour
{
    public void GoToFactory()
    {
        if (!InstanceFinder.IsServerStarted)
            return;
        LobbyActions.Instance.GoToFactory();
    }
}
