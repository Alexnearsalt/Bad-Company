using System;
using System.Collections;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class QuotaUI : MonoBehaviour
{
    [FormerlySerializedAs("text")] [SerializeField] private TMP_Text timerTMP;
    [SerializeField] private int timer;
    private DateTime curTime;
    
    // public void SetTimer(DateTime endTime)
    // { 
    //     curTime = CheckGlobalTime();
    //     var timeSpan = endTime - curTime;
    //     timer = (int)timeSpan.TotalSeconds;
    //     timerTMP.text = timer.ToString();
    //     StartCoroutine(QuotaTimer());
    // }

    public void StopTimer()
    {
        // StopCoroutine(QuotaTimer());
        timer = 0;
        timerTMP.text = timer.ToString();
    }
    
    // private IEnumerator QuotaTimer()
    // {
    //     while (timer >= 0)
    //     {
    //         yield return new WaitForSeconds(1f);
    //         timer--;
    //         timerTMP.text = timer.ToString();
    //     }
    // }
    
    // DateTime CheckGlobalTime()
    // {
    //     var www = new WWW("https://google.com");
    //     while (!www.isDone && www.error == null)
    //         Thread.Sleep(1);
    //
    //     var str = www.responseHeaders["Date"];
    //     DateTime dateTime;
    //
    //     if (!DateTime.TryParse(str, out dateTime))
    //         return DateTime.MinValue;
    //
    //     return dateTime.ToUniversalTime();
    // }

    public void DisplayTime(float time)
    {
        timerTMP.text = time.ToString();
    }
}
