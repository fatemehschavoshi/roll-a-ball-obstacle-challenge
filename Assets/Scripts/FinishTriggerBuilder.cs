using UnityEngine;

#if UNITY_EDITOR
[ExecuteAlways]
#endif
[DisallowMultipleComponent]
public class FinishTriggerBuilder : MonoBehaviour
{
    [Header("Auto child trigger")]
    public string childName = "FinishTrigger";
    public Vector3 padding = new Vector3(0.05f, 0.05f, 0.05f);

    [Header("Optional")]
    public AudioClip sfxWin;
    public bool addFinishZone = true;

    void OnEnable() { EnsureSetup(); }
#if UNITY_EDITOR
    void OnValidate() { EnsureSetup(); }
#endif

    void EnsureSetup()
    {
        var mc = GetComponent<MeshCollider>();
        if (mc && !mc.convex && mc.isTrigger) mc.isTrigger = false;

        Transform childT = transform.Find(childName);
        if (!childT)
        {
            var go = new GameObject(childName);
            childT = go.transform;
            childT.SetParent(transform, false);
        }
        var child = childT.gameObject;

        var box = child.GetComponent<BoxCollider>();
        if (!box) box = child.AddComponent<BoxCollider>();
        box.isTrigger = true;

        Bounds b = default;
        var rend = GetComponent<Renderer>();
        if (rend) b = rend.bounds;
        else if (mc) b = mc.bounds;
        else
        {
            var anyCol = GetComponent<Collider>();
            b = anyCol ? anyCol.bounds : new Bounds(transform.position, Vector3.one);
        }

        childT.position = b.center;
        childT.rotation = transform.rotation;
        childT.localScale = Vector3.one;

        box.center = Vector3.zero;
        box.size = b.size + padding * 2f;

        if (addFinishZone)
        {
            var fz = child.GetComponent<FinishZone>();
            if (!fz) fz = child.AddComponent<FinishZone>();
            if (sfxWin) fz.sfxWin = sfxWin;
        }
    }
}
