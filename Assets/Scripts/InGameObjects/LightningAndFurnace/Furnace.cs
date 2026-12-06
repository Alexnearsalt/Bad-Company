using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using UnityEngine;

public class Furnace : NetworkBehaviour, IAcceptable
{
    [SerializeField] private int maxFuel = 100;
    [SerializeField] private float burnRatePerSecond = 0.3f;
    public readonly SyncVar<int> currentFuel = new();
    private float burnAccumulator;
    public event Action OnFuelDepleted;
    public event Action OnFuelIgnited;
    public event Action<float> OnFuelRatioChanged;

    public void SetFuel(int value) => currentFuel.Value = value;

    public bool IsWorking => currentFuel.Value > 0;

    public bool CanAccept(ItemInfo item) => item.TryGetComponent<FuelMarker>(out _);

    public override void OnStartServer()
    {
        currentFuel.Value = maxFuel;
        StartBurning();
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
    private void StartBurning()
    {
        if (!IsInvoking(nameof(BurnFuel)))
            InvokeRepeating(nameof(BurnFuel), 1f, 1f);
    }

    /*
     * Раньше была проблема, что при флотовом значении оно кастилось до наибольшего инта
     * Плюс срабатывали каждую секунду после выключения печки холостые вызовы на BurnFuel
     * Теперь мы собираем значение в аккумулятор, который в дальнейшем при value >= 1 вычитает целочисленное значение
     * и вычитает из общего топлива это значение.
     */
    [Server]
    private void BurnFuel()
    {
        burnAccumulator += burnRatePerSecond;
        var value = Mathf.FloorToInt(burnAccumulator);
        burnAccumulator -= value;
        currentFuel.Value = Mathf.Max(0, currentFuel.Value - value);
        if (currentFuel.Value <= 0)
        {
            burnAccumulator = 0f;
            CancelInvoke(nameof(BurnFuel));
        }
    }

    [Server]
    public void AcceptItem(ItemInfo item)
    {
        if (!item.TryGetComponent<FuelMarker>(out var fuelMarker))
            return;
        currentFuel.Value = Mathf.Min(currentFuel.Value + fuelMarker.FuelAmount, maxFuel);
        StartBurning();
    }

    private void OnFuelChanged(int oldValue, int newValue, bool asServer)
    {
        if (asServer != IsServerStarted)
            return;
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