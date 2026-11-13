using System;
using FishNet.Object;
using UnityEngine;

public class TutFurnaceWork : NetworkBehaviour
{
    [SerializeField] private Furnace _furnace;
    
    private void OnTriggerEnter(Collider other)
    {
        _furnace.SetFuel(0);
        GetComponent<Collider>().enabled = false;
    }

    [ServerRpc(RequireOwnership = false)]
    public void DepleteFurnace()
    {
        _furnace.SetFuel(0);
    }
}
