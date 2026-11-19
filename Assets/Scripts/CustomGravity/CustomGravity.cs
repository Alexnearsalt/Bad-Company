using UnityEngine;
using FishNet.Object;

public class CustomGravity : NetworkBehaviour
{
   [SerializeField] private Vector3 gravityDirection = new Vector3(0, 9.81f, 0);
    private Rigidbody rb;
    private Vector3 defaultGravity;
    private void Start()
    {
        rb = this.GetComponent<Rigidbody>();
        rb.useGravity = false;
        defaultGravity = gravityDirection;
    }

    private void FixedUpdate()
    {
        rb.AddForce(gravityDirection, ForceMode.Force);
    }
    
    public void SetGravity(Vector3 newGravity)
    {
        gravityDirection = newGravity;
        Debug.Log($"gravityDirection {gravityDirection} ");
    }

    public void ResetGravity()
    {
        gravityDirection = defaultGravity;
    }
}
