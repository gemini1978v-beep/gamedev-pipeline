using System;
using UnityEngine;

// Здоровье героя, врага или вышки. Смерть — это нокаут: убийств в игре нет.
public class Health : MonoBehaviour
{
    public int team;                 // 0 — герой и друзья, 1 — враги
    public float max = 100f;
    public float current;
    public bool IsDead { get; private set; }
    public event Action<Health> Died;
    public event Action<float> Damaged;

    void Awake() => current = max;

    public void Hit(float amount)
    {
        if (IsDead) return;
        current = Mathf.Max(0f, current - amount);
        Damaged?.Invoke(amount);
        var anim = GetComponentInChildren<Animator>();
        if (current <= 0f)
        {
            IsDead = true;
            if (anim != null) foreach (var pr in anim.parameters) if (pr.name == "Dead") anim.SetBool("Dead", true);
            Died?.Invoke(this);
        }
    }
}
