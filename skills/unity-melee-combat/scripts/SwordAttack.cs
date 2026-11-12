using UnityEngine;
using UnityEngine.InputSystem;

// Удар мечом: ЛКМ (витрина) или ПКМ (когда ЛКМ занята ходьбой), плюс пробел.
// На время удара ходьба на паузе (ноги замирают как были), параметр Attacking в аниматоре.
[RequireComponent(typeof(Animator))]
public class SwordAttack : MonoBehaviour
{
    public float attackTime = 1.2f;   // удар + возврат в стойку
    [Tooltip("Удар по ЛКМ. Выключить, если ЛКМ занята ходьбой — тогда удар по ПКМ")]
    public bool leftClick = true;
    [Tooltip("Сам управляет WalkSpeed. Выключить, если ходьбой управляет HeroClickMove")]
    public bool controlWalk = true;
    public bool IsAttacking => Time.time < until;
    [Header("Урон")]
    public float damage = 25f;
    public float reach = 1.6f;          // дальность удара, м
    public float hitMoment = 0.4f;      // доля удара, на которой приходит урон
    float hitAt = -1f;

    Animator animator;
    float until;

    void Awake() => animator = GetComponent<Animator>();

    void Update()
    {
        var hp = GetComponentInParent<Health>();
        if (hp != null && hp.IsDead) { animator.SetBool("Attacking", false); return; }   // нокаут
        var m = Mouse.current;
        bool mouse = m != null && (leftClick ? m.leftButton : m.rightButton).wasPressedThisFrame;
        bool key = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        if (mouse || key) TryAttack();
        if (hitAt >= 0f && Time.time >= hitAt) { hitAt = -1f; DealDamage(); }
        bool attacking = IsAttacking;
        animator.SetBool("Attacking", attacking);
        if (attacking) animator.SetFloat("WalkSpeed", 0f);           // ноги замирают в позе шага
        else if (controlWalk) animator.SetFloat("WalkSpeed", 1f);
    }

    // Начать удар, если прошлый закончился. Возвращает true, если удар начат.
    public bool TryAttack()
    {
        if (Time.time < until) return false;
        until = Time.time + attackTime;
        hitAt = Time.time + attackTime * hitMoment;
        return true;
    }

    void DealDamage()
    {
        var me = GetComponentInParent<Health>();
        Transform root = me != null ? me.transform : transform;
        foreach (var h in FindObjectsByType<Health>(FindObjectsSortMode.None))
        {
            if (h == me || h.IsDead || (me != null && h.team == me.team)) continue;
            Vector3 d = h.transform.position - root.position; d.y = 0f;
            if (d.magnitude <= reach && Vector3.Dot(root.forward, d.normalized) > 0.3f) h.Hit(damage);
        }
    }
}
