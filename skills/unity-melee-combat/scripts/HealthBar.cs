using UnityEngine;

// Полоска здоровья над головой (временная, без UI): тёмная подложка и цветная полоса, всегда лицом к камере.
// Вешать рядом с Health. Высота берётся по верху модели.
[RequireComponent(typeof(Health))]
public class HealthBar : MonoBehaviour
{
    public float width = 0.8f, height = 0.09f;
    public float extraHeight = 0.25f;               // над макушкой, м
    public Color color = new Color(0.3f, 0.85f, 0.25f);
    public Color back = new Color(0.08f, 0.08f, 0.08f);

    Health health;
    Transform root, fill;
    float top;

    void Start()
    {
        health = GetComponent<Health>();
        top = 0f;
        foreach (var r in GetComponentsInChildren<Renderer>())
            top = Mathf.Max(top, r.bounds.max.y - transform.position.y);

        root = new GameObject("HealthBar").transform;
        Quad(root, "Back", back, 0f);
        fill = Quad(root, "Fill", color, -0.001f);
        health.Died += _ => root.gameObject.SetActive(false);
    }

    Transform Quad(Transform parent, string name, Color c, float z)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(q.GetComponent<Collider>());
        q.name = name;
        q.transform.SetParent(parent, false);
        q.transform.localPosition = new Vector3(0f, 0f, z);
        q.transform.localScale = new Vector3(width, height, 1f);
        var m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        m.SetColor("_BaseColor", c);
        var r = q.GetComponent<Renderer>();
        r.sharedMaterial = m;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return q.transform;
    }

    void OnDestroy() { if (root != null) Destroy(root.gameObject); }

    void LateUpdate()
    {
        if (root == null) return;
        root.position = transform.position + Vector3.up * (top + extraHeight);
        var cam = Camera.main;
        if (cam != null) root.rotation = cam.transform.rotation;
        float k = health.max > 0f ? Mathf.Clamp01(health.current / health.max) : 0f;
        fill.localScale = new Vector3(width * k, height, 1f);
        fill.localPosition = new Vector3(-width * (1f - k) * 0.5f, 0f, -0.001f);
    }
}
