using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class RecipeManger : MonoBehaviour
{
    [SerializeField] private List<MachineRecipe> recipes;
    [SerializeField] private ItemData trash;
    [SerializeField] private string machineName;
    public string MachineName => machineName;
    public List<MachineRecipe> Recipes => recipes;

    public ItemData CheckRecipe(List<ItemData> items)
    {
        foreach (var recipe in recipes)
        {
            var itemCompare = new HashSet<ItemData>(recipe.neededItems).SetEquals(items);
            if (itemCompare)
                return recipe.resultItem;
        }
        return trash;
    }
}
