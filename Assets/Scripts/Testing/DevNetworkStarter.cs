using System.Collections;
using System.Linq;
using FishNet;
using FishNet.Managing.Scened;
using UnityEngine;
#if UNITY_EDITOR
using Unity.Multiplayer.PlayMode;
#endif

public class DevNetworkStarter : MonoBehaviour
{
#if UNITY_EDITOR
    private IEnumerator Start()
    {
        yield return new WaitUntil(() => InstanceFinder.NetworkManager != null);

        if (!CurrentPlayer.Tags.Contains("Client"))
        {
            InstanceFinder.ClientManager.OnAuthenticated += LoadGame;
            InstanceFinder.ServerManager.StartConnection();
            InstanceFinder.ClientManager.StartConnection();
        }
        else
        {
            yield return new WaitForSeconds(1.5f);
            InstanceFinder.ClientManager.StartConnection("localhost");
        }
    }

    private static void LoadGame()
    {
        InstanceFinder.ClientManager.OnAuthenticated -= LoadGame;
        InstanceFinder.SceneManager.LoadGlobalScenes(new SceneLoadData("NewWorkScene") { ReplaceScenes = ReplaceOption.All});
    }
#endif
}