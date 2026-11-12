using UnityEngine;

// В нокауте не даёт телу уйти под пол: каждый кадр находит самую низкую точку сетки
// и приподнимает модель так, чтобы ничего (рука, голова, плащ) не было ниже земли.
// Земля — высота корня персонажа. Работает, пока идёт клип падения, потом замирает.
[RequireComponent(typeof(Health))]
[DefaultExecutionOrder(300)]   // после всех поправок позы
public class KnockoutGround : MonoBehaviour
{
    public float margin = 0.01f;       // зазор над полом, м
    public float settleTime = 4f;      // сколько секунд следить после нокаута

    Transform model;
    SkinnedMeshRenderer[] skins;
    Mesh baked;
    float lift, until;
    bool active;

    void Start()
    {
        var anim = GetComponentInChildren<Animator>();
        model = anim != null ? anim.transform : transform;
        skins = model.GetComponentsInChildren<SkinnedMeshRenderer>();
        baked = new Mesh();
        GetComponent<Health>().Died += _ => { active = true; until = Time.time + settleTime; };
    }

    void LateUpdate()
    {
        if (!active || Time.time > until) return;
        float ground = transform.position.y + margin;
        float minY = float.MaxValue;
        foreach (var s in skins)
        {
            if (s == null || !s.gameObject.activeInHierarchy) continue;
            s.BakeMesh(baked, true);
            // BakeMesh(useScale) уже учёл масштаб — дальше только положение и поворот
            var m = Matrix4x4.TRS(s.transform.position, s.transform.rotation, Vector3.one);
            foreach (var v in baked.vertices) minY = Mathf.Min(minY, m.MultiplyPoint3x4(v).y);
        }
        if (minY == float.MaxValue) return;
        // подъём только растёт и плавно — иначе плащ и мелкие колебания позы заставляют тело дрожать
        float raw = minY - lift;
        float want = Mathf.Max(lift, ground - raw);
        float newLift = Mathf.MoveTowards(lift, want, 1.5f * Time.deltaTime);
        model.position += Vector3.up * (newLift - lift);
        lift = newLift;
    }
}
