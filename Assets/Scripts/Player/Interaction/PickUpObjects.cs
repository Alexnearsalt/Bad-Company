using FishNet.Component.Transforming;
using FishNet.Object;
using System;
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
    [SerializeField] private TMP_Text _interactionKey;
    [SerializeField] private TargetBracket bracket;

    [SerializeField] private InventoryUI inventoryUI;

    private struct Slot
    {
        public ItemInfo Item;
        public Rigidbody Body;
        private Renderer[] visuals;
        public NetworkTransform SyncTransform;
        private bool wasKinematic;

        public void Hold(ItemInfo item, Transform hand)
        {
            Item = item;
            Body = item.GetComponent<Rigidbody>();
            visuals = item.GetComponentsInChildren<Renderer>(true);
            SyncTransform = item.GetComponent<NetworkTransform>();
            wasKinematic = Body.isKinematic;
            Body.isKinematic = true;
            Body.detectCollisions = false;
            SetTransformSync(false);
            item.transform.SetParent(hand, true);
            item.transform.localPosition = hand.localPosition;
        }

        public void Release()
        {
            Item.transform.SetParent(null, true);
            Body.isKinematic = wasKinematic;
            Body.detectCollisions = true;
            SetTransformSync(true);
            Show(true);
            this = default;
        }

        private void SetTransformSync(bool enabled)
        {
            if (!SyncTransform)
                return;

            SyncTransform.SetSynchronizePosition(enabled);
            SyncTransform.SetSynchronizeRotation(enabled);
            SyncTransform.SetSynchronizeScale(enabled);
        }

        public void Show(bool visible)
        {
            foreach (var visual in visuals)
                visual.forceRenderingOff = !visible;
        }
    }

    private readonly Slot[] slots = new Slot[2];
    private RaycastHit hitRay;
    private bool _canClick = true;
    private Transform _currentTarget;

    public event Action InventoryChanged;
    public int SelectedSlot { get; private set; }
    private Transform Hand => listObjectsPosition[0].transform;
    public ItemInfo GetItem(int slot) => slots[slot].Item;

    public override void OnStartClient()
    {
        if (inventoryUI)
            inventoryUI.gameObject.SetActive(IsOwner);
    }

    public override void OnStopNetwork()
    {
        for (int i = 0; i < slots.Length; i++)
            SetSlot(i, null);
        SelectedSlot = 0;
    }

    private void Update()
    {
        if (IsOwner && _interactionKey)
            CheckObjectInfo();
    }

    [ServerRpc]
    public void SelectSlot(int slot)
    {
        if ((uint)slot < slots.Length && slot != SelectedSlot)
            SyncInventory(slots[0].Item, slots[1].Item, slot);
    }

    [ObserversRpc(BufferLast = true, RunLocally = true)]
    private void SyncInventory(ItemInfo first, ItemInfo second, int selected)
    {
        SelectedSlot = selected;
        SetSlot(0, first);
        SetSlot(1, second);
        InventoryChanged?.Invoke();
    }

    private void SetSlot(int index, ItemInfo item)
    {
        ref var slot = ref slots[index];
        if (slot.Item != item)
        {
            if (slot.Item)
                slot.Release();
            if (item)
                slot.Hold(item, Hand);
        }

        if (item)
            slot.Show(index == SelectedSlot);
    }

    private void ReplaceSelected(ItemInfo next, Vector3 velocity)
    {
        var previous = slots[SelectedSlot];
        if (SelectedSlot == 0)
            SyncInventory(next, slots[1].Item, 0);
        else
            SyncInventory(slots[0].Item, next, 1);

        if (!previous.Item)
            return;

        if (previous.Item.TryGetComponent<CustomGravity>(out var gravity))
            gravity.ResetGravity();
        previous.Body.linearVelocity = velocity;
        if (previous.SyncTransform)
            previous.SyncTransform.Teleport();
    }

    public void OnPickedUp()
    {
        if (!_canClick || !Physics.Raycast(Camera.transform.position, Camera.transform.forward,
                out hitRay, pickupDistance))
            return;

        var target = hitRay.transform;
        switch (target.tag)
        {
            case "PickedUp":
                if (target.TryGetComponent<ItemInfo>(out var item))
                {
                    PickUpServerRpc(item);
                    StartCoroutine(ClickCooldown());
                }
                break;
            case "Button":
                InteractionWithButtons();
                break;
            case "Machine":
            case "ItemExit":
            case "Furnace":
                if (target.TryGetComponent<IAcceptable>(out var acceptor) && acceptor is NetworkBehaviour receiver)
                {
                    AcceptorRPC(receiver);
                    StartCoroutine(ClickCooldown());
                }
                break;
        }
    }

    private bool InReach(Component target)
    {
        var origin = Camera.transform.position;
        return target && target.TryGetComponent<Collider>(out var collider)
            && (collider.bounds.ClosestPoint(origin) - origin).sqrMagnitude <= pickupDistance * pickupDistance;
    }

    [ServerRpc]
    private void PickUpServerRpc(ItemInfo item)
    {
        if (!InReach(item) || !item.CompareTag("PickedUp") || !item.GetComponent<Rigidbody>().detectCollisions)
            return;

        ReplaceSelected(item, transform.forward * 0.5f);
    }

    public void Drop() => DropServerRpc(Camera.transform.forward);

    [ServerRpc]
    private void DropServerRpc(Vector3 forward)
    {
        if (slots[SelectedSlot].Item && Mathf.Approximately(forward.sqrMagnitude, 1f))
            ReplaceSelected(null, (forward + Vector3.up * 0.15f).normalized * forceDrop);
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

    [ServerRpc]
    private void AcceptorRPC(NetworkBehaviour receiver)
    {
        var item = slots[SelectedSlot].Item;
        if (!item || !item.Info || !InReach(receiver) || receiver is not IAcceptable acceptor || !acceptor.CanAccept(item))
            return;

        acceptor.AcceptItem(item);
        ReplaceSelected(null, Vector3.zero);
        ServerManager.Despawn(item.NetworkObject);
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
                    _interactionKey.text = "[E]";
                    _text.text = tag == "Machine" ? "ПОЛОЖИТЬ" : "";
                    bracket.SetTarget(tag == "PickedUp" ? _currentTarget.gameObject : null);
                    if (tag == "PickedUp" && _currentTarget.TryGetComponent<ItemInfo>(out var item))
                        UpdateItemText(_currentTarget, item.Info);
                }
                return; 
            }
        }
        ClearItemInfo();
    }

    private void UpdateItemText(Transform target, ItemData data)
    {
        if (data == null)
            return;

        data.itemLocName.GetLocalizedStringAsync()
            .Completed += handle =>
        {
            if (target && target == _currentTarget)
                _text.text = handle.Result;
        };
    }

    private void ClearItemInfo()
    {
        if (_currentTarget is null)
            return;

        _currentTarget = null;
        _interactionKey.text = "";
        bracket.SetTarget(null);
        _text.text = "";
    }
}
