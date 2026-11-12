using System;
using FishNet.Object;
using UnityEngine;

public class TutFurnaceWork : NetworkBehaviour
{
    [SerializeField] private Furnace _furnace;

    private void OnTriggerEnter(Collider other)
    {
        DepleteFuel();
    }

    public void DepleteFuel()
    {
        DepleteFuelRPC();
    }
    
    [Server]
    public void DepleteFuelRPC()
    {
        _furnace.currentFuel.Value = 0;
    }
}
