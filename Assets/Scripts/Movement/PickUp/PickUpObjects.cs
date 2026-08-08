using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using FishNet.Object;
using Unity.VisualScripting;
using UnityEngine.Serialization;

public class PickUpObjects : NetworkBehaviour
{
    [SerializeField] GameObject characterCamera;
    [SerializeField] private float pickupDistance = 15;
    [SerializeField] private float forceDrop = 10f;
    [SerializeField] private List<GameObject> listObjectsPosition;

    private GameObject selectObject;
    private Queue<GameObject> objectsPool = new Queue<GameObject>();
    private bool isPickedUp;
    private RaycastHit hitRay;
    private float maxQuantityObjectsPool = 3;
    private bool purchasedUpgradeForSelection = false;


    // ReSharper disable Unity.PerformanceAnalysis
    public void OnPickedUp()
    {
        if (Physics.Raycast(characterCamera.transform.position, characterCamera.transform.forward, out hitRay,
                pickupDistance))
        {
            if (hitRay.transform.CompareTag("PickedUp")) WorkProject();
            //if (hitRay.transform.CompareTag("Machine")) InteractionWithMachines();
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Drop()
    {
        if (objectsPool.Count == 0) return;

        var obj = objectsPool.Dequeue();
        obj.GetComponent<Rigidbody>().isKinematic = false;
        obj.GetComponent<Rigidbody>().AddForce(characterCamera.transform.forward * forceDrop, ForceMode.Impulse);
        obj.transform.parent = null;
        obj = null;
        isPickedUp = false;
    }

    private void WorkProject()
    {
        selectObject = hitRay.transform.gameObject;
        selectObject.GetComponent<Rigidbody>().isKinematic = true;
        /*
        if (purchasedUpgradeForSelection)
        {
            maxQuantityObjectsPool = 2;
        }
        */
        if (objectsPool.Count < maxQuantityObjectsPool) objectsPool.Enqueue(selectObject);
        switch (objectsPool.Count)
        {
            case 1:
                selectObject.transform.parent = listObjectsPosition[0].transform;
                selectObject.transform.localPosition = listObjectsPosition[0].transform.localPosition;
                selectObject = null;
                break;
            case 2:
                selectObject.transform.parent = listObjectsPosition[1].transform;
                selectObject.transform.localPosition = listObjectsPosition[1].transform.localPosition;
                selectObject = null;
                break;
        }
    }

    private void InteractionWithMachines()
    {
    }
}