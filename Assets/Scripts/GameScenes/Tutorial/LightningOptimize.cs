using NUnit.Framework;
using UnityEngine;

public class LightningOptimize : MonoBehaviour
{
    [SerializeField] private GameObject lights;
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            lights.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            lights.SetActive(false);
    }
}
