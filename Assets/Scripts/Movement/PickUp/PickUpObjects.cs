using UnityEngine;
using FishNet.Object;
using Unity.VisualScripting;

public class PickUpObjects : NetworkBehaviour
{
    [SerializeField] GameObject cinemachineCamera;
    [SerializeField] private GameObject objectPosition;
    [SerializeField] private float pickupDistance = 15;
    [SerializeField] private float forceDrop = 10f;
    private GameObject firstObject, secondObject;
    private bool isPickedUp;
    private RaycastHit hit;


    // ReSharper disable Unity.PerformanceAnalysis
    public void OnPickedUp()
    {
        if (Physics.Raycast(cinemachineCamera.transform.position, cinemachineCamera.transform.forward, out hit,
                pickupDistance))
        {
            if (hit.transform.tag == "PickedUp")
            {
                if (isPickedUp) Drop();
                firstObject = hit.transform.gameObject;
                firstObject.GetComponent<Rigidbody>().isKinematic = true;
                firstObject.transform.parent = transform;
                firstObject.transform.localPosition = objectPosition.transform.localPosition;
                //firstObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                isPickedUp = true;
            }
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Drop()
    {
        if (firstObject == null) return;
        Rigidbody rb = firstObject.GetComponent<Rigidbody>();
        firstObject.GetComponent<Rigidbody>().isKinematic = false;
        rb.AddForce(cinemachineCamera.transform.forward * forceDrop,  ForceMode.Impulse);
        
        firstObject.transform.parent = null;
        
        isPickedUp = false;
        firstObject = null;
    }
}