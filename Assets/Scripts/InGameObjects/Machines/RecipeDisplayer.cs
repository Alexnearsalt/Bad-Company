using System;
using System.Collections;
using System.Collections.Generic;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class RecipeDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;
    [SerializeField] private TMP_SpriteAsset recipeSpriteAsset;
    [SerializeField] private List<RecipeManger> recipeManagers;
    private List<string> textList;
    private readonly List<ItemData> recipeResults = new();
    private readonly SyncVar<int> syncIndex = new SyncVar<int>(0);
    private bool quotaControlsSelection;
    private const string RecipesTable = "Recipe Table";
    
    public event Action RecipesReady;
    public bool IsReady { get; private set; }
    public int RecipeCount => IsReady && textList != null ? textList.Count : 0;

    private void OnEnable()
    {
        syncIndex.OnChange += DisplayText;
    }

    private void OnDisable()
    {
        syncIndex.OnChange -= DisplayText;
    }
    
    private void Start()
    {
        StartCoroutine(BuildText());
    }
    
    private string GetRecipeFormat(int itemsCount)
    {
        switch (itemsCount)
        {
            case 1:
                return "1ItemRecipe";

            case 2:
                return "2ItemRecipe";

            case 3:
                return "3ItemRecipe";

            case 4:
                return "4ItemRecipe";

            default:
                return null;
        }
    }
    
    private IEnumerator BuildText()
    {
        IsReady = false;
        textList = new List<string>();
        recipeResults.Clear();

        if (recipeManagers == null || recipeManagers.Count == 0)
        {
            Debug.LogError("RecipeDisplayer: не назначен список Recipe Manager.", this);
            IsReady = true;
            RecipesReady?.Invoke();
            yield break;
        }
        textField.spriteAsset = recipeSpriteAsset;
        yield return LocalizationSettings.InitializationOperation;

        foreach (var recipeManager in recipeManagers)
        {
            if (recipeManager == null || recipeManager.Recipes == null)
                continue;

            foreach (var recipe in recipeManager.Recipes)
            {
                if (recipe == null || recipe.neededItems == null || recipe.resultItem == null)
                    continue;

                var key = GetRecipeFormat(recipe.neededItems.Count);
                if (key == null)
                    continue;

                var arguments = new List<object>();
                var hasMissingIcon = false;

                foreach (var item in recipe.neededItems)
                {
                    if (item == null || item.recipeIcon == null)
                    {
                        Debug.LogError(
                            $"RecipeDisplayer: у ингредиента рецепта '{recipe.name}' не назначен Recipe Icon.",
                            recipe);
                        hasMissingIcon = true;
                        break;
                    }
                    arguments.Add($"<sprite name=\"{item.recipeIcon.name}\">");
                }
                if (hasMissingIcon)
                    continue;
                arguments.Add($"<sprite name=\"{recipe.resultItem.recipeIcon.name}\">");

                var operation = LocalizationSettings.StringDatabase
                    .GetLocalizedStringAsync(RecipesTable, key);

                yield return operation;

                if (string.IsNullOrEmpty(operation.Result))
                {
                    Debug.LogError($"Не найден перевод: {key}");
                    continue;
                }

                textList.Add(string.Format(operation.Result, arguments.ToArray()));
                recipeResults.Add(recipe.resultItem);
            }
        }

        if (IsServerStarted)
            syncIndex.Value = 0;

        IsReady = true;
        DisplayText(syncIndex.Value, syncIndex.Value, false);
        RecipesReady?.Invoke();
    }
    
    [Server]
    public bool ShowRecipe(int index)
    {
        if (!IsReady || index < 0 || index >= RecipeCount)
        {
            Debug.LogWarning($"Невозможно показать рецепт с индексом {index}: список рецептов ещё не готов или индекс неверен.");
            return false;
        }

        if (syncIndex.Value == index)
            DisplayText(index, index, true);
        else
            syncIndex.Value = index;

        return true;
    }
    
    public bool TryGetRecipeResult(int index, out ItemData result)
    {
        if (!IsReady || index < 0 || index >= recipeResults.Count)
        {
            result = null;
            return false;
        }

        result = recipeResults[index];
        return result != null;
    }

    [Server]
    public void SetQuotaControl(bool enabled)
    {
        quotaControlsSelection = enabled;
    }

    [ServerRpc(RequireOwnership = false)]
    public void NextText()
    {
        if (quotaControlsSelection || !IsReady || textList == null || textList.Count == 0)
            return;

        if (syncIndex.Value >= textList.Count - 1)
            syncIndex.Value = 0;
        else
            syncIndex.Value += 1;
    }

    [ServerRpc(RequireOwnership = false)]
    public void LastText()
    {
        if (quotaControlsSelection || !IsReady || textList == null || textList.Count == 0)
            return;

        if (syncIndex.Value <= 0)
            syncIndex.Value = textList.Count - 1;
        else
            syncIndex.Value -= 1;
    }

    private void DisplayText(int prev, int next, bool asServer)
    {
        if (textField == null || !IsReady || textList == null || next < 0 || next >= textList.Count)
            return;

        textField.SetText(textList[next]);
    }
}
