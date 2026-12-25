using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class QuotaUI : MonoBehaviour
{
    [FormerlySerializedAs("text")] [SerializeField] private TMP_Text timerTMP;
    [SerializeField] private RectTransform rightPanel;
    [SerializeField] private TMP_Text quota;
    [SerializeField] private TMP_Text eventLog;
    [SerializeField] private Machine machine;
    [SerializeField] private Furnace furnace;

    private string machineMessage;
    private string fuelWarning;

    private void OnEnable()
    {
        if (machine)
        {
            machine.MaterialsInside.OnChange += OnMachineChanged;
            if (machine.MaterialsInside.Value > 0)
                ShowMachineStatus(machine.MaterialsInside.Value);
        }

        if (furnace)
        {
            furnace.OnFuelRatioChanged += OnFuelChanged;
            if (furnace.IsClientInitialized)
                OnFuelChanged(furnace.FuelRatio);
        }
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(ClearMachineStatus));
        machineMessage = null;
        fuelWarning = null;
        if (eventLog)
            eventLog.text = "";

        if (machine)
            machine.MaterialsInside.OnChange -= OnMachineChanged;
        if (furnace)
            furnace.OnFuelRatioChanged -= OnFuelChanged;
    }

    private void OnRectTransformDimensionsChange()
    {
        if (rightPanel)
            rightPanel.anchoredPosition = new Vector2(((RectTransform)transform).rect.width - 1920, 0);
    }

    private void OnMachineChanged(int previous, int count, bool asServer)
    {
        CancelInvoke(nameof(ClearMachineStatus));
        if (count == 0)
        {
            machineMessage = "МАГИЧЕСКИЙ СТАНОК: ЗАВЕРШЕН";
            eventLog.text = machineMessage;
            Invoke(nameof(ClearMachineStatus), 3f);
            return;
        }

        ShowMachineStatus(count);
    }

    private void ShowMachineStatus(int count)
    {
        machineMessage = count >= machine.MaxItems
            ? "МАГИЧЕСКИЙ СТАНОК РАБОТАЕТ"
            : $"МАТЕРИАЛОВ В МАГИЧЕСКОМ СТАНКЕ {count}/{machine.MaxItems}";
        eventLog.text = machineMessage;
    }

    private void ClearMachineStatus()
    {
        machineMessage = null;
        eventLog.text = fuelWarning ?? "";
    }

    private void OnFuelChanged(float ratio)
    {
        var warning = ratio switch
        {
            <= 0f => "ПЕЧКА: ТОПЛИВО ЗАКОНЧИЛОСЬ",
            <= 0.2f => "ПЕЧКА: ТОПЛИВО ЗАКАНЧИВАЕТСЯ",
            _ => null
        };

        if (warning == fuelWarning)
            return;

        fuelWarning = warning;
        eventLog.text = fuelWarning ?? machineMessage ?? "";
    }

    public void StopTimer() => DisplayTime(0);

    public void DisplayTime(float time)
    {
        var seconds = Mathf.Max(0, Mathf.CeilToInt(time));
        timerTMP.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    public void DisplayQuota(int completed, int total)
    {
        if (quota)
            quota.text = $"{completed}/{total}";
    }
}
