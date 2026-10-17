using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Point")]
    public Transform point;

    [Header("Options")]
    public bool setRotation = true;

    [Header("Feedback")]
    public AudioClip sfx;
    public GameObject vfxOnHit;

    void Reset()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
        gameObject.layer = LayerMask.NameToLayer("Trigger");
    }

    void OnTriggerEnter(Collider other)
    {
        var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
        if (!root.CompareTag("Player")) return;

        Transform p = point ? point : transform;

        Vector3 pos = p.position;

        Quaternion rot = setRotation
            ? p.rotation
            : GameManager.I != null ? GameManager.I.spawnRot : Quaternion.identity;

        if (GameManager.I != null)
            GameManager.I.SetCheckpoint(pos, rot);

        if (sfx) AudioManager.I?.PlaySFX(sfx, transform.position, 0.9f);
        if (vfxOnHit) Instantiate(vfxOnHit, p.position, Quaternion.identity);
    }

}
