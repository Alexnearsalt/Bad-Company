using System.Collections;
using UnityEngine;

public class LightningController : MonoBehaviour
{
    [SerializeField] private Furnace furnace;
    [SerializeField] private Light[] lights;
    [SerializeField] private float transitionDuration = 2f;

    private float[] baseIntensities;
    private Coroutine fadeRoutine;

    /*
     * На каждой лампе 2 источника света для иммерсивности (сам пучок и свечение у источника).
     * В будущем вполне вероятно нужно будет придумать какую-то обертку, ибо ламп будет много и прокидывать все источники будет неприятно
     */

    void Awake()
    {
        //Сохраняем начальную интенсивность каждого источника света (максимальный эталон)
        baseIntensities = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
            baseIntensities[i] = lights[i].intensity;
    }

    void OnEnable()
    {
        furnace.OnFuelDepleted += HandleDepleted;
        furnace.OnFuelIgnited += HandleIgnited;
    }

    private void OnDisable()
    {
        furnace.OnFuelDepleted -= HandleDepleted;
        furnace.OnFuelIgnited -= HandleIgnited;
    }

    private void HandleDepleted() { Debug.Log("HandleDepleted CALLED"); StartFade(0f);}
    private void HandleIgnited() => StartFade(1f);

    private void StartFade(float targetMultiplier)
    {
        if (fadeRoutine != null) 
            StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeLights(targetMultiplier));
    }

    private IEnumerator FadeLights(float targetMultiplier)
    {
        //Определяем интенсивность в данный момент времени
        var startValues = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
            startValues[i] = lights[i].intensity;
        //Итерация длиной в transitionDuration, нормализуем значение и в зависимости от него меняем интенсивности
        var value = 0f;
        while (value < transitionDuration)
        {
            value += Time.deltaTime;
            var normalizedValue = Mathf.InverseLerp(0f, transitionDuration, value);
            for (int i = 0; i < lights.Length; i++)
                lights[i].intensity = Mathf.Lerp(startValues[i], baseIntensities[i] * targetMultiplier, normalizedValue);
            yield return null;
        }
    }
}
