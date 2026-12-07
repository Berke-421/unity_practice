using UnityEngine;

public class Candle : MonoBehaviour
{
    [SerializeField] private Light candleLightYellow;
    [SerializeField] private Light candleLightRed;

    void Update()
    {
        float flicker = Mathf.PerlinNoise(Time.time * 5f, 0f);

        candleLightYellow.intensity = flicker * 20f + 7f;
        candleLightRed.intensity = flicker * 20f + 7f;
    }
}
