using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class RecipeCipher : MonoBehaviour
{
    [SerializeField] private List<RecipeManger> _recipeMangers; 
    [SerializeField] private List<ItemData> items;

    private Dictionary<ItemData, int> itemPict;
    private Dictionary<RecipeManger, int> machinePict;
    private List<int> indexes;
    private int imagesCount = 16;//Количество спрайтов в EmojiOne

    [SerializeField] private List<string> recipesText = new List<string>();
    [SerializeField] private List<string> itemsText = new List<string>();
    [SerializeField] private List<string> machineText = new List<string>();
    public List<string> RecipesText => recipesText;
    public List<string> ItemsText => itemsText;
    public List<string> MachineText => machineText;

    public event Action<List<string>> RecipesCiphered;
    public event Action<List<string>> ItemsCiphered;
    public event Action<List<string>> MachinesCiphered;

    private void Awake()
    {
        BuildDicts();
        Cipher();
    }

    private void BuildDicts()
    {
        itemPict = new Dictionary<ItemData, int>();
        machinePict = new Dictionary<RecipeManger, int>();

        foreach (var item in items)
        {
            itemPict.Add(item, 0);
        }
        foreach (var recipe in _recipeMangers)
        {
            machinePict.Add(recipe, 0);
        }
    }

    private void ResetIndexes()
    {
        indexes = new List<int>();
        for (int i = 0; i < imagesCount; i++)
        {
            indexes.Add(i);
        }
    }

    private void Cipher()
    {
        ResetIndexes();
        foreach (var key in itemPict.Keys.ToList())
        {
            var index = Random.Range(0, indexes.Count);
            itemPict[key] = indexes[index];
            indexes.RemoveAt(index);
        }

        foreach (var key in machinePict.Keys.ToList())
        {
            var index = Random.Range(0, indexes.Count);
            machinePict[key] = indexes[index];
            indexes.RemoveAt(index);
        }
        Debug.Log("ciphered");
        FormRecipeText();
        FormItemsText();
        FormMachineText();
    }

    private void FormRecipeText()
    {
        foreach (var recipeManger in _recipeMangers)
        {
            foreach (var recipe in recipeManger.Recipes)
            {
                switch (recipe.itemsCount)
                {
                    case 2:
                    {
                        var firstItem = recipe.neededItems[0];
                        var secondItem = recipe.neededItems[1];
                        var machine = recipeManger;
                        var result = recipe.resultItem;
                        var text = $"Возьми <sprite index={itemPict[firstItem]}> и <sprite index={itemPict[secondItem]}>. Помести их в " +
                                   $"<sprite index={machinePict[machine]}>, чтобы получить <sprite index={itemPict[result]}>.";
                        recipesText.Add(text);
                        break;
                    }
                    case 1:
                    {
                        var firstItem = recipe.neededItems[0];
                        var machine = recipeManger;
                        var result = recipe.resultItem;
                        var text = $"Возьми <sprite index={itemPict[firstItem]}>. Помести это в " +
                                   $"<sprite index={machinePict[machine]}>, чтобы получить <sprite index={itemPict[result]}>.";
                        recipesText.Add(text);
                        break;
                    }
                    case 3:
                    {
                        var firstItem = recipe.neededItems[0];
                        var secondItem = recipe.neededItems[1];
                        var thirdItem = recipe.neededItems[2];
                        var machine = recipeManger;
                        var result = recipe.resultItem;
                        var text = $"Возьми <sprite index={itemPict[firstItem]}>, <sprite index={itemPict[secondItem]}> и <sprite index={itemPict[thirdItem]}>. Помести их в " +
                                   $"<sprite index={machinePict[machine]}>, чтобы получить <sprite index={itemPict[result]}>.";
                        recipesText.Add(text);
                        break;
                    }
                }
            }
        }
        RecipesCiphered?.Invoke(recipesText);
    }

    private void FormItemsText()
    {
        foreach (var dictItem in itemPict)
        {
            var itemData = dictItem.Key;
            var text = $"{itemData.itemName} = <sprite index={itemPict[itemData]}>";
            itemsText.Add(text);
        }
        ItemsCiphered?.Invoke(itemsText);
    }

    private void FormMachineText()
    {
        foreach (var dictItem in machinePict)
        {
            var machineData = dictItem.Key;
            var text = $"{machineData.MachineName} = <sprite index={machinePict[machineData]}>";
            machineText.Add(text);
        }
        MachinesCiphered?.Invoke(machineText);
    }
}
