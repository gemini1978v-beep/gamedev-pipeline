using UnityEngine;

// Держит оружие в кулаке: рукоять по линии костяшек, клинок со стороны большого пальца.
// Работает после HandGrip и CoatSpring, чтобы учесть сжатые пальцы и отведённую руку.
[DefaultExecutionOrder(100)]
public class WeaponGrip : MonoBehaviour
{
    public Transform weapon;
    [Tooltip("Сдвиг рукояти вдоль кулака, доля от ширины ладони")]
    public float slide = 0f;
    [Tooltip("Поворот клинка вокруг рукояти, градусов")]
    public float twist = 0f;

    Transform hand, index1, little1, index2, little2;

    void Start()
    {
        var an = GetComponent<Animator>();
        hand = an.GetBoneTransform(HumanBodyBones.RightHand);
        index1 = an.GetBoneTransform(HumanBodyBones.RightIndexProximal);
        little1 = an.GetBoneTransform(HumanBodyBones.RightLittleProximal);
        index2 = an.GetBoneTransform(HumanBodyBones.RightIndexIntermediate);
        little2 = an.GetBoneTransform(HumanBodyBones.RightLittleIntermediate);
    }

    void LateUpdate()
    {
        if (weapon == null || hand == null) return;
        Vector3 axis = (index1.position - little1.position).normalized;   // вдоль рукояти, к клинку
        Vector3 knuckles = (index1.position + little1.position) * 0.5f;
        Vector3 middle = (index2.position + little2.position) * 0.5f;
        Vector3 center = Vector3.Lerp(knuckles, middle, 0.5f);           // внутри кулака
        Vector3 fingersDir = Vector3.ProjectOnPlane(knuckles - hand.position, axis).normalized;
        Quaternion rot = Quaternion.LookRotation(Vector3.Cross(fingersDir, axis), axis);
        rot = Quaternion.AngleAxis(twist, axis) * rot;
        weapon.SetPositionAndRotation(center + axis * slide * Vector3.Distance(index1.position, little1.position), rot);
    }
}
