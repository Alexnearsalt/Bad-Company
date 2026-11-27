using UnityEngine;

public class HubButton : MonoBehaviour
{
    public void GoToFactory()
    {
        LobbyActions.Instance.GoToFactory();
    }
}
