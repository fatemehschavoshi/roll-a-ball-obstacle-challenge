using UnityEngine;
using TMPro;

public class BTimer : MonoBehaviour
{
    public TextMeshProUGUI timerLabel;
    public float timeLimit = 90f;
    public Transform bStart;

    float timeLeft;
    bool running;
    RespawnManager respawn;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) respawn = p.GetComponent<RespawnManager>();
        if (timerLabel) timerLabel.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
        if (!root.CompareTag("Player")) return;

        StartB();
        if (bStart) { GameManager.I.SetCheckpoint(bStart.position, bStart.rotation); }
    }

    void StartB()
    {
        timeLeft = timeLimit; running = true;
        if (timerLabel) { timerLabel.gameObject.SetActive(true); UpdateLabel(); }
    }

    void Update()
    {
        if (!running) return;
        timeLeft -= Time.deltaTime;
        if (timerLabel) UpdateLabel();

        if (timeLeft <= 0f) TimeUp();
    }

    void TimeUp()
    {
        running = false;
        if (timerLabel) timerLabel.gameObject.SetActive(false);

        if (respawn != null && bStart)
        {
            respawn.transform.SetPositionAndRotation(bStart.position, bStart.rotation);
            respawn.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        }
    }

    void UpdateLabel()
    {
        int t = Mathf.CeilToInt(timeLeft);
        timerLabel.text = $"{t}s";
    }
}
