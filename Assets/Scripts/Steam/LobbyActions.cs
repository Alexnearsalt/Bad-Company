using UnityEngine;
using Zenject;

public class LobbyActions : MonoBehaviour
{
    [Inject] private NetworkSession session;

    public void CreateLobby() => session.CreateLobby();
    public void OpenInviteOverlay() => session.OpenInviteOverlay();
    public void LeaveLobby() => session.Leave();
    public void StartGame() => session.StartGame();
    public void OpenTutorial() => session.OpenTutorial();
}
