using FishNet.Managing;
using UnityEngine;
using Zenject;

public sealed class GameInstaller : MonoInstaller
{
    [Header("Сервисы проекта")]
    [SerializeField] private NetworkManager network;
    [SerializeField] private SteamLobbyManager lobby;
    [SerializeField] private SteamFriendManager friends;
    [SerializeField] private SceneLoader scenes;
    [SerializeField] private ProgressManager progress;
    [SerializeField] private GameObject progressRoot;

    [Header("Общий интерфейс")]
    [SerializeField] private Transform projectUI;
    [SerializeField] private PauseMenu pauseMenu;

    [Inject(Source = InjectSources.Parent)] private Context projectContext;
    [Inject(Source = InjectSources.Parent)] private DisposableManager lifetime;

    public override void InstallBindings()
    {
        var project = projectContext.Container;
        if (project.HasBinding<NetworkSession>())
        {
            if (!Container.IsValidating)
            {
                DiscardDuplicate(projectUI.gameObject);
                DiscardDuplicate(progressRoot);
            }
            return;
        }

        project.BindInstances(network, lobby, scenes, progress, pauseMenu);
        project.Bind<SettingManager>().AsSingle();
        project.Bind<NetworkSession>().AsSingle();

        // У каждой следующей сцены свой список точек без ссылок на выгруженные объекты.
        project.Bind<SpawnPoint>().FromComponentsInHierarchy(includeInactive: false)
            .AsCached().MoveIntoDirectSubContainers();

        if (Container.IsValidating)
            return;

        if (network.ClientManager == null || network.ServerManager == null || network.SceneManager == null)
            throw new ZenjectException("FishNet не инициализирован. Проверьте NetworkManager и реестр префабов.");

        projectUI.SetParent(projectContext.transform, false);
        // Сетевой ManagerGroup остаётся корневым объектом FishNet.
        DontDestroyOnLoad(progressRoot);

        // ProjectKernel создан до загрузки стартовой сцены.
        lifetime.Add(project.Resolve<NetworkSession>());

        // FishNet переносит NetworkManager в DDOL раньше SceneContext.Awake.
        Container.QueueForInject(friends);
        Container.QueueForInject(scenes);
    }

    private static void DiscardDuplicate(GameObject root)
    {
        root.SetActive(false);
        Destroy(root);
    }
}
