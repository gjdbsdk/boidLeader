using UnityEngine;

public class AquariumWaterEffect : MonoBehaviour
{
    [Header("빛 일렁임 설정")]
    public Light[] waterLights;      
    public float minIntensity = 300f;
    public float maxIntensity = 700f; 
    public float waveSpeed = 1.5f;    
    public float moveRange = 2.0f;    

    [Header("물결 표면 흐름 설정")]
    public float scrollSpeedX = 0.03f;
    public float scrollSpeedY = 0.02f;

    private Renderer waterRenderer;
    private Vector3[] initialPositions;

    void Start()
    {
        waterRenderer = GetComponent<Renderer>();

        if (waterLights != null)
        {
            initialPositions = new Vector3[waterLights.Length];
            for (int i = 0; i < waterLights.Length; i++)
            {
                if (waterLights[i] != null)
                {
                    initialPositions[i] = waterLights[i].transform.localPosition;
                }
            }
        }
    }

    void Update()
    {
        if (waterLights != null)
        {
            for (int i = 0; i < waterLights.Length; i++)
            {
                if (waterLights[i] != null)
                {
                    float t = 0.5f + Mathf.Sin(Time.time * waveSpeed + i) / 2.0f;
                    waterLights[i].intensity = Mathf.Lerp(minIntensity, maxIntensity, t);

                    float offsetX = Mathf.Sin(Time.time * waveSpeed + i) * moveRange;
                    float offsetZ = Mathf.Cos(Time.time * waveSpeed * 0.8f + i) * moveRange;
                    waterLights[i].transform.localPosition = initialPositions[i] + new Vector3(offsetX, 0f, offsetZ);
                }
            }
        }

        if (waterRenderer != null)
        {
            Vector2 offset = new Vector2(Time.time * scrollSpeedX, Time.time * scrollSpeedY);
            waterRenderer.material.SetTextureOffset("_BaseMap", offset);
            waterRenderer.material.SetTextureOffset("_BumpMap", offset);
        }
    }
}