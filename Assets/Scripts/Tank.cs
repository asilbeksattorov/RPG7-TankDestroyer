using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Tank : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100;
    [Header("UI")]
    [SerializeField] private Image healthBarFill;
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;
    [Header("Separation")]
    [SerializeField] private float separationRadius = 5f;
    [SerializeField] private float separationForce = 2f;

    private float _currentHealth;
    private Transform _player;
    private NavMeshAgent _agent;

    private void Start()
    {
        _currentHealth = maxHealth;
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            _player = playerObj.transform;

        _agent = GetComponent<NavMeshAgent>();
        if (_agent != null)
        {
            _agent.speed = moveSpeed;
            _agent.stoppingDistance = 10f;
            _agent.radius = 2.5f;
        }
    }

    private void Update()
    {
        if (_player == null) return;

        Vector3 direction = (_player.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, _player.position);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(direction),
            Time.deltaTime * 2f);

        if (_agent != null && _agent.isOnNavMesh)
        {
            if (distance > 10f)
                _agent.SetDestination(_player.position);
            else
                _agent.ResetPath();
        }
        else if (distance > 10f)
        {
            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        ApplySeparation();
    }

    private void ApplySeparation()
    {
        Collider[] nearbyTanks = Physics.OverlapSphere(
            transform.position, separationRadius);

        foreach (Collider col in nearbyTanks)
        {
            if (col.gameObject == gameObject) continue;
            if (!col.GetComponent<Tank>()) continue;

            Vector3 awayDirection = transform.position - col.transform.position;
            float distance = awayDirection.magnitude;

            if (distance < separationRadius && distance > 0)
            {
                Vector3 force = awayDirection.normalized
                    * (separationForce * (1 - distance / separationRadius));

                if (_agent != null && _agent.isOnNavMesh)
                    _agent.Move(force * Time.deltaTime);
                else
                    transform.position += force * Time.deltaTime;
            }
        }
    }

    // ← YANGI: Raketa tegsa damage olsin
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Tankka tegdi: " + other.gameObject.name);

        if (other.gameObject.layer == LayerMask.NameToLayer("Rocket"))
        {
            Debug.Log("Raketa tegdi! Damage berilmoqda...");
            ApplyDamage(100, other.gameObject);
        }
    }

    public void ApplyDamage(float damage, GameObject damageDealer = null)
    {
        if (damage < 0) return;
        _currentHealth -= damage;
        Debug.Log("Tank HP: " + _currentHealth);

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }

        if (healthBarFill != null)
            healthBarFill.fillAmount = _currentHealth / maxHealth;
    }

    private void Die()
    {
        Debug.Log("Tank portladi!");

        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        if (GameManager.Instance != null)
            GameManager.Instance.TankKilled();

        Destroy(gameObject, 0.1f);
    }
}