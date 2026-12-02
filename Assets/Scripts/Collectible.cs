using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 85f;
    private void Update() { transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World); }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.Collect();
        Destroy(gameObject);
    }
}
