
using UnityEngine;

public class WaterMovement : MonoBehaviour
{
    public float speedX = 0.02f;
    public float speedY = 0.01f;

    public float waveSpeedX = 0.015f;
    public float waveSpeedY = 0.01f;

    private Renderer waterRenderer;
    private Material waterMaterial;

    void Start()
    {
        waterRenderer = GetComponent<Renderer>();
        waterMaterial = waterRenderer.material;
    }

    void Update()
    {
        Vector2 waterMovement = new Vector2(
            speedX * Time.time,
            speedY * Time.time
        );

        Vector2 waveMovement = new Vector2(
            waveSpeedX * Time.time,
            waveSpeedY * Time.time
        );

        waterMaterial.mainTextureOffset = waterMovement;

        waterMaterial.SetTextureOffset(
            "_DetailAlbedoMap",
            waveMovement
        );

        waterMaterial.SetTextureOffset(
            "_DetailNormalMap",
            waveMovement
        );
    }
}
