using UnityEngine;

public class Bazooka : MonoBehaviour, IWeapon
{
    [Header("References")]
    [SerializeField] private Transform shooPoint;
    [SerializeField] private Projectile projectile;
    
    [Header("Base Parameters")]
    [SerializeField] private float damage = 10;
    [SerializeField] private float shootRate = 1;
    [SerializeField] private float projectileSpeed = 20;
    
    private float _nextFireTime = -99;
    
    private void Update()
    {
        if(!Input.GetMouseButton(0)) return;
        
        if (Time.time > _nextFireTime)
        {
            _nextFireTime = Time.time + shootRate;
            Shoot();
        }
    }

    public void Shoot()
    {
        Debug.Log("SHOOT chaqirildi!");

        var projectileInstance = Instantiate(
            projectile,
            shooPoint.position,
            Camera.main.transform.rotation); // ← KAMERA YO'NALISHIDA OTISH!

        projectileInstance.Initialize(projectileSpeed, damage);

        if (GameManager.Instance != null)
            GameManager.Instance.UseAmmo();
    }
}
