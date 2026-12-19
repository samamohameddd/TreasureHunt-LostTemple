using UnityEngine;

/// <summary>
/// Third-person orbit camera (this is the VIEW transformation of our game).
/// Mouse X/Y changes yaw/pitch, the camera sits "distance" behind a pivot above the player.
/// Features: smoothing, pitch limits, wall avoidance (SphereCast), ground clamp, cinematic intro fly-in.
/// ATTACH TO: Main Camera. Reference: target (Player).
/// </summary>
[RequireComponent(typeof(Camera))]
public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f);
    public float distance = 6f;
    public float minDistance = 1.2f;
    public float mouseSensitivity = 3f;
    public float minPitch = -5f;     // prevents looking from under the ground
    public float maxPitch = 65f;     // prevents flipping over the top
    public float positionSmoothTime = 0.05f;
    public float collisionRadius = 0.3f;
    public float minHeightAboveGround = 0.4f;

    private float yaw;
    private float pitch = 20f;
    private float currentDistance;
    private Vector3 velocity;

    void Start()
    {
        Camera cam = GetComponent<Camera>();
        cam.orthographic = false;      // PERSPECTIVE projection
        cam.fieldOfView = 60f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 250f;
        if (target != null) yaw = target.eulerAngles.y;
        currentDistance = distance;
    }

    void LateUpdate()
    {
        if (target == null) return;
        GameManager gm = GameManager.Instance;
        Vector3 pivot = target.position + pivotOffset;

        if (gm != null && gm.State == GameState.Intro)
        {
            IntroShot(pivot, gm.IntroProgress);
            return;
        }

        if (gm != null && gm.State == GameState.Won)
        {
            yaw += 15f * Time.deltaTime;   // slow victory orbit
        }
        else if (gm == null || gm.IsPlaying)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Vector3 direction = Quaternion.Euler(pitch, yaw, 0f) * Vector3.back;

        // Wall avoidance: if something is between the pivot and the camera, move the camera closer
        float wanted = distance;
        RaycastHit hit;
        if (Physics.SphereCast(pivot, collisionRadius, direction, out hit, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            wanted = Mathf.Max(minDistance, hit.distance);

        currentDistance = wanted < currentDistance ? wanted : Mathf.Lerp(currentDistance, wanted, Time.deltaTime * 4f);
        Vector3 desired = pivot + direction * currentDistance;

        // Ground clamp: never let the camera go under the floor
        if (Physics.Raycast(new Vector3(desired.x, pivot.y, desired.z), Vector3.down, out hit, 40f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            desired.y = Mathf.Max(desired.y, hit.point.y + minHeightAboveGround);

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, positionSmoothTime);
        transform.rotation = Quaternion.LookRotation(pivot - transform.position);
    }

    /// <summary>Cinematic start: the camera spirals down from high above and ends behind the player.</summary>
    private void IntroShot(Vector3 pivot, float progress)
    {
        float t = Mathf.SmoothStep(0f, 1f, progress);
        float introYaw = yaw + Mathf.Lerp(160f, 0f, t);
        float introPitch = Mathf.Lerp(35f, pitch, t);
        float d = Mathf.Lerp(30f, distance, t);
        Vector3 pos = pivot + Quaternion.Euler(introPitch, introYaw, 0f) * Vector3.back * d;
        transform.position = pos;
        transform.rotation = Quaternion.LookRotation(pivot - pos);
        velocity = Vector3.zero;
        currentDistance = distance;
    }
}
