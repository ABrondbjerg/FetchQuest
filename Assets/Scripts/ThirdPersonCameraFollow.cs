using UnityEngine;

public class ThirdPersonCameraRig : MonoBehaviour
{
    [SerializeField] private Transform target; // player
    [SerializeField] private Vector3 offset = new Vector3(0f, 2f, -6f);
    [SerializeField] private float followSmooth = 12f;
    [SerializeField] private float rotateSmooth = 16f;
    [SerializeField] private float lookHeight = 1.4f;

    private void Awake()
    {
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Keep camera behind the player's facing direction
        Vector3 desiredPos = target.position + (target.rotation * offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));

        // Rotate rig to match player's yaw (facing direction)
        Quaternion desiredRot = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-rotateSmooth * Time.deltaTime));

        // Make camera look at player (a bit above)
        Vector3 lookPoint = target.position + Vector3.up * lookHeight;
        transform.GetChild(0).LookAt(lookPoint);
    }
}
