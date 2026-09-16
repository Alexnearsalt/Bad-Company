using System.Collections;
using System.Collections.Generic;
using FishNet;
using FishNet.Object;
using UnityEngine;

public class Machine : NetworkBehaviour
{
    [SerializeField] private List<ItemData> currentItems;
    [SerializeField] private int maxItems = 2;
    [SerializeField] private RecipeManger _recipeManger;

    [SerializeField] private float workTimer = 10f;

    [SerializeField] private Transform outputPoint;

    private bool _isWorking;
    public bool IsWorking => _isWorking;
    
    [Server]
    public void InputItem(ItemData item)
    {
        if(_isWorking)
            return;
        // Debug.Log(item.itemName);
        currentItems.Add(item);
        if (currentItems.Count >= maxItems)
            StartWork();
    }

    private void StartWork()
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
        var itemPref = 
            NetworkManager.GetPooledInstantiated(
                item.prefab,
                outputPoint.position,
                outputPoint.rotation,
                true);
        ServerManager.Spawn(itemPref);
        var itemInfo = itemPref.GetComponent<ItemInfo>();
        itemInfo.Set();
        Debug.Log(item.itemName);
    }
}
