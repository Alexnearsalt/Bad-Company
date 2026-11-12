using System;
using UnityEngine;

public class TutFinish : MonoBehaviour
{
    [SerializeField] private ItemSpawner _itemSpawner;
    [SerializeField] private GameObject finalCanvas;

    private void OnEnable()
    {
        _itemSpawner.fuelDepleted += Depleted;
    }

    private void OnDisable()
    {
        _itemSpawner.fuelDepleted -= Depleted;
    }

    private void Depleted()
    {
        finalCanvas.gameObject.SetActive(true);
    }
}
