using System;
using System.Collections;
using UnityEngine;

public class TutFinish : MonoBehaviour
{
    [SerializeField] private ItemSpawner _itemSpawner;
    [SerializeField] private GameObject finalCanvas;

    private void OnEnable()
    {
        _itemSpawner.itemDepleted += Depleted;
    }

    private void OnDisable()
    {
        _itemSpawner.itemDepleted -= Depleted;
    }

    private void Depleted()
    {
        StartCoroutine(ShowFinalCanvas());
    }
    
    private IEnumerator ShowFinalCanvas()
    {
        yield return new WaitForSeconds(5f);

        finalCanvas.SetActive(true);
    }
}
