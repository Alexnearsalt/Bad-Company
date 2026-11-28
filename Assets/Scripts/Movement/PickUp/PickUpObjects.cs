using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PickUpObjects : NetworkBehaviour
{
    [FormerlySerializedAs("cinemachineCamera")] [SerializeField] GameObject Camera;
    [SerializeField] private float pickupDistance = 15;
    [SerializeField] private float forceDrop = 1f;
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
                    case "Button":
                        InteractionWithButtons();
                        break;
                    case "Machine":
                    case "ItemExit":
                    case "Furnace":
                        InteractionWithAcceptor();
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
        var rb = obj.GetComponent<Rigidbody>();
        var cg = obj.GetComponent<CustomGravity>();
        rb.isKinematic = false;
        if (cg != null) cg.ResetGravity();
        var direction = (Camera.transform.forward + Vector3.up * 0.15f).normalized;
        rb.AddForce(direction * forceDrop, ForceMode.VelocityChange);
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

    private void InteractionWithButtons()
    {
        var button = hitRay.transform.GetComponent<PhysicalButton>();
        button.Click();
        StartCoroutine(ClickCooldown());
    }

    private IEnumerator ClickCooldown()
    {
        _canClick = false;

        yield return new WaitForSeconds(0.5f);

        _canClick = true;
    }

    private void InteractionWithAcceptor()
    {
        if (!hitRay.transform.TryGetComponent<IAcceptable>(out var acceptor))
            return;
        if (acceptor is not NetworkBehaviour acceptorBehaviour)
            return;
        if (objectsPool.Count == 0)
            return;
        var obj = objectsPool.Peek();
        var itemInfo = obj.GetComponent<ItemInfo>();
        if (itemInfo == null || !acceptor.CanAccept(itemInfo))
            return;
        AcceptorRPC(acceptorBehaviour, obj);
        objectsPool.Dequeue();
        StartCoroutine(ClickCooldown());
    }

    [ServerRpc]
    private void AcceptorRPC(NetworkBehaviour acceptorBehaviour, GameObject item)
    {
        if (acceptorBehaviour is not IAcceptable acceptor)
            return;
        var itemInfo = item.GetComponent<ItemInfo>();
        if (itemInfo == null || itemInfo.Info == null)
            return;
        if (!acceptor.CanAccept(itemInfo))
            return;
        acceptor.AcceptItem(itemInfo);
        InstanceFinder.ServerManager.Despawn(item);
    }
}