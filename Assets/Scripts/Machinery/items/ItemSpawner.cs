using System;
using System.Collections;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] private int amount;
    private readonly SyncVar<int> _amount = new SyncVar<int>();
    [SerializeField] private ItemData _item;
    [SerializeField] private Transform outputPoint;
    [SerializeField] private float spawnDelay = 1f;

    public Action itemDepleted;

    public override void OnStartServer()
    {
        base.OnStartServer();

        _amount.Value = amount;

        if (_amount.Value <= 0)
            return;

        SpawnItem();
        _amount.Value--;
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (_amount.Value <= 0)
        {
            ItemDepleted();
            return;
        }
        SpawnItem();
        _amount.Value -= 1;
    }

    private void ItemDepleted()
    {
        itemDepleted?.Invoke();
    }
    
    private IEnumerator SpawnItems()
    {
        while (_amount.Value > 0)
        {
            SpawnItem();
            _amount.Value--;

            if (_amount.Value > 0)
                yield return new WaitForSeconds(spawnDelay);
        }
    }
    
    private void SpawnItem()
    {
        var itemPref = NetworkManager.GetPooledInstantiated(
            _item.prefab,
            outputPoint.position,
            outputPoint.rotation,
            true
        );
        ServerManager.Spawn(itemPref);
        var itemInfo = itemPref.GetComponent<ItemInfo>();
        itemInfo.Set();
    }
}
