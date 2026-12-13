using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Final_SceneWalker))]
public class Final_WalkTour : MonoBehaviour
{
    public float speed = 2.2f;
    public float pauseSeconds = 3f;
    public int pauseIndex = 4;

    public Vector3[] points =
    {
        new Vector3(-0.6f, 0, -17f), new Vector3(-1.2f, 0, -8f),  new Vector3(-0.6f, 0, -3.5f),
        new Vector3(-0.6f, 0, -1.5f), new Vector3(-1.2f, 0, 1.3f), new Vector3(-0.6f, 0, -1.5f),
        new Vector3(-0.6f, 0, -3.5f), new Vector3(-1.2f, 0, -8f),  new Vector3(-6f, 0, -6f),
    };

    CharacterController controller;
    Final_SceneWalker walker;
    float u, wait, stuck;
    bool paused;

    public bool Touring { get; private set; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        walker = GetComponent<Final_SceneWalker>();
    }

    public void Begin()
    {
        controller.enabled = false;
        transform.position = new Vector3(points[0].x, 0.05f, points[0].z);
        transform.rotation = Quaternion.identity;
        controller.enabled = true;
        if (Camera.main != null) Camera.main.transform.localRotation = Quaternion.identity;

        walker.enabled = false;
        u = 0f; wait = 0f; stuck = 0f; paused = false;
        Touring = true;
    }

    public void End()
    {
        walker.enabled = true;
        Touring = false;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.tKey.wasPressedThisFrame) { if (Touring) End(); else Begin(); }
            else if (Touring && (kb.wKey.isPressed || kb.aKey.isPressed || kb.sKey.isPressed || kb.dKey.isPressed)) End();
        }
        if (!Touring) return;

        if (wait > 0f) { wait -= Time.deltaTime; return; }

        Vector3 target = Final_Spline.Evaluate(points, u, false);
        Vector3 to = target - transform.position; to.y = 0f;
        while (to.magnitude < 0.35f && u < 1f)
        {
            u = Mathf.Min(1f, u + 0.002f);
            target = Final_Spline.Evaluate(points, u, false);
            to = target - transform.position; to.y = 0f;
        }

        if (!paused && u * (points.Length - 1) >= pauseIndex) { paused = true; wait = pauseSeconds; return; }
        if (u >= 1f && to.magnitude < 0.4f) { End(); return; }

        Vector3 before = transform.position;
        Vector3 step = to.normalized * speed * Time.deltaTime;
        step.y = -4f * Time.deltaTime;
        controller.Move(step);

        if (to.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to.normalized), 3f * Time.deltaTime);

        stuck = (transform.position - before).magnitude < speed * Time.deltaTime * 0.1f ? stuck + Time.deltaTime : 0f;
        if (stuck > 3f) End();
    }
}
