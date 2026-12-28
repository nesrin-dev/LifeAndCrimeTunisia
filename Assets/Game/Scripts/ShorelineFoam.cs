using UnityEngine;

public class ShorelineFoam : MonoBehaviour
{
    public float movementDistance = 0.5f;
    public float waveSpeed = 1.5f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * waveSpeed)
                         * movementDistance;

        transform.position = startPosition
                           + Vector3.left * movement;
    }
}