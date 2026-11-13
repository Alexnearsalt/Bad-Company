using UnityEngine;

public class TPManager : MonoBehaviour
{
    [SerializeField] private Teleport[] platforms;
    [SerializeField] private AudioSource _clip;
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            EnableAllPlatforms();
        }
    }
    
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
        platforms[index].GetComponent<AudioSource>().Play();
    }
    
    private void EnableAllPlatforms()
    {
        foreach (var platform in platforms)
        {
            platform.gameObject.SetActive(true);
        }
    }
}
