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

    private List<string> recipesText = new List<string>();
    public List<string> RecipesText => recipesText;

    private void Awake()
    {
        BuildDicts();
        ResetIndexes();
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
        ToText();
    }
    //TODO: Поменять на TextForCapitan и добавить текст для 1 и 3 элементных рецептов
    private void ToText()
    {
        foreach (var recipeManger in _recipeMangers)
        {
            foreach (var recipe in recipeManger.Recipes)
            {
                if (recipe.itemsCount == 2)
                {
                    var firstItem = recipe.neededItems[0];
                    var secondItem = recipe.neededItems[1];
                    var machine = recipeManger;
                    var result = recipe.resultItem;
                    var text = $"Возьми <sprite index={itemPict[firstItem]}> и <sprite index={itemPict[secondItem]}>. Помести их в " +
                               $"<sprite index={machinePict[machine]}>, чтобы получить <sprite index={itemPict[result]}>.";
                    recipesText.Add(text);
                }
            }
        }
    }
    
    //TODO: Добавить создание текста для скалада и цеха
}
