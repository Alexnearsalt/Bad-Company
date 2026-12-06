using System;
using FishNet.Object;
using UnityEngine;


public class ChangeMaterialZone : NetworkBehaviour
{
    [SerializeField] MaterialObject  materialObject;
    public event Action<Collider> OnChangeMaterialEnter;
    public event Action<Collider> OnChangeMaterialExit;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickedUp"))
        {
            materialObject.ChangeMaterialZoneEnter(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("PickedUp"))
        {
            materialObject.ChangeMaterialZoneExit(other);
        }
    }
}