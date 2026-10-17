using UnityEngine;

public class SpinY : MonoBehaviour
{
    public float speed = 60f;

    void Update()
    {
        transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }
}
