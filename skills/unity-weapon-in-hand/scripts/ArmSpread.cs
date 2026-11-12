using UnityEngine;

// Отводит руки от тела поверх анимации, чтобы не проходили сквозь живот и оружие не резало бока.
// На состояниях с тегом Attack плавно выключается — удар идёт как в исходном клипе.
// Висит рядом с Animator (Humanoid). Порядок: после HandGrip, до WeaponGrip.
[DefaultExecutionOrder(50)]
public class ArmSpread : MonoBehaviour
{
    public float rightSpread = 15f;   // град наружу
    public float leftSpread = 12f;
    public float rightForward = 0f;   // град вперёд (плюс — рука выходит вперёд)
    public float rightWristTwist = 0f; // поворот кисти вокруг предплечья — куда смотрит оружие в кулаке
    [Range(0f, 1f)] public float attackAim = 0f;   // в ударе доворачивать кисть, чтобы оружие смотрело вперёд
    public float attackAimDown = 0.1f;              // наклон оружия вниз при ударе

    Animator animator;
    Transform rUpper, rLower, rHand, lUpper, lHand, rIndex, rLittle;

    void Start()
    {
        animator = GetComponent<Animator>();
        rUpper = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        rLower = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
        rHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        rIndex = animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
        rLittle = animator.GetBoneTransform(HumanBodyBones.RightLittleProximal);
        lUpper = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        lHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
    }

    void LateUpdate()
    {
        float w = Weight();
        if (attackAim > 0f && w < 1f && rHand != null && rIndex != null && rLittle != null)
        {
            Vector3 weaponDir = rIndex.position - rLittle.position;   // как в WeaponGrip
            Vector3 target = (transform.forward - Vector3.up * attackAimDown).normalized;
            Quaternion aim = Quaternion.FromToRotation(weaponDir, target);
            rHand.rotation = Quaternion.Slerp(Quaternion.identity, aim, attackAim * (1f - w)) * rHand.rotation;
        }
        if (w <= 0f) return;
        Spread(rUpper, rHand, rightSpread * w);
        Spread(lUpper, lHand, leftSpread * w);
        if (rightForward != 0f && rUpper != null)
            rUpper.rotation = Quaternion.AngleAxis(-rightForward * w, transform.right) * rUpper.rotation;
        if (rightWristTwist != 0f && rLower != null && rHand != null)
            rHand.rotation = Quaternion.AngleAxis(rightWristTwist * w, (rHand.position - rLower.position).normalized) * rHand.rotation;
    }

    void Spread(Transform upper, Transform hand, float angle)
    {
        if (upper == null || hand == null || angle == 0f) return;
        Vector3 armDir = hand.position - upper.position;
        Vector3 side = Vector3.ProjectOnPlane(upper.position - transform.position, Vector3.up).normalized;
        Vector3 axis = Vector3.Cross(armDir, side);
        if (axis.sqrMagnitude < 1e-6f) return;
        upper.rotation = Quaternion.AngleAxis(angle, axis.normalized) * upper.rotation;
    }

    float Weight()
    {
        float cur = animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack") ? 0f : 1f;
        if (!animator.IsInTransition(0)) return cur;
        float next = animator.GetNextAnimatorStateInfo(0).IsTag("Attack") ? 0f : 1f;
        return Mathf.Lerp(cur, next, animator.GetAnimatorTransitionInfo(0).normalizedTime);
    }
}
