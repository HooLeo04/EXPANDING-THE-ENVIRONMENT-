using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // The player to follow
    public Vector3 offset = new Vector3(0, 2, -5); // Behind and above

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        transform.LookAt(target);
    }
}