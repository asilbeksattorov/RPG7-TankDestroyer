using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody _body;
    private float _damage;
    private float _speed;
    private bool _hasHit = false;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
        _body.useGravity = false;
        _body.isKinematic = true; // Kinematic - fizika ta'sir qilmasin
        _body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }

    private void Start()
    {
        Destroy(gameObject, 5f);
    }

    public void Initialize(float flySpeed = 1, float damage = 1)
    {
        _speed = flySpeed;
        _damage = damage;
    }

    private void Update()
    {
        if (_hasHit) return;
        // Kinematic bo'lgani uchun transform orqali harakatlantiramiz
        transform.position += transform.forward * _speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasHit) return;
        if (other.CompareTag("Player")) return;
        if (other.gameObject.layer == gameObject.layer) return;

        Debug.Log("Raketa tegdi: " + other.name + " | Tag: " + other.tag);

        _hasHit = true;

        // Tank yoki uning bolalariga tekshirish
        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable == null)
            damageable = other.GetComponentInParent<IDamageable>();
        if (damageable == null)
            damageable = other.GetComponentInChildren<IDamageable>();

        if (damageable != null)
        {
            Debug.Log("Damage berildi: " + _damage);
            damageable.ApplyDamage(_damage, gameObject);
        }

        Destroy(gameObject);
    }
}