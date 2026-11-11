using System;
using UnityEngine;

public class EnableTut : MonoBehaviour
{
    [SerializeField] private GameObject tutorial;
    private void OnTriggerEnter(Collider other)
    {
        tutorial.SetActive(true);
        this.gameObject.SetActive(false);
    }
}
