using UnityEngine;

/// <summary>
/// EDUCATIONAL SCRIPT - shows the graphics pipeline maths for the project report and the presentation.
///
///   clip = Projection * View * Model * vertex
///
/// 1. MODEL matrix      (Transform.localToWorldMatrix)  : object space -> world space (Translate * Rotate * Scale)
/// 2. VIEW matrix       (Camera.worldToCameraMatrix)    : world space  -> camera space (our third-person camera)
/// 3. PROJECTION matrix (Camera.projectionMatrix)       : camera space -> clip space (perspective, 60 degree FOV)
/// 4. Divide by w       -> normalised device coordinates (-1..1) -> viewport transform -> pixels.
///
/// ATTACH TO: the "Graphics Demo Cube" (a cube near the start). Press F1 in the game to show/hide the overlay.
/// The cube continuously translates, rotates and scales (all three model transformations).
/// </summary>
public class GraphicsTechniqueDemo : MonoBehaviour
{
    public Camera viewCamera;
    public Vector3 centerPosition;
    public float moveAmplitude = 0.5f;
    public float rotationSpeed = 45f;
    public float scaleAmplitude = 0.3f;

    private bool showOverlay;
    private Matrix4x4 translationMatrix, rotationMatrix, scaleMatrix, manualModelMatrix;
    private GUIStyle boxStyle;
    private GUIStyle textStyle;

    void Start()
    {
        if (viewCamera == null) viewCamera = Camera.main;
        centerPosition = transform.position;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) showOverlay = !showOverlay;

        // Build the three model transformations by hand
        float t = Time.time;
        Vector3 position = centerPosition + new Vector3(0f, Mathf.Sin(t * 2f) * moveAmplitude, 0f);
        Quaternion rotation = Quaternion.Euler(0f, t * rotationSpeed, 0f);
        float s = 1f + Mathf.Sin(t * 1.5f) * scaleAmplitude;
        Vector3 scale = new Vector3(s, s, s) * 0.8f;

        translationMatrix = Matrix4x4.Translate(position);
        rotationMatrix = Matrix4x4.Rotate(rotation);
        scaleMatrix = Matrix4x4.Scale(scale);

        // Model matrix M = T * R * S  (scale first, then rotate, then translate)
        manualModelMatrix = translationMatrix * rotationMatrix * scaleMatrix;

        // Apply the same values through Unity's Transform. Unity builds the same matrix internally,
        // which is why manualModelMatrix equals transform.localToWorldMatrix (no parent).
        transform.position = position;
        transform.rotation = rotation;
        transform.localScale = scale;
    }

    void OnGUI()
    {
        if (!showOverlay)
        {
            GUI.Label(new Rect(10, Screen.height - 28, 420, 24), "F1 - Graphics pipeline matrices");
            return;
        }
        if (viewCamera == null) return;

        if (boxStyle == null)
        {
            boxStyle = new GUIStyle(GUI.skin.box);
            textStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, richText = true };
            textStyle.normal.textColor = Color.white;
        }

        Matrix4x4 model = transform.localToWorldMatrix;
        Matrix4x4 view = viewCamera.worldToCameraMatrix;
        Matrix4x4 projection = viewCamera.projectionMatrix;

        // Take the first vertex of the cube mesh and push it through the whole pipeline by hand
        MeshFilter mf = GetComponent<MeshFilter>();
        Vector3 local = mf != null ? mf.sharedMesh.vertices[0] : Vector3.zero;
        Vector4 world = model * new Vector4(local.x, local.y, local.z, 1f);
        Vector4 cameraSpace = view * world;
        Vector4 clip = projection * cameraSpace;
        Vector3 ndc = new Vector3(clip.x / clip.w, clip.y / clip.w, clip.z / clip.w);
        Vector2 pixel = new Vector2((ndc.x * 0.5f + 0.5f) * viewCamera.pixelWidth, (ndc.y * 0.5f + 0.5f) * viewCamera.pixelHeight);
        Vector3 unityPixel = viewCamera.WorldToScreenPoint(new Vector3(world.x, world.y, world.z));

        string text =
            "<b>GRAPHICS PIPELINE  (clip = P * V * M * v)</b>\n\n" +
            "<b>Model matrix</b> (localToWorldMatrix) = T * R * S\n" + Format(model) + "\n" +
            "Equals hand-built T*R*S ?  " + Approximately(model, manualModelMatrix) + "\n\n" +
            "<b>View matrix</b> (worldToCameraMatrix)\n" + Format(view) + "\n" +
            "<b>Projection matrix</b> (perspective, FOV " + viewCamera.fieldOfView.ToString("0") + ")\n" + Format(projection) + "\n" +
            "Vertex 0 (local)      : " + local.ToString("F2") + "\n" +
            "-> world (M*v)        : " + ((Vector3)world).ToString("F2") + "\n" +
            "-> camera (V*..)      : " + ((Vector3)cameraSpace).ToString("F2") + "\n" +
            "-> clip (P*..)        : " + clip.ToString("F2") + "\n" +
            "-> NDC (clip / w)     : " + ndc.ToString("F2") + "\n" +
            "-> pixel (viewport)   : " + pixel.ToString("F0") + "   WorldToScreenPoint: " + ((Vector2)unityPixel).ToString("F0");

        GUI.Box(new Rect(10, 10, 560, 560), "", boxStyle);
        GUI.Label(new Rect(20, 15, 540, 550), text, textStyle);
    }

    private static string Format(Matrix4x4 m)
    {
        string s = "";
        for (int r = 0; r < 4; r++)
            s += m[r, 0].ToString("0.00").PadLeft(7) + m[r, 1].ToString("0.00").PadLeft(7) +
                 m[r, 2].ToString("0.00").PadLeft(7) + m[r, 3].ToString("0.00").PadLeft(7) + "\n";
        return s;
    }

    private static bool Approximately(Matrix4x4 a, Matrix4x4 b)
    {
        for (int i = 0; i < 16; i++)
            if (Mathf.Abs(a[i] - b[i]) > 0.001f) return false;
        return true;
    }
}
