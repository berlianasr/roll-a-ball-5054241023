using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ChaserAI : MonoBehaviour
{
    [SerializeField] private Transform target;
    private NavMeshAgent agent;
    public void SetTarget(Transform followTarget) => target = followTarget;
    private void Awake() { agent = GetComponent<NavMeshAgent>(); }
    private void Update()
    {
        if (target != null && agent.isOnNavMesh) agent.SetDestination(target.position);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player")) GameManager.Instance.ShowCaught();
    }
}
