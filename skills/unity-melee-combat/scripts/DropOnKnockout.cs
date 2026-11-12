using System.Collections.Generic;
using UnityEngine;

// В нокауте оружие выпадает из рук и падает на землю по физике, а не проваливается в пол вместе с рукой.
// Берёт оружие из WeaponGrip сам; щиты и прочее — в списке extra. Висит рядом с Health.
[RequireComponent(typeof(Health))]
public class DropOnKnockout : MonoBehaviour
{
    public List<Transform> extra = new List<Transform>();
    public float mass = 2f;
    public float pushUp = 1f, pushOut = 0.8f;   // лёгкий толчок, чтобы выпало от тела
    public float removeAfter = 0f;              // через сколько секунд убрать выпавшее (0 — не убирать, герою нужно)

    void Start() => GetComponent<Health>().Died += _ => Drop();

    void Drop()
    {
        // своё тело больше не мешает (и клики проходят сквозь лежащего)
        foreach (var c in GetComponents<Collider>()) c.enabled = false;

        var items = new List<Transform>(extra);
        foreach (var g in GetComponentsInChildren<WeaponGrip>())
        {
            if (g.weapon != null) items.Add(g.weapon);
            g.enabled = false;
        }
        foreach (var t in items)
        {
            if (t == null) continue;
            t.SetParent(null, true);
            foreach (var mf in t.GetComponentsInChildren<MeshFilter>())
                if (mf.GetComponent<Collider>() == null) mf.gameObject.AddComponent<BoxCollider>();
            if (!t.TryGetComponent(out Rigidbody rb)) rb = t.gameObject.AddComponent<Rigidbody>();
            rb.mass = mass;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            Vector3 outDir = Vector3.ProjectOnPlane(t.position - transform.position, Vector3.up).normalized;
            rb.linearVelocity = Vector3.up * pushUp + outDir * pushOut;
            if (removeAfter > 0f) Destroy(t.gameObject, removeAfter);
        }
    }
}
