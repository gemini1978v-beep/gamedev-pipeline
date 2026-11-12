using System.Collections.Generic;
using UnityEngine;

// Сжимает пальцы правой руки в кулак поверх анимации (Humanoid).
[DefaultExecutionOrder(-50)]
public class HandGrip : MonoBehaviour
{
    [Range(-1f, 1f)] public float fingerCurl = -0.9f;  // -1 — согнуты, 1 — выпрямлены
    [Range(-1f, 1f)] public float thumbCurl = -0.4f;
    [Range(-1f, 1f)] public float spread = 0f;

    HumanPoseHandler handler;
    HumanPose pose;
    readonly List<int> fingers = new List<int>(), thumbs = new List<int>(), spreads = new List<int>();

    void Start()
    {
        var an = GetComponent<Animator>();
        handler = new HumanPoseHandler(an.avatar, transform);
        var names = HumanTrait.MuscleName;
        for (int i = 0; i < names.Length; i++)
        {
            string n = names[i];
            if (!n.StartsWith("Right ")) continue;
            if (n.Contains("Thumb") && n.Contains("Stretched")) thumbs.Add(i);
            else if ((n.Contains("Index") || n.Contains("Middle") || n.Contains("Ring") || n.Contains("Little")) && n.Contains("Stretched")) fingers.Add(i);
            else if ((n.Contains("Index") || n.Contains("Middle") || n.Contains("Ring") || n.Contains("Little")) && n.Contains("Spread")) spreads.Add(i);
        }
    }

    void LateUpdate()
    {
        handler.GetHumanPose(ref pose);
        foreach (int i in fingers) pose.muscles[i] = fingerCurl;
        foreach (int i in thumbs) pose.muscles[i] = thumbCurl;
        foreach (int i in spreads) pose.muscles[i] = spread;
        handler.SetHumanPose(ref pose);
    }
}
