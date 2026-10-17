
using UnityEngine;
public class PlayerBumpSFX : MonoBehaviour
{
    public AudioClip bumpClip; [Range(0f, 1f)] public float minImpact = 0.2f; float cd;
    void OnCollisionEnter(Collision c)
    {
        if (bumpClip == null || cd > 0) return;
        if (c.collider.gameObject.layer != LayerMask.NameToLayer("Obstacle")) return;
        if (c.relativeVelocity.magnitude < minImpact) return;
        AudioManager.I?.PlaySFX(bumpClip, c.GetContact(0).point, 0.9f);
        cd = .05f;
    }
    void Update() { if (cd > 0) cd -= Time.deltaTime; }
}
