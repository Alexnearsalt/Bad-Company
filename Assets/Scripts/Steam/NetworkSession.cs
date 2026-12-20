using System;
using System.Collections;
using FishNet.Managing;
using FishNet.Transporting;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

public sealed class NetworkSession : IDisposable
{
    private enum State { Idle, Connecting, Playing, Leaving }

    private readonly NetworkManager network;
    private readonly SteamLobbyManager lobby;
    private readonly SceneLoader scenes;
    private State state;
    private SteamId hostId;
    private LocalConnectionState clientState = LocalConnectionState.Stopped;
    private LocalConnectionState serverState = LocalConnectionState.Stopped;

    public bool InGame => state == State.Playing && scenes.InGame;
    public event Action Ended;

    [Zenject.Inject]
    public NetworkSession(NetworkManager network, SteamLobbyManager lobby, SceneLoader scenes)
    {
        this.network = network;
        this.lobby = lobby;
        this.scenes = scenes;

        Application.quitting += OnApplicationQuitting;
        lobby.GameStarted += Connect;
        lobby.MemberLeft += OnMemberLeft;
        lobby.LeftLobby += OnDisconnected;
        network.ClientManager.OnAuthenticated += OnAuthenticated;
        network.ClientManager.OnClientConnectionState += OnClientState;
        network.ServerManager.OnServerConnectionState += OnServerState;
    }

    private void OnApplicationQuitting()
    {
        // Отключаем возврат в меню и останавливаем транспорт до OnDestroy сетевых объектов.
        Dispose();
        if (network == null || network.TransportManager == null)
            return;

        var transport = network.TransportManager.Transport;
        if (transport != null)
            transport.Shutdown();
    }

    public void Dispose()
    {
        Application.quitting -= OnApplicationQuitting;
        lobby.GameStarted -= Connect;
        lobby.MemberLeft -= OnMemberLeft;
        lobby.LeftLobby -= OnDisconnected;
        if (network == null)
            return;
        if (network.ClientManager != null)
        {
            network.ClientManager.OnAuthenticated -= OnAuthenticated;
            network.ClientManager.OnClientConnectionState -= OnClientState;
        }
        if (network.ServerManager != null)
            network.ServerManager.OnServerConnectionState -= OnServerState;
    }

    public void CreateLobby()
    {
        if (state == State.Idle)
            lobby.CreateLobby();
    }

    public void OpenInviteOverlay()
    {
        if (SteamClient.IsValid && lobby.CurrentLobby.HasValue)
            SteamFriends.OpenGameInviteOverlay(lobby.CurrentLobby.Value.Id);
    }

    public void JoinLobby(Lobby invitation)
    {
        if (state != State.Idle || lobby.IsEntering)
            return;
        if (lobby.CurrentLobby.HasValue && lobby.CurrentLobby.Value.Id == invitation.Id)
            return;

        lobby.LeaveLobby();
        lobby.JoinLobby(invitation);
    }

    public void StartGame()
    {
        if (lobby.IsOwner)
            Connect(SteamClient.SteamId);
    }

    public void GoToFactory()
    {
        if (InGame)
            scenes.GoToFactory();
    }

    public void GoToHub()
    {
        if (InGame)
            scenes.GoToHub();
    }

    public void OpenTutorial()
    {
        if (!lobby.CurrentLobby.HasValue && !lobby.IsEntering && SteamClient.IsValid)
            Connect(SteamClient.SteamId);
    }

    private void Connect(SteamId host)
    {
        if (state != State.Idle || !SteamClient.IsValid)
            return;

        state = State.Connecting;
        hostId = host;
        try
        {
            if (host == SteamClient.SteamId && !network.ServerManager.StartConnection())
            {
                Leave();
                return;
            }
            if (state == State.Connecting && !network.ClientManager.StartConnection(host.ToString()))
                Leave();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            Leave();
        }
    }

    private void OnAuthenticated()
    {
        if (state != State.Connecting)
            return;

        state = State.Playing;
        if (!network.IsServerStarted)
            return;

        try
        {
            if (!lobby.CurrentLobby.HasValue)
                scenes.OpenTutorial();
            else if (lobby.PublishGameHost())
                scenes.GoToHub();
            else
            {
                Debug.LogWarning("Не удалось сообщить лобби о запуске игры");
                Leave();
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            Leave();
        }
    }

    private void OnClientState(ClientConnectionStateArgs args)
    {
        clientState = args.ConnectionState;
        if (clientState == LocalConnectionState.Stopped)
            OnDisconnected();
    }

    private void OnServerState(ServerConnectionStateArgs args)
    {
        serverState = args.ConnectionState;
        if (serverState == LocalConnectionState.Stopped)
            OnDisconnected();
    }

    private void OnMemberLeft(Friend friend)
    {
        if (friend.Id == hostId)
            OnDisconnected();
    }

    private void OnDisconnected()
    {
        if (state == State.Connecting || state == State.Playing)
            Leave();
    }

    public void Leave()
    {
        if (state == State.Leaving)
            return;
        if (state == State.Idle)
        {
            lobby.LeaveLobby();
            return;
        }

        state = State.Leaving;
        hostId = default;
        lobby.LeaveLobby();
        scenes.StartCoroutine(StopAndReturn());
    }

    private IEnumerator StopAndReturn()
    {
        // FishyFacepunch может вызвать Stopped прямо внутри StopConnection.
        yield return null;
        while (scenes.IsLoading)
            yield return null;

        if (clientState == LocalConnectionState.Started || clientState == LocalConnectionState.Starting)
            network.ClientManager.StopConnection();
        if (serverState == LocalConnectionState.Started || serverState == LocalConnectionState.Starting)
            network.ServerManager.StopConnection(true);

        while (clientState != LocalConnectionState.Stopped || serverState != LocalConnectionState.Stopped)
            yield return null;

        if (scenes.InGame)
            yield return scenes.ReturnToMenu();

        state = State.Idle;
        Ended?.Invoke();
    }
}
