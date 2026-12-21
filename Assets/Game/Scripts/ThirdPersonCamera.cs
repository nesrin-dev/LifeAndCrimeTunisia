
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Third Person")]
    public float distance = 5f;
    public float height = 2f;

    [Header("First Person")]
    public float firstPersonFOV = 75f;
    public float thirdPersonFOV = 60f;

    [Header("Mouse")]
    public float sensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 60f;

    private float yaw;
    private float pitch = 15f;

    private bool isFirstPerson = false;
    private Camera cam;
    private Renderer[] playerRenderers;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (target != null)
        {
            playerRenderers =
                target.root.GetComponentsInChildren<Renderer>();
        }

        cam.fieldOfView = thirdPersonFOV;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            isFirstPerson = !isFirstPerson;

            foreach (Renderer r in playerRenderers)
            {
                r.enabled = !isFirstPerson;
            }

            cam.fieldOfView = isFirstPerson
                ? firstPersonFOV
                : thirdPersonFOV;
        }

        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (isFirstPerson)
        {
            transform.position = target.position;
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
        else
        {
            Quaternion rotation =
                Quaternion.Euler(pitch, yaw, 0f);

            Vector3 offset = rotation * new Vector3(
                0f, height, -distance
            );

            transform.position = target.position + offset;
            transform.LookAt(target.position);
        }
    }
}
