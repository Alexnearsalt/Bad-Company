using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShouldNotDestroyed : MonoBehaviour
{

    [SerializeField] private List<GameObject> gameObjects;

    private void Awake()
    {
        foreach (var obj in gameObjects)
        {
            DontDestroyOnLoad(obj);
        }

    }
}