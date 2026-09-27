using System.Collections;
using System.Collections.Generic;
using UnityEngine; 

public class ShouldNotDestroyed : MonoBehaviour
{
    [SerializeField] GameObject gameObject1;
    [SerializeField] GameObject gameObject2;
    [SerializeField] GameObject gameObject3;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject1);
       // DontDestroyOnLoad(gameObject2);
       // DontDestroyOnLoad(gameObject3);
    }
}