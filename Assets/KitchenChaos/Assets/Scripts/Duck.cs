using UnityEngine;
using UnityEngine.AI;

public class Duck : MonoBehaviour
{
    [SerializeField] private Transform[] movePoints;
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        MoveToRandomPoint();
    }

    private void Update()
    {
        if (!agent.pathPending && agent.remainingDistance <= 0.2f)
        {
            MoveToRandomPoint();
        }
    }

    private void MoveToRandomPoint()
    {
        if (movePoints == null || movePoints.Length == 0) return;

        int randomIndex = Random.Range(0, movePoints.Length);
        agent.SetDestination(movePoints[randomIndex].position);
    }

    public void Shoo()
    {
        MoveToRandomPoint();
    }
}