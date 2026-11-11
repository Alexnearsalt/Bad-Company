using System;
using System.Linq;
using UnityEngine;

public class ItemsCheck : MonoBehaviour
{
    [SerializeField] private Collider[] _objects;
    [SerializeField] private TPManager _tpManager;
    private int amount = 4;

    private void OnTriggerEnter(Collider other)
    {
        if (_objects.Contains(other))
            amount -= 1;
        if (amount <= 0)
            _tpManager.EnablePlatform(0);
            
    }
}
