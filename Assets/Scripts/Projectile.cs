using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody _body;
    
    private float _damage;
    private float _speed;
    
    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
    }
    
    public void Initialize(float flySpeed = 1, float damage = 1)
    {
        _speed = flySpeed;
        _damage = damage;
    }
    
    private void FixedUpdate()
    {
        _body.velocity = transform.forward * _speed;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.ApplyDamage(_damage,  gameObject);
        }
        Destroy(gameObject);
    }
}
