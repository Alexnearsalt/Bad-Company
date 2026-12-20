using System;
using TMPro;
using UnityEngine;

public class InfoDisplay : MonoBehaviour
{
    [Zenject.Inject] private ProgressManager progress;
    [SerializeField] private TMP_Text quotaText;
    private int _quota;
    [SerializeField] private TMP_Text moneyText;
    private int _money;

    private void Awake()
    {
        _money = progress.Data.money;
        _quota = progress.Data.finishedQuota;
        quotaText.SetText(_quota.ToString());
        moneyText.SetText(_money.ToString()); 
    }
}
