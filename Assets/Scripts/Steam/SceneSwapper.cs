using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Start()
    {
        SceneManager.LoadScene("ConnectionSceneSteam", LoadSceneMode.Additive);
    }
}