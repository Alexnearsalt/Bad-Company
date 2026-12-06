using UnityEngine;
using UnityEngine.Events;

public class PhysicalButton : MonoBehaviour
{
    [SerializeField] private UnityEvent onClick;

    public void Click()
    {
        onClick?.Invoke();
    }
}
