using System;
using UnityEngine;

public class EnableTut : MonoBehaviour
{
    [SerializeField] private GameObject tutorial;
    [SerializeField] private Cursor cursor;

    private void OnTriggerEnter(Collider other)
    {
        cursor.ShowCursor();
        tutorial.SetActive(true);
        this.gameObject.SetActive(false);
    }
}
