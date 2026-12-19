using UnityEngine;
using Zenject;

public class HubButton : MonoBehaviour
{
    [Inject] private NetworkSession session;

    public void GoToFactory() => session.GoToFactory();
}
