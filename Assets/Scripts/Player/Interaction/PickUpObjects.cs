using FishNet;
using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class PickUpObjects : NetworkBehaviour
{
    [FormerlySerializedAs("cinemachineCamera")] [SerializeField] GameObject Camera;
    [SerializeField] private float pickupDistance = 15;
    [SerializeField] private float forceDrop = 1f;
    [SerializeField] private List<GameObject> listObjectsPosition;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private TargetBracket bracket;

    private GameObject selectObject;
    private Queue<GameObject> objectsPool = new Queue<GameObject>();
    private bool isPickedUp;
    private RaycastHit hitRay;
    private float maxQuantityObjectsPool = 3;
    private bool _canClick = true;
    private Transform _currentTarget;
    private ItemInfo _currentItemInfo;
    private ItemData _currentItemData;

    // ReSharper disable Unity.PerformanceAnalysis
    private void Update()
    {
        CheckObjectInfo();
    }
    //Сделать игнорирование для зоны гравитации через Raycast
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
        var netObj = obj.GetComponent <NetworkObject>();
        var itemInfo = obj.GetComponent<ItemInfo>();
        if (itemInfo == null || !acceptor.CanAccept(itemInfo))
            return;
        AcceptorRPC(acceptorBehaviour, netObj);
        objectsPool.Dequeue();
        StartCoroutine(ClickCooldown());
    }

    [ServerRpc]
    private void AcceptorRPC(NetworkBehaviour acceptorBehaviour, NetworkObject item)
    {
        if (acceptorBehaviour is not IAcceptable acceptor)
            return;
        var itemInfo = item.GetComponent<ItemInfo>();
        if (itemInfo == null) 
        {
            Debug.LogWarning($"AcceptorRPC: ItemInfo is missing on object {item.name}");
            return;
        }
        if (itemInfo == null || itemInfo.Info == null)
            return;
        if (!acceptor.CanAccept(itemInfo))
            return;
        acceptor.AcceptItem(itemInfo);
        InstanceFinder.ServerManager.Despawn(item);
    }
    
    private void CheckObjectInfo()
    {
        if (Physics.Raycast(Camera.transform.position, 
                Camera.transform.forward, 
                out var hit, 
                pickupDistance))
        {
            var tag = hit.transform.tag;
            
            if (tag is "PickedUp" or "Button" or "Machine" or "ItemExit" or "Furnace")
            {
                if (_currentTarget != hit.transform)
                {
                    _currentTarget = hit.transform;
                    if (tag == "PickedUp")
                    {
                        bracket.SetTarget(hit.transform.gameObject);
                        _currentItemInfo = hit.transform.GetComponent<ItemInfo>();
                        _currentItemData = _currentItemInfo != null ? _currentItemInfo.Info : null;
                        UpdateItemText();
                    }
                    else
                    {
                        _currentItemInfo = null;
                        _currentItemData = null;
                        _text.text = "E";
                    }
                }
                return; 
            }
        }
        ClearItemInfo();
    }
    private void UpdateItemText()
    {
        if (_currentItemData == null)
            return;

        _currentItemData.itemLocName.GetLocalizedStringAsync()
            .Completed += handle =>
        {
            if (_currentTarget == null)
                return;

            _text.text = "E \n" + handle.Result;
        };
    }
    private void ClearItemInfo()
    {
        if (_currentTarget == null)
            return;

        _currentTarget = null;
        _currentItemInfo = null;
        _currentItemData = null;
        bracket.SetTarget(null);
        _text.text = "";
    }
}