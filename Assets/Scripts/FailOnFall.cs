using UnityEngine;
using UnityEngine.SceneManagement;

public class FailOnFall : MonoBehaviour
{
    [Header("Settings")]
    public float yThreshold = -2f;
    public float reloadDelay = 1f;

    [Header("SFX")]
    public AudioClip sfxLose;

    RespawnManager respawn;
    bool isFalling;

    void Start()
    {
        respawn = GetComponent<RespawnManager>();
    }

    void Update()
    {
        if (!isFalling && transform.position.y < yThreshold)
        {
            isFalling = true;

            if (sfxLose)
                AudioManager.I?.PlaySFX(sfxLose, transform.position, 1f);

            if (respawn != null)
                Invoke(nameof(DoRespawn), reloadDelay);
            else
                Invoke(nameof(ReloadScene), reloadDelay);
        }
    }

    void DoRespawn()
    {
        isFalling = false;
        respawn.Respawn();
    }

    void ReloadScene()
    {
        isFalling = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
