using UnityEngine;
using UnityEngine.InputSystem;

// Камера как в Dota: смотрит сверху под углом, герой в центре кадра.
// Колесо — приблизить/отдалить. Стрелки — камера отвязывается и едет сама. Attach() (клик по герою) — снова следит.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    [Range(30f, 80f)] public float pitch = 55f;   // наклон вниз, град
    public float yaw = 45f;                        // поворот вокруг вертикали (45 — изометрия)
    public float distance = 14f;                   // м до точки взгляда
    public float minDistance = 6f, maxDistance = 25f;
    public float fov = 40f;
    public float lookHeight = 1f;                  // куда смотрим на герое (м над землёй)
    public float panSpeed = 10f;                   // м/с при движении стрелками
    public float smooth = 10f;

    Vector3 focus;
    bool attached = true;

    void Start()
    {
        var cam = GetComponent<Camera>();
        if (cam != null) cam.fieldOfView = fov;
        if (target != null) focus = target.position;
        Place(1f);
    }

    public void Attach() => attached = true;

    void LateUpdate()
    {
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        var kb = Keyboard.current;
        if (kb != null)
        {
            Vector3 fwd = rot * Vector3.forward; fwd.y = 0f; fwd.Normalize();
            Vector3 right = rot * Vector3.right; right.y = 0f; right.Normalize();
            Vector3 pan = Vector3.zero;
            if (kb.upArrowKey.isPressed) pan += fwd;
            if (kb.downArrowKey.isPressed) pan -= fwd;
            if (kb.rightArrowKey.isPressed) pan += right;
            if (kb.leftArrowKey.isPressed) pan -= right;
            if (pan != Vector3.zero)
            {
                attached = false;
                focus += pan.normalized * panSpeed * Time.deltaTime;
            }
        }
        var mouse = Mouse.current;
        if (mouse != null)
        {
            float wheel = mouse.scroll.ReadValue().y;
            if (wheel != 0f) distance = Mathf.Clamp(distance - Mathf.Sign(wheel) * 1.5f, minDistance, maxDistance);
        }

        float k = 1f - Mathf.Exp(-smooth * Time.deltaTime);
        if (attached && target != null) focus = Vector3.Lerp(focus, target.position, k);
        Place(k);
    }

    void Place(float k)
    {
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 look = focus + Vector3.up * lookHeight;
        transform.rotation = rot;
        transform.position = look - rot * Vector3.forward * distance;
    }
}
