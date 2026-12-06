using System;
using System.Collections;
using System.Collections.Generic;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class RcipeDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;
    [SerializeField] private RecipeCipher _recipeCipher;
    private List<string> textList;
    private readonly SyncVar<int> syncIndex = new SyncVar<int>(0);
    private const string RecipesTable = "Recipe Table";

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
        yield return LocalizationSettings.InitializationOperation;

        textList = new List<string>();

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
            }
        }

        if (IsServerStarted)
            syncIndex.Value = 0;

        DisplayText(syncIndex.Value, syncIndex.Value, false);
    }
    
    private void SetText()
    {
        StartCoroutine(BuildText());
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void NextText()
    {
        if (syncIndex.Value >= textList.Count - 1)
            syncIndex.Value = 0;
        else
            syncIndex.Value += 1;
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void LastText()
    {
        if (syncIndex.Value <= 0)
            syncIndex.Value = textList.Count - 1;
        else
            syncIndex.Value -= 1;
    }
    
    private void DisplayText(int prev, int next, bool asServer)
    {
        // Debug.Log($"textField null: {textField == null}");
        // Debug.Log($"textList null: {textList == null}");
        if (textField == null || textList == null || textList.Count == 0)
            return;
        textField.SetText(textList[next]);
    }
}
