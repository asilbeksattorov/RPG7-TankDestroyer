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
    [SerializeField] private float separationRadius = 8f;
    [SerializeField] private float separationForce = 8f;

    private float _currentHealth;
    private Transform _player;
    private NavMeshAgent _agent;
    private bool _isDead = false;

    private void Start()
    {
        _currentHealth = maxHealth;
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) _player = playerObj.transform;

        _agent = GetComponent<NavMeshAgent>();
        if (_agent != null)
        {
            _agent.speed = moveSpeed;
            _agent.stoppingDistance = 10f;
            _agent.radius = 2.5f;
            _agent.avoidancePriority = Random.Range(1, 99);
        }
    }

    private void Update()
    {
        if (_isDead) return;
        if (_player == null) return;

        Vector3 direction = (_player.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, _player.position);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(direction),
            Time.deltaTime * 2f);

        bool agentReady = _agent != null && _agent.enabled && _agent.isOnNavMesh;
        if (agentReady)
        {
            if (distance > 10f) _agent.SetDestination(_player.position);
            else _agent.ResetPath();
        }
        else if (distance > 10f)
        {
            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        ApplySeparation();
    }

    private void ApplySeparation()
    {
        Collider[] nearbyTanks = Physics.OverlapSphere(transform.position, separationRadius);
        foreach (Collider col in nearbyTanks)
        {
            if (col.gameObject == gameObject) continue;
            if (!col.GetComponent<Tank>()) continue;

            Vector3 awayDir = transform.position - col.transform.position;
            float dist = awayDir.magnitude;
            if (dist < separationRadius && dist > 0)
            {
                float strength = (separationRadius - dist) / separationRadius;
                Vector3 force = awayDir.normalized * separationForce * strength;

                bool agentReady = _agent != null && _agent.enabled && _agent.isOnNavMesh;
                if (agentReady) _agent.Move(force * Time.deltaTime);
                else transform.position += force * Time.deltaTime;
            }
        }
    }

    public void ApplyDamage(float damage, GameObject damageDealer = null)
    {
        if (damage < 0) return;

        if (_isDead)
        {
            if (explosionPrefab != null)
            {
                GameObject ex = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                Destroy(ex, 3f);
            }
            AudioManager.Instance?.PlayExplosion();
            return;
        }

        _currentHealth -= damage;
        Debug.Log("Tank HP: " + _currentHealth);

        if (healthBarFill != null)
            healthBarFill.fillAmount = Mathf.Clamp01(_currentHealth / maxHealth);

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        if (_isDead) return;
        _isDead = true;

        Debug.Log("Tank portladi!");

        // FIX: VFX ni alohida Instantiate qilib, 3s dan keyin o'chiramiz
        // tank bilan bir vaqtda yo'qoladi
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 6f);
        }

        AudioManager.Instance?.PlayExplosion();

        if (GameManager.Instance != null)
            GameManager.Instance.TankKilled();

        if (_agent != null)
        {
            _agent.ResetPath();
            _agent.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // FIX: tank ham 3s dan keyin o'chadi — VFX bilan bir vaqtda
        Destroy(gameObject, 6f);
    }
}
