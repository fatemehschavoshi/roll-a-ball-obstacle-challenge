using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public Transform respawnPoint;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Respawn()
    {
        if (!respawnPoint) return;

        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FallZone"))
        {
            Respawn();
        }
    }
}
