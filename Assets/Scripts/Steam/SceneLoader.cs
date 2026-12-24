using FishNet.Managing;
using FishNet.Managing.Scened;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

[DefaultExecutionOrder(-100)]
public class SceneLoader : MonoBehaviour
{
    private const string HubScene = "HubScene";
    private const string FactoryScene = "TestGrativiScene";
    //NewWorkScene
    //TestGrativiScene
    private const string TutorialScene = "TutorialScene";

    [Inject] private NetworkManager network;
    [SerializeField] private string menuScene = "ConnectionSceneSteam";

    public bool InGame { get; private set; }
    public bool IsLoading { get; private set; }

    private void OnEnable()
    {
        if (network == null || network.SceneManager == null)
        {
            Debug.LogError("SceneLoader не получил NetworkManager из GameInstaller.", this);
            return;
        }

        network.SceneManager.OnLoadStart += OnLoadStart;
        network.SceneManager.OnQueueEnd += OnQueueEnd;
    }

    private void OnDisable()
    {
        if (network == null || network.SceneManager == null)
            return;
        network.SceneManager.OnLoadStart -= OnLoadStart;
        network.SceneManager.OnQueueEnd -= OnQueueEnd;
    }

    private void OnLoadStart(SceneLoadStartEventArgs args)
    {
        IsLoading = true;
        foreach (var target in args.QueueData.SceneLoadData.SceneLookupDatas)
        {
            if (target.NameOnly == HubScene || target.NameOnly == FactoryScene || target.NameOnly == TutorialScene)
                InGame = true;
        }
    }

    private void OnQueueEnd() => IsLoading = false;

    public void GoToHub() => Load(HubScene);
    public void GoToFactory() => Load(FactoryScene);
    public void OpenTutorial() => Load(TutorialScene);

    private void Load(string sceneName)
    {
        if (!network.IsServerStarted || IsLoading)
            return;
        network.SceneManager.LoadGlobalScenes(new SceneLoadData(sceneName) { ReplaceScenes = ReplaceOption.All });
    }

    public AsyncOperation ReturnToMenu()
    {
        InGame = false;
        return UnitySceneManager.LoadSceneAsync(menuScene, LoadSceneMode.Single);
    }
}
