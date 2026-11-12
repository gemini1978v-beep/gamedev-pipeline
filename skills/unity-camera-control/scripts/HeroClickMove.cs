using UnityEngine;
using UnityEngine.InputSystem;

// Ходьба как в Dota: ЛКМ по земле — герой идёт в точку. ЛКМ по герою — камера снова следит за ним.
// Висит на корне героя (на нём же коллайдер для клика), аниматор — у ребёнка.
public class HeroClickMove : MonoBehaviour
{
    public float speed = 1.6f;          // м/с, подогнать под шаг анимации
    public float turnSpeed = 720f;      // град/с
    public float stopDistance = 0.05f;
    public CameraFollow cameraFollow;

    Animator animator;
    Health health;
    SwordAttack attack;
    Vector3 target;
    bool moving;
    Health enemy;                       // кликнули по врагу — идём к нему и бьём, пока не упадёт

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        attack = GetComponentInChildren<SwordAttack>();
        health = GetComponent<Health>();
        target = transform.position;
    }

    void Update()
    {
        if (health != null && health.IsDead) return;   // нокаут
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, 500f))
            {
                var h = hit.collider.GetComponentInParent<Health>();
                if (hit.collider.transform.IsChildOf(transform))
                {
                    if (cameraFollow != null) cameraFollow.Attach();
                }
                else if (h != null && !h.IsDead && (health == null || h.team != health.team))
                {
                    enemy = h;
                }
                else
                {
                    enemy = null;
                    target = new Vector3(hit.point.x, transform.position.y, hit.point.z);
                    moving = true;
                }
            }
        }

        bool attacking = attack != null && attack.IsAttacking;
        if (enemy != null && enemy.IsDead) { enemy = null; moving = false; }
        if (enemy != null)
        {
            Vector3 e = enemy.transform.position - transform.position; e.y = 0f;
            float reach = attack != null ? attack.reach * 0.8f : 1.2f;
            if (e.magnitude > reach) { target = enemy.transform.position; target.y = transform.position.y; moving = true; }
            else
            {
                moving = false;
                if (!attacking && e.sqrMagnitude > 1e-4f)
                {
                    Quaternion face = Quaternion.LookRotation(e);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, face, turnSpeed * Time.deltaTime);
                    if (Quaternion.Angle(transform.rotation, face) < 15f && attack != null) attack.TryAttack();
                }
            }
        }
        Vector3 to = target - transform.position; to.y = 0f;
        if (moving && to.magnitude <= stopDistance) moving = false;

        if (moving && !attacking)
        {
            Quaternion look = Quaternion.LookRotation(to);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
            transform.position += Vector3.ClampMagnitude(to.normalized * speed * Time.deltaTime, to.magnitude);
        }

        // пока нет клипа стойки — стоя ноги замирают в позе шага
        if (animator != null && !attacking) animator.SetFloat("WalkSpeed", moving ? 1f : 0f);
    }
}
