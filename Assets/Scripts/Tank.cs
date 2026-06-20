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
                Vector3 force = awayDir.normalized * (separationForce * (1 - dist / separationRadius));
                bool agentReady = _agent != null && _agent.enabled && _agent.isOnNavMesh;
                if (agentReady) _agent.Move(force * Time.deltaTime);
                else transform.position += force * Time.deltaTime;
            }
        }
    }

    public void ApplyDamage(float damage, GameObject damageDealer = null)
    {
        // FIX: o'lgan tank ham zarar qabul qilsin (collider yoqilgan)
        // faqat Die() ni qayta chaqirmaymiz — _isDead flag orqali
        if (damage < 0) return;

        // O'lgan tankka zarar berishni log qilmaymiz, lekin portlash effekti chiqaramiz
        if (_isDead)
        {
            // Tank allaqachon o'lgan — faqat portlash effektini ko'rsatamiz
            if (explosionPrefab != null)
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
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

        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        AudioManager.Instance?.PlayExplosion();

        if (GameManager.Instance != null)
            GameManager.Instance.TankKilled();

        if (_agent != null)
        {
            _agent.ResetPath();
            _agent.enabled = false;
        }

        // FIX: Collider O'CHIRILMAYDI — tank Destroy bo'lgunicha
        // raketalar unga tegishda davom etadi (portlash effekti chiqadi)
        // Collider faqat tank sahnadan butunlay yo'qolganda o'chadi (Destroy bilan)

        Destroy(gameObject, 10f);
    }
}