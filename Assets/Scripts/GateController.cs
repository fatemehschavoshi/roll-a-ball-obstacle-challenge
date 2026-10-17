using UnityEngine;

public class GateController : MonoBehaviour
{
    [Header("Refs")]
    public Transform gateMesh;
    public AudioClip sfxOpen;

    [Header("Motion")]
    public float openOffsetY = 3f;
    public float openSpeed = 4f;

    Vector3 closedPos;
    Vector3 openPos;
    bool isOpen, animating;

    void Reset()
    {
        if (!gateMesh && transform.childCount > 0)
            gateMesh = transform.GetChild(0);
    }

    void Awake()
    {
        if (!gateMesh) gateMesh = transform;
        closedPos = gateMesh.localPosition;
        openPos = closedPos + Vector3.up * openOffsetY;
    }

    void OnEnable()
    {
        if (GameManager.I != null)
            GameManager.I.OnAllMainCollected += Open;
    }

    void OnDisable()
    {
        if (GameManager.I != null)
            GameManager.I.OnAllMainCollected -= Open;
    }

    void Update()
    {
        if (!isOpen && GameManager.I != null &&
            GameManager.I.mainCollected >= GameManager.I.mainRequired)
        {
            Open();
        }

        if (animating)
        {
            gateMesh.localPosition = Vector3.MoveTowards(
                gateMesh.localPosition, openPos, openSpeed * Time.deltaTime);

            if ((gateMesh.localPosition - openPos).sqrMagnitude < 0.0001f)
                animating = false;
        }
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        animating = true;

        if (sfxOpen) AudioManager.I?.PlaySFX(sfxOpen, gateMesh.position, 0.9f);
    }


    [ContextMenu("TEST: Open Now")]
    void TEST_OpenNow() => Open();
}
