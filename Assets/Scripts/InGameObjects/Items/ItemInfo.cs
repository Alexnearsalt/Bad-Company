using FishNet.Object;
using UnityEngine;

public class ItemInfo : NetworkBehaviour
{
    [SerializeField] private ItemData _itemData;
    [SerializeField] private Sprite icon;

    public ItemData Info => _itemData;
    public Sprite Icon => icon;

    private Rigidbody rb;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponentInChildren<MeshRenderer>();
    }

    public void Set()
    {
        transform.SetParent(null);
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        meshRenderer.enabled = true;
        transform.localScale = Vector3.one;
    }
}
