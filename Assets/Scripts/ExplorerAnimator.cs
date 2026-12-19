using UnityEngine;

/// <summary>
/// Simple procedural animation for the low-poly explorer: swinging arms and legs while walking,
/// raised arms in the air, gentle breathing when idle.
/// ATTACH TO: Player. References: the pivot transforms created by the builder.
/// </summary>
public class ExplorerAnimator : MonoBehaviour
{
    public PlayerMovement movement;
    public Transform legLeft, legRight, armLeft, armRight, body;
    public float swingAngle = 40f;
    public float swingSpeed = 9f;

    private float walkBlend;

    void Update()
    {
        if (movement == null) return;
        bool grounded = movement.IsGrounded;
        bool walking = movement.IsMoving && grounded;
        walkBlend = Mathf.MoveTowards(walkBlend, walking ? 1f : 0f, Time.deltaTime * 6f);

        float swing = Mathf.Sin(Time.time * swingSpeed) * swingAngle * walkBlend;
        SetPitch(legLeft, swing);
        SetPitch(legRight, -swing);

        if (grounded)
        {
            SetPitch(armLeft, -swing * 0.8f);
            SetPitch(armRight, swing * 0.8f);
        }
        else
        {
            SetPitch(armLeft, -150f);   // arms up while jumping
            SetPitch(armRight, -150f);
        }

        if (body != null)
        {
            float bob = Mathf.Abs(Mathf.Sin(Time.time * swingSpeed)) * 0.05f * walkBlend;
            float breath = Mathf.Sin(Time.time * 2f) * 0.01f * (1f - walkBlend);
            body.localPosition = new Vector3(0f, bob + breath, 0f);
        }
    }

    private static void SetPitch(Transform t, float degrees)
    {
        if (t != null) t.localRotation = Quaternion.Euler(degrees, 0f, 0f);
    }
}
