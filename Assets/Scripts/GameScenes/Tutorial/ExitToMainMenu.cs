using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ExitToMainMenu : MonoBehaviour
{
    [Inject] private NetworkSession session;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Exit);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(Exit);
    }

    private void Exit() => session.Leave();
}
