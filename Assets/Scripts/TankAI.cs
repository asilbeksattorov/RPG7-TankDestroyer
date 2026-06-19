using UnityEngine;
using UnityEngine.AI;

public class TankAI : MonoBehaviour
{
    [Header("Settings")]
    public float detectionRange = 50f;
    public float stopDistance = 15f;
    public float fireRate = 2f;

    private Transform player;
    private NavMeshAgent agent;
    private float nextFireTime;

    void Start()
    {
        // O'yinchini topish
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        // NavMeshAgent olish
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.speed = 3f;
            agent.stoppingDistance = stopDistance;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // O'yinchi yaqin bo'lsa - qarab tur
        transform.LookAt(new Vector3(
            player.position.x,
            transform.position.y,
            player.position.z));

        // O'yinchiga yaqinlash
        if (distance <= detectionRange && distance > stopDistance)
        {
            if (agent != null && agent.isOnNavMesh)
                agent.SetDestination(player.position);
        }
        else if (agent != null)
        {
            agent.ResetPath();
        }
    }
}