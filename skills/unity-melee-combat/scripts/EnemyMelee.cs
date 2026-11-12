using UnityEngine;

// Враг-ходок: идёт к ближайшей цели из другой команды и бьёт вблизи.
// Аниматор (у себя или у ребёнка): float WalkSpeed, trigger Attack, bool Dead.
[RequireComponent(typeof(Health))]
public class EnemyMelee : MonoBehaviour
{
    public float speed = 1.4f;
    public float turnSpeed = 540f;
    public float attackRange = 1.1f;
    public float attackDelay = 1.6f;    // между ударами
    public float hitMoment = 0.45f;     // через сколько после начала замаха приходит урон
    public float damage = 8f;
    public float sightRange = 40f;
    public float corpseTime = 3f;       // сколько лежит после нокаута

    Health health, target;
    Animator animator;
    float nextAttack, hitAt = -1f;

    void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();
        health.Died += _ => Destroy(gameObject, corpseTime);
    }

    void Update()
    {
        if (health.IsDead) return;
        if (target == null || target.IsDead) target = FindTarget();

        float walk = 0f;
        if (target != null)
        {
            Vector3 to = target.transform.position - transform.position; to.y = 0f;
            if (to.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), turnSpeed * Time.deltaTime);
            bool busy = hitAt >= 0f;
            if (to.magnitude > attackRange && !busy)
            {
                transform.position += to.normalized * speed * Time.deltaTime;
                walk = 1f;
            }
            else if (!busy && Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackDelay;
                hitAt = Time.time + hitMoment;
                if (animator != null) animator.SetTrigger("Attack");
            }
        }
        if (hitAt >= 0f && Time.time >= hitAt)
        {
            hitAt = -1f;
            if (target != null && !target.IsDead &&
                Vector3.Distance(target.transform.position, transform.position) <= attackRange + 0.4f)
                target.Hit(damage);
        }
        if (animator != null) animator.SetFloat("WalkSpeed", walk);
    }

    Health FindTarget()
    {
        Health best = null; float bestD = sightRange;
        foreach (var h in FindObjectsByType<Health>(FindObjectsSortMode.None))
        {
            if (h.team == health.team || h.IsDead) continue;
            float d = Vector3.Distance(h.transform.position, transform.position);
            if (d < bestD) { bestD = d; best = h; }
        }
        return best;
    }
}
