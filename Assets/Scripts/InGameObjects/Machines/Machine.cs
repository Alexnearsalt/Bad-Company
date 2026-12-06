using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Machine : NetworkBehaviour, IAcceptable
{
    [SerializeField] private List<ItemData> currentItems;
    [SerializeField] private int maxItems = 2;
    [SerializeField] private RecipeManger _recipeManger;

    [SerializeField] private float workTimer = 10f;

    [SerializeField] private Transform outputPoint;

    public readonly SyncVar<bool> _isWorking = new();
    public bool IsWorking => _isWorking.Value;
    public bool CanAccept(ItemInfo item) => !_isWorking.Value;

    [Server]
    public void AcceptItem(ItemInfo item)
    {
        if(_isWorking.Value)
            return;
        // Debug.Log(item.itemName);
        currentItems.Add(item.Info);
        if (currentItems.Count >= maxItems)
            StartWork();
    }

    private void StartWork()
    {
        _isWorking.Value = true;
        var resultItem = _recipeManger.CheckRecipe(currentItems);
        currentItems.Clear();
        
        StartCoroutine(ProcessWork(resultItem));
    }
    
    private IEnumerator ProcessWork(ItemData resultItem)
    {
        yield return new WaitForSeconds(workTimer);

        OutputItem(resultItem);
        _isWorking.Value = false;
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
        Debug.Log(item.itemLocName.GetLocalizedString());
    }
}
