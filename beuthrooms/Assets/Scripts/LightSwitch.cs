using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light targetLight;
    public float delayBetweenToggle = 20f;
    public float delayOff = 5f;

    private bool isLightOff = false;

    private void Start()
    {
        InvokeRepeating("ToggleLight", delayBetweenToggle, delayBetweenToggle);
    }

    private void ToggleLight()
    {
        if (isLightOff)
        {
            targetLight.enabled = true; // Schalte das Licht wieder ein
            isLightOff = false;
        }
        else
        {
            targetLight.enabled = false; // Schalte das Licht aus
            isLightOff = true;
            Invoke("TurnOnLight", delayOff); // Schalte das Licht nach 'delayOff' Sekunden wieder ein
        }
    }

    private void TurnOnLight()
    {
        targetLight.enabled = true; // Schalte das Licht wieder ein
        isLightOff = false;
    }
}
