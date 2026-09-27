using UnityEngine;


public class Cursor : MonoBehaviour
{
     private void Awake()
     {
         UnityEngine.Cursor.visible = false;
         UnityEngine.Cursor.lockState = CursorLockMode.Locked;
     }
}
