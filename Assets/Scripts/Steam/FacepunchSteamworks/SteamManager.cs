using Steamworks;
using System;
using System.Reflection;
using UnityEngine;
using Zenject;

[DefaultExecutionOrder(-10000)]
public class SteamManager : MonoBehaviour, IInitializable, IDisposable
{
    [SerializeField] private uint appId = 480; //Spacewar

    private bool initialized;
    private void Awake()
    {
        Debug.Log($"[SteamManager] Awake on '{gameObject.name}' (instanceID={GetInstanceID()}), scene='{gameObject.scene.name}', SteamClient.IsValid={SteamClient.IsValid}");
    }

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;

        if (SteamClient.IsValid)
        {
            Debug.LogWarning("Steam уже был инициализирован до SteamManager (возможно, FishyFacepunch): режим колбэков не наш");
            return;
        }

        try
        {
            SteamClient.Init(appId, asyncCallbacks: false);
            HookSteamExceptions();
            Debug.Log("Steam инициализирован (колбэки вручную, в основном потоке)");
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public void Dispose()
    {
        try
        {
            if (SteamClient.IsValid)
                SteamClient.Shutdown();
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    private void Update()
    {
        if (SteamClient.IsValid)
            SteamClient.RunCallbacks();
    }

    private static void HookSteamExceptions()
    {
        var dispatch = typeof(SteamClient).Assembly.GetType("Steamworks.Dispatch");
        var field = dispatch?.GetField("OnException",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        field?.SetValue(null, new Action<Exception>(Debug.LogException));
        Debug.Log($"Steam exception hook: {(field != null ? "ok" : "not found")}");
    }
}