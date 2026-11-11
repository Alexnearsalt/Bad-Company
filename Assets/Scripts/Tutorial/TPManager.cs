using UnityEngine;

public class TPManager : MonoBehaviour
{
    [SerializeField] private Teleport[] platforms;
    
    private void Awake()
    {
        foreach (var platform in platforms)
        {
            platform.gameObject.SetActive(false);
        }
    }
    
    public void EnablePlatform(int index)
    {
        if (index < 0 || index >= platforms.Length)
            return;

        platforms[index].gameObject.SetActive(true);
    }
}
