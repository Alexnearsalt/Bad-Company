using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Machine : MonoBehaviour
{
    [SerializeField] private List<ItemData> currentItems;
    [SerializeField] private int maxItems = 2;
    [SerializeField] private RecipeManger _recipeManger;

    [SerializeField] private float workTimer = 10f;

    private bool _isWorking;

    public void InputItem(ItemData item)
    {
        if(_isWorking)
            return;
        Debug.Log(item.itemName);
        currentItems.Add(item);
        if (currentItems.Count >= maxItems)
            StratWork();
            
    }

    private void StratWork()
    {
        _isWorking = true;
        var resultItem = _recipeManger.CheckRecipe(currentItems);
        currentItems.Clear();
        
        StartCoroutine(ProcessWork(resultItem));
    }
    
    private IEnumerator ProcessWork(ItemData resultItem)
    {
        yield return new WaitForSeconds(workTimer);

        OutputItem(resultItem);
        _isWorking = false;
    }
    
    private void OutputItem(ItemData item)
    {
        Debug.Log(item.itemName);
    }
}
