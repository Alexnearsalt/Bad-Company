using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class QuotaUI : MonoBehaviour
{
    [FormerlySerializedAs("text")] [SerializeField] private TMP_Text timerTMP;
    [SerializeField] private RectTransform rightPanel;
    [SerializeField] private TMP_Text quota;
    [SerializeField] private TMP_Text[] recipes;
    [SerializeField] private GameObject[] checks;
    [SerializeField] private TMP_Text eventLog;
    [SerializeField] private Machine machine;
    [SerializeField] private Furnace furnace;

    private Coroutine recipeUpdate;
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
            rightPanel.anchoredPosition = new Vector2(((RectTransform)transform).rect.width - 499, -80);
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

    public void DisplayQuota(RecipeDisplayer source, int[] assigned, int completed, int total)
    {
        if (!quota)
            return;

        quota.text = $"{completed}/{total}";
        for (int i = 0; i < recipes.Length; i++)
        {
            checks[i].SetActive(i < completed);
            if (i >= assigned.Length)
                recipes[i].text = "";
        }

        if (recipeUpdate != null)
            StopCoroutine(recipeUpdate);
        recipeUpdate = StartCoroutine(ShowRecipes(source, assigned));
    }

    private IEnumerator ShowRecipes(RecipeDisplayer source, int[] assigned)
    {
        while (!source.IsReady)
            yield return null;

        for (int i = 0; i < Mathf.Min(assigned.Length, recipes.Length); i++)
        {
            var recipe = source.GetRecipe(assigned[i]);
            var result = recipe.resultItem.itemLocName.GetLocalizedStringAsync();
            if (!result.IsDone)
                yield return result;
            var resultName = result.Result;

            var ingredients = new string[recipe.neededItems.Count];
            for (int j = 0; j < ingredients.Length; j++)
            {
                var name = recipe.neededItems[j].itemLocName.GetLocalizedStringAsync();
                if (!name.IsDone)
                    yield return name;
                ingredients[j] = name.Result;
            }
            recipes[i].text = $"{resultName} ({string.Join(" + ", ingredients)})".ToUpperInvariant();
        }
        recipeUpdate = null;
    }
}
