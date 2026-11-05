using UnityEngine;

public class IndestructibleObject : MonoBehaviour
{
    private void Start()
    {
        DontDestroyOnLoad(gameObject);
       // Debug.Log(gameObject.name);
    }
}