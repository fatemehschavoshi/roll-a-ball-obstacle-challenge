using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FinishZone : MonoBehaviour
{
    public AudioClip sfxWin;
    bool finished;

    void Awake()
    {
        var col = GetComponent<Collider>();
        if (col is MeshCollider mc && !mc.convex && mc.isTrigger)
            mc.isTrigger = false;
    }

    void OnTriggerEnter(Collider other)
        => TryFinish(other.attachedRigidbody, other.GetComponent<PlayerController>());

    void OnCollisionEnter(Collision c)
        => TryFinish(c.rigidbody, c.collider.GetComponent<PlayerController>());

    void TryFinish(Rigidbody rb, PlayerController player)
    {
        if (finished || !rb || !player) return;
        finished = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        player.enabled = false;

        if (sfxWin)
        {
            if (AudioManager.I != null) AudioManager.I.PlaySFX(sfxWin, 1f);
            else SFXHub.I?.Play(sfxWin, 0.8f);
        }

        if (GameManager.I != null)
        {
            GameManager.I.Win();
            UIHud.I?.ShowToast("Level Cleared! You did it!");
        }
        else
        {
            Debug.LogWarning("GameManager not found! (fallback win)");
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
