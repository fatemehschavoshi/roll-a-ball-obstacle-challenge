using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Collectible : MonoBehaviour
{
    public bool isMain = false;
    public int points = 10;
    public bool autoRotate = true;
    public Vector3 rotateSpeed = new Vector3(0, 90, 0);
    public AudioClip sfxPickup;
    public GameObject vfxOnPickup;

    void Reset()
    {
        var c = GetComponent<Collider>();
        c.isTrigger = true;
        gameObject.layer = LayerMask.NameToLayer("Collectible");
    }

    void Update()
    {
        if (autoRotate) transform.Rotate(rotateSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
        if (!root.CompareTag("Player")) return;

        if (isMain) GameManager.I.AddMain(points);
        else GameManager.I.AddBonus(points);

        if (sfxPickup) AudioManager.I?.PlaySFX(sfxPickup, transform.position, 0.9f);
        if (vfxOnPickup) Instantiate(vfxOnPickup, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
