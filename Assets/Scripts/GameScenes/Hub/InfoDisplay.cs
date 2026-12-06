using System;
using TMPro;
using UnityEngine;

public class InfoDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text quotaText;
    private int _quota;
    [SerializeField] private TMP_Text moneyText;
    private int _money;

    private void Awake()
    {
        _money = ProgressManager.Instance.Data.money;
        _quota = ProgressManager.Instance.Data.finishedQuota;
        quotaText.SetText(_quota.ToString());
        moneyText.SetText(_money.ToString()); 
    }
}
