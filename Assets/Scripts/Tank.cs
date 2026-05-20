using UnityEngine;
using UnityEngine.UI;

public class Tank : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100;
    
    [Header("UI")]
    [SerializeField] private Image healthBarFill;
    
    private float _currentHealth;
    
    private void Start()
    {
        _currentHealth = maxHealth;
    }
    
    public void ApplyDamage(float damage, GameObject damageDealer = null)
    {
        if (damage < 0) return;
        
        _currentHealth -= damage;
        
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            
            // Bu yerda Animatsiya va Particle Effectlaringizni ishlatishingiz mumkin...
            Destroy(gameObject, 0.1f);
        }
        
        healthBarFill.fillAmount = _currentHealth / maxHealth;
    }
}
