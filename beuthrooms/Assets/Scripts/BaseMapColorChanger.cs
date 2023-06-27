using UnityEngine;

public class BaseMapColorChanger : MonoBehaviour
{
    public float flickerSpeed = 5f;

    private Renderer renderer;
    private Material material;
    private Color originalColor;

    private float currentIntensity;
    private float flickerTimer;

    void Start()
    {
        renderer = GetComponent<Renderer>();
        material = renderer.material;
        originalColor = material.GetColor("_BaseColor");

        currentIntensity = 1f;
        flickerTimer = 1f / flickerSpeed;
    }

    void Update()
    {
        flickerTimer -= Time.deltaTime;

        if (flickerTimer <= 0f)
        {
            currentIntensity = Random.Range(0f, 1f);
            flickerTimer = 1f / flickerSpeed;
        }

        // Setze die Alpha-Komponente der Base Map-Farbe auf die aktuelle Intensität
        Color newColor = new Color(originalColor.r, originalColor.g, originalColor.b, currentIntensity);
        material.SetColor("_BaseColor", newColor);
    }
}
