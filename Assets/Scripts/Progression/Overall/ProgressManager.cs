using System;
using FishNet.Object;
using UnityEngine;

public class ProgressManager :NetworkBehaviour
{
    public GameProgress Data { get; private set; } = new();
    private ProgressSave _save;
    public Action DataChanged;
    
    public override void OnStartServer()
    {
        base.OnStartServer();

        //Подумать о реализации несеольких слотов, хз нужно или нет и как реализовать, но я подумаю
        _save = new ProgressSave("save.json");
        Data = _save.Load();
        DataChanged?.Invoke();
        // Debug.Log(Data.money);
        // _moneyDisplayer.DisplayText(Data.money);
    }

    public override void OnStopServer()
    {
        Save();
        base.OnStopServer();
    }

    [Server]
    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        Data.money += amount;
        Save();
        DataChanged?.Invoke();
        // _moneyDisplayer.DisplayText(Data.money);
    }

    [Server]
    public bool TrySpendMoney(int amount)
    {
        if (amount < 0 || Data.money < amount)
            return false;

        Data.money -= amount;
        DataChanged?.Invoke();
        return true;
    }

    [Server]
    public void OnQuotaEnd()
    {
        //Логика вызываемая при окончании квоты
    }

    [Server]
    public void Save()
    {
        if (_save == null || Data == null)
            return;

        _save.Save(Data);
    }
}
