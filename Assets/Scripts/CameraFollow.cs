using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 11f, -8f);
    [SerializeField] private float smoothSpeed = 7f;

    public void SetTarget(Transform followTarget)
    {
        target = followTarget;
    }

    public void SetOffset(Vector3 followOffset)
    {
        offset = followOffset;
    }

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 0.35f);
    }
}
