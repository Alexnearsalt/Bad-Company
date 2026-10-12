using System.Collections;
using System.Collections.Generic;
using FishNet;
using UnityEngine;
using FishNet.Object;
using UnityEngine.Serialization;

public class PickUpObjects : NetworkBehaviour
{
    [FormerlySerializedAs("cinemachineCamera")] [SerializeField] GameObject Camera;
    [SerializeField] private float pickupDistance = 15;
    [SerializeField] private float forceDrop = 10f;
    [SerializeField] private List<GameObject> listObjectsPosition;

    private GameObject selectObject;
    private Queue<GameObject> objectsPool = new Queue<GameObject>();
    private bool isPickedUp;
    private RaycastHit hitRay;
    private float maxQuantityObjectsPool = 3;
    private bool _canClick = true;


    // ReSharper disable Unity.PerformanceAnalysis
    public void OnPickedUp()
    {
        if (_canClick)
        {
            if (Physics.Raycast(Camera.transform.position,
                    Camera.transform.forward, 
                    out hitRay,
                    pickupDistance))
            {
                switch (hitRay.transform.tag)
                {
                    case "PickedUp":
                        WorkProject();
                        break;
                    case "Machine":
                        InteractionWithMachines();
                        break;
                    case "Button":
                        InteractionWithButtons();
                        break;
                    case "ItemExit":
                        InteractionWithExit();
                        break;
                    case "Furnace":
                        InteractionWithFurnace();
                        break;
                }
            }
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Drop()
    {
        if (objectsPool.Count == 0) return;

        var obj = objectsPool.Dequeue();
        obj.GetComponent<Rigidbody>().isKinematic = false;
        obj.GetComponent<Rigidbody>().AddForce(Camera.transform.forward * forceDrop, ForceMode.Impulse);
        obj.transform.parent = null;
        obj = null;
        isPickedUp = false;
    }

    private void WorkProject()
    {
        selectObject = hitRay.transform.gameObject;
        selectObject.GetComponent<Rigidbody>().isKinematic = true;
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

        StartCoroutine(ClickCooldown());
    }

    private void InteractionWithMachines()
    {
        var machine = hitRay.transform.GetComponent<Machine>();
        if (machine.IsWorking)
            return;
        if (objectsPool.Count == 0)
            return;
        var obj = objectsPool.Peek();
        MachineRPC(machine, obj);
        objectsPool.Dequeue();
        StartCoroutine(ClickCooldown());
    }

    [ServerRpc]
    private void MachineRPC(Machine machine, GameObject item)
    {
        var itemInfo = item.GetComponent<ItemInfo>();
        if (itemInfo == null || itemInfo.Info == null)
            return;
        if (machine.IsWorking)
            return;

        machine.InputItem(itemInfo.Info);
        InstanceFinder.ServerManager.Despawn(item);
    }

    private void InteractionWithButtons()
    {
        var button = hitRay.transform.GetComponent<PhysicalButton>();
        button.Click();
        StartCoroutine(ClickCooldown());
    }

    private void InteractionWithExit()
    {
        var itemExit = hitRay.transform.GetComponent<ItemExit>();
        if (objectsPool.Count == 0)
            return;
        var obj = objectsPool.Peek();
        ExitRPC(itemExit, obj);
        objectsPool.Dequeue();
        StartCoroutine(ClickCooldown());
    }

    /*
     * TODO:
     * Пары InteractionX+XRPC - сплошной бойлер и по-хорошему это дело нужно отрефакторить.
     * Но т.к я не отвечал за ItemExit и Machine, то лезть не буду. Как минимум пока что, не хватало еще все сломать.
     * Можно реализовать интерфейс IItemAcceptor с булефлагом CanAccept и методом AcceptItem, у каждого объекта-приемника уник. реализация
     * Далее можно будет написать один метод, который выполняет логику интеракта для каждого приемника, ориентируясь на наличие интерфейса на объекте
     */
    private void InteractionWithFurnace()
    {
        var furnace = hitRay.transform.GetComponent<Furnace>();
        if (objectsPool.Count == 0)
            return;
        var obj = objectsPool.Peek();
        FurnaceRPC(furnace, obj);
        objectsPool.Dequeue();
        StartCoroutine(ClickCooldown());
    }

    [ServerRpc]
    private void FurnaceRPC(Furnace furnace, GameObject item)
    {
        var itemInfo = item.GetComponent<ItemInfo>();
        if (itemInfo == null || itemInfo.Info == null)
            return;
        furnace.AcceptItem(itemInfo, item);
        InstanceFinder.ServerManager.Despawn(item);
    }

    [ServerRpc]
    private void ExitRPC(ItemExit itemExit, GameObject item)
    {
        var itemInfo = item.GetComponent<ItemInfo>();
        if (itemInfo == null || itemInfo.Info == null)
            return;
        
        itemExit.AcceptItem(itemInfo.Info);
        InstanceFinder.ServerManager.Despawn(item);
    }

    private IEnumerator ClickCooldown()
    {
        _canClick = false;

        yield return new WaitForSeconds(0.5f);

        _canClick = true;
    }
}