using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using UnityEngine;

public class Furnace : NetworkBehaviour, IAcceptable
{
    [SerializeField] private int maxFuel = 100;
    [SerializeField] private float burnRatePerSecond = 0.3f;
    public readonly SyncVar<int> currentFuel = new();
    public event Action OnFuelDepleted;
    public event Action OnFuelIgnited;
    public event Action<float> OnFuelRatioChanged;

    public bool IsWorking => currentFuel.Value > 0;

    public bool CanAccept(ItemInfo item) => item.TryGetComponent<FuelMarker>(out _);

    public override void OnStartServer()
    {
        currentFuel.Value = maxFuel;
        InvokeRepeating(nameof(BurnFuel), 1f, 1f);
    }

    public override void OnStopServer()
    {
        CancelInvoke(nameof(BurnFuel));
    }

    private void Awake()
    {
        currentFuel.OnChange += OnFuelChanged;
    }

    private void OnDestroy()
    {
        currentFuel.OnChange -= OnFuelChanged;
    }

    [Server]
    private void BurnFuel()
    {
        currentFuel.Value = Mathf.Max(0, currentFuel.Value - Mathf.CeilToInt(burnRatePerSecond));
    }

    [Server]
    public void AcceptItem(ItemInfo item)
    {
        if (!item.TryGetComponent<FuelMarker>(out var fuelMarker))
            return;
        currentFuel.Value = Mathf.Min(currentFuel.Value + fuelMarker.FuelAmount, maxFuel);
    }

    private void OnFuelChanged(int oldValue, int newValue, bool asServer)
    {
        UpdateFuelVisuals(newValue);
        NotifyWorkingStateChange(oldValue, newValue);
    }

    private void UpdateFuelVisuals(int newValue)
    {
        //Нормализуем к интервалу от [0...1], чтобы плавно менять яркость (планируется шейдер)
        var ratio = Mathf.InverseLerp(0, maxFuel, newValue);
        OnFuelRatioChanged?.Invoke(ratio);
        //TODO: Сделать шейдер, вызвать его тут
    }

    private void NotifyWorkingStateChange(int oldValue, int newValue)
    {
        //Вызывает коллбэки в зависимости от старого/нового значения топлива (игнор, вызов затухания, активации)
        var wasWorking = oldValue > 0;
        var isWorking = newValue > 0;
        if (wasWorking == isWorking)
            return;
        (isWorking ? OnFuelIgnited : OnFuelDepleted)?.Invoke();
    }
}