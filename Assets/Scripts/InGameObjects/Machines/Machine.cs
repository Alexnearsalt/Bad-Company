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

    public readonly SyncVar<int> MaterialsInside = new();
    public int MaxItems => maxItems;
    public bool IsWorking => MaterialsInside.Value >= maxItems;
    public bool CanAccept(ItemInfo item) => !IsWorking;

    [Server]
    public void AcceptItem(ItemInfo item)
    {
        currentItems.Add(item.Info);
        MaterialsInside.Value = currentItems.Count;
        if (IsWorking)
            StartWork();
    }

    private void StartWork()
    {
        var resultItem = _recipeManger.CheckRecipe(currentItems);
        currentItems.Clear();
        
        StartCoroutine(ProcessWork(resultItem));
    }
    
    private IEnumerator ProcessWork(ItemData resultItem)
    {
        yield return new WaitForSeconds(workTimer);

        OutputItem(resultItem);
        MaterialsInside.Value = 0;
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
