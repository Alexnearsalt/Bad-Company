using FishNet.Object;
using UnityEngine;

public class ItemInfo : NetworkBehaviour
{
    [SerializeField] private ItemData _itemData;
    public ItemData Info => _itemData;
    
    private Rigidbody rb;
    private MeshRenderer renderer;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        renderer = GetComponentInChildren<MeshRenderer>();
    }

    public void Set()
    {
        transform.SetParent(null);
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        renderer.enabled = true;
        transform.localScale = Vector3.one;
    }
}
