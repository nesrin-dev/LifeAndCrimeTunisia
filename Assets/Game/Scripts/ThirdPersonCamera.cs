
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 firstPersonOffset = new Vector3(0f, 1.65f, 0f);
    public Vector3 thirdPersonOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Third Person")]
    public float distance = 4f;
    public float minDistance = 1.5f;
    public float maxDistance = 6f;
    public float zoomSpeed = 2f;

    [Header("First Person")]
    public float firstPersonFOV = 75f;
    public float thirdPersonFOV = 65f;

    [Header("Mouse")]
    public float sensitivity = 2f;
    public float minPitch = -40f;
    public float maxPitch = 75f;

    [Header("Smoothing")]
    public float positionSmooth = 12f;
    public float rotationSmooth = 15f;
    public float fovSmooth = 8f;

    [Header("Camera Collision")]
    public float collisionRadius = 0.2f;
    public float collisionPadding = 0.1f;
    public LayerMask collisionLayers = ~0;

    private Camera cam;
    private float yaw;
    private float pitch = 12f;
    private float currentDistance;

    private bool isFirstPerson;
    private float targetFOV;

    private Transform cameraTarget;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (target == null)
        {
            Debug.LogError("Camera target is missing!");
            enabled = false;
            return;
        }

        cameraTarget = target;

        Vector3 angles = target.eulerAngles;
        yaw = angles.y;

        currentDistance = distance;
        targetFOV = thirdPersonFOV;

        cam.fieldOfView = thirdPersonFOV;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            isFirstPerson = !isFirstPerson;

            targetFOV = isFirstPerson
                ? firstPersonFOV
                : thirdPersonFOV;

            PlayerMovement movement =
                target.GetComponent<PlayerMovement>();

            if (movement != null)
            {
                movement.SetFirstPerson(isFirstPerson);
            }
        }

        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (!isFirstPerson)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        cam.fieldOfView = Mathf.Lerp(
            cam.fieldOfView,
            targetFOV,
            Time.deltaTime * fovSmooth
        );
    }

    void LateUpdate()
    {
        if (target == null) return;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (isFirstPerson)
        {
            Vector3 firstPosition =
                target.TransformPoint(firstPersonOffset);

            transform.position = Vector3.Lerp(
                transform.position,
                firstPosition,
                Time.deltaTime * positionSmooth
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                Time.deltaTime * rotationSmooth
            );
        }
        else
        {
            Vector3 pivot =
                target.position + thirdPersonOffset;

            Vector3 desiredPosition =
                pivot + rotation * new Vector3(0f, 0f, -distance);

            Vector3 direction =
                desiredPosition - pivot;

            float adjustedDistance = distance;

            if (Physics.SphereCast(
                pivot,
                collisionRadius,
                direction.normalized,
                out RaycastHit hit,
                distance,
                collisionLayers,
                QueryTriggerInteraction.Ignore))
            {
                adjustedDistance = Mathf.Max(
                    minDistance,
                    hit.distance - collisionPadding
                );
            }

            Vector3 finalPosition =
                pivot + rotation * new Vector3(
                    0f, 0f, -adjustedDistance
                );

            transform.position = Vector3.Lerp(
                transform.position,
                finalPosition,
                Time.deltaTime * positionSmooth
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                Time.deltaTime * rotationSmooth
            );
        }
    }
}
