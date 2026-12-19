using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;

public class MoneyDisplayer : NetworkBehaviour
{
    [Zenject.Inject] private ProgressManager progress;
    [SerializeField] private TMP_Text textField;
    private readonly SyncVar<int> amount = new();
    private int pending;

    private void Awake() => amount.OnChange += OnAmountChanged;

    public override void OnStartServer() => amount.Value = progress.Data.money;

    public override void OnStartClient() => textField.SetText(amount.Value.ToString());

    public void DisplayText(int amount)
    {
        if (IsServerInitialized)
            this.amount.Value = amount;
        else
            pending = amount;
    }

    private void OnAmountChanged(int previous, int next, bool asServer) => textField.SetText(next.ToString());
}