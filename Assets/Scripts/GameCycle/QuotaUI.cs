using TMPro;
using UnityEngine;

public class QuotaUI : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    public void SetTimer(float time)
    {
        text.text = time.ToString();
    }
}
