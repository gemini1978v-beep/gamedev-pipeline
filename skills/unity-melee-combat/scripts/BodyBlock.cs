using System.Collections.Generic;
using UnityEngine;

// Тела не проходят друг сквозь друга: после движения расталкивает пересекающиеся круги на земле.
// Вешать на корень героя, врага и т.п. Нокаутированные не мешают проходу.
[DefaultExecutionOrder(-100)]
public class BodyBlock : MonoBehaviour
{
    public float radius = 0.45f;          // м, в мировых единицах
    [Tooltip("Насколько тело неподвижно: 0 — двигается при толчке, 1 — стоит как стена (вышка)")]
    [Range(0f, 1f)] public float heavy = 0f;

    static readonly List<BodyBlock> all = new List<BodyBlock>();
    Health health;

    void OnEnable() { all.Add(this); health = GetComponent<Health>(); }
    void OnDisable() => all.Remove(this);

    bool Active => health == null || !health.IsDead;

    void LateUpdate()
    {
        if (!Active || heavy >= 1f) return;
        foreach (var o in all)
        {
            if (o == this || !o.Active) continue;
            Vector3 d = transform.position - o.transform.position; d.y = 0f;
            float min = radius + o.radius, dist = d.magnitude;
            if (dist >= min) continue;
            Vector3 dir = dist > 1e-4f ? d / dist : transform.right;
            // делим расталкивание пополам с другим телом (если оно не стена)
            float share = o.heavy >= 1f ? 1f : 0.5f;
            transform.position += dir * (min - dist) * share;
        }
    }
}
