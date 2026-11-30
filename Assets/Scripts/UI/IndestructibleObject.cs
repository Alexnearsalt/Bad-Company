using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-32000)]
public class IndestructibleObject : MonoBehaviour
{

    //Под вопросом для UI элементов
    private static readonly HashSet<string> Alive = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Alive.Clear();

    private void Awake()
    {
        if (!Alive.Add(name))
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
    }
}