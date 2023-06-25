using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaLightFlicker : MonoBehaviour
{
    public float minIntensity = 0.2f; // Minimale Intensität des Bereichslichts
    public float maxIntensity = 1000f; // Maximale Intensität des Bereichslichts
    public float flickerSpeed = 12f; // Geschwindigkeit des Flackerns

    private Light areaLight;
    private float originalIntensity;

    void Start()
    {
        areaLight = GetComponent<Light>();
        originalIntensity = areaLight.intensity;
        StartCoroutine(FlickerAreaLight());
    }

    IEnumerator FlickerAreaLight()
    {
        while (true)
        {
            float randomIntensity = Random.Range(minIntensity, maxIntensity);
            areaLight.intensity = randomIntensity;

            yield return new WaitForSeconds(1f / flickerSpeed);
        }
    }

    void OnDisable()
    {
        // Zurücksetzen der Intensität des Bereichslichts, wenn das Skript deaktiviert wird
        areaLight.intensity = originalIntensity;
    }
}
