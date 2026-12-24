using System;
using System.Collections;
using System.Collections.Generic;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class RecipeDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;
    [SerializeField] private RecipeCipher _recipeCipher;
    private List<string> textList;
    private readonly List<MachineRecipe> displayedRecipes = new();
    private readonly SyncVar<int> syncIndex = new SyncVar<int>(0);
    private bool quotaControlsSelection;
    private const string RecipesTable = "Recipe Table";
    
    public event Action RecipesReady;
    public bool IsReady { get; private set; }
    public int RecipeCount => IsReady && textList != null ? textList.Count : 0;

    private void OnEnable()
    {
        _recipeCipher.RecipesCiphered += SetText;
        syncIndex.OnChange += DisplayText;
    }

    private void OnDisable()
    {
        _recipeCipher.RecipesCiphered -= SetText;
        syncIndex.OnChange -= DisplayText;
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
        displayedRecipes.Clear();

        yield return LocalizationSettings.InitializationOperation;

        foreach (var recipeManager in _recipeCipher.RecipeManagers)
        {
            foreach (var recipe in recipeManager.Recipes)
            {
                var arguments = new List<object>();

                foreach (var item in recipe.neededItems)
                {
                    arguments.Add(
                        $"<sprite index={_recipeCipher.GetItemSpriteIndex(item)}>"
                    );
                }

                arguments.Add(
                    $"<sprite index={_recipeCipher.GetMachineSpriteIndex(recipeManager)}>"
                );

                arguments.Add(
                    $"<sprite index={_recipeCipher.GetItemSpriteIndex(recipe.resultItem)}>"
                );

                var key = GetRecipeFormat(recipe.itemsCount);

                if (key == null)
                    continue;

                var operation = LocalizationSettings.StringDatabase
                    .GetLocalizedStringAsync(RecipesTable, key);

                yield return operation;

                if (string.IsNullOrEmpty(operation.Result))
                {
                    Debug.LogError($"Не найден перевод: {key}");
                    continue;
                }

                var text = string.Format(
                    operation.Result,
                    arguments.ToArray()
                );
                textList.Add(text);
                displayedRecipes.Add(recipe);
            }
        }

        if (IsServerStarted)
            syncIndex.Value = 0;

        IsReady = true;
        DisplayText(syncIndex.Value, syncIndex.Value, false);
        RecipesReady?.Invoke();
    }
    
    private void SetText()
    {
        StartCoroutine(BuildText());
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
    
    public MachineRecipe GetRecipe(int index) => displayedRecipes[index];

    public bool TryGetRecipeResult(int index, out ItemData result)
    {
        if (!IsReady || index < 0 || index >= displayedRecipes.Count)
        {
            result = null;
            return false;
        }

        result = displayedRecipes[index].resultItem;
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
