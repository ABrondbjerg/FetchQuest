using UnityEngine;

public class CoinFloatSpin : MonoBehaviour
{
    [Header("Float")]
    [SerializeField] private float floatHeight = 0.25f;
    [SerializeField] private float floatSpeed = 2f;

    [Header("Spin")]
    [SerializeField] private float spinSpeed = 120f; // degrees/sec

    private Vector3 startLocalPos;

    private void Awake()
    {
        startLocalPos = transform.localPosition;
    }

    private void Update()
    {
        // Spin around Y
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);

        // Float up/down
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.localPosition = startLocalPos + new Vector3(0f, yOffset, 0f);
    }
}
