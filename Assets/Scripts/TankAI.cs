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
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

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

        // FIX: agent tayyor ekanligini bir joyda tekshiramiz
        bool agentReady = agent != null && agent.enabled && agent.isOnNavMesh;

        float distance = Vector3.Distance(transform.position, player.position);

        transform.LookAt(new Vector3(
            player.position.x,
            transform.position.y,
            player.position.z));

        if (distance <= detectionRange && distance > stopDistance)
        {
            if (agentReady)
                agent.SetDestination(player.position);
        }
        else
        {
            // FIX: faqat agent tayyor bo'lganda ResetPath chaqiramiz
            if (agentReady)
                agent.ResetPath();
        }
    }
}