using System.Collections.Generic;
using UnityEngine;

public class Machine : MonoBehaviour
{
    [SerializeField] private List<ItemData> currentItems;
    [SerializeField] private int maxItems = 2;
    [SerializeField] private RecipeManger _recipeManger;

    public void InputItem(ItemData item)
    {
        Debug.Log(item.itemName);
        currentItems.Add(item);
        if (currentItems.Count >= maxItems)
            StratWork();
            
    }

    private void StratWork()
    {
        var resultItem = _recipeManger.CheckRecipe(currentItems);
        OutputItem(resultItem);
        //Запустить здесь корутину
    }

    private void OutputItem(ItemData item)
    {
        Debug.Log(item.itemName);
    }
}
