using UnityEngine;

public interface IDamageable
{
    public void ApplyDamage(float damage, GameObject pest = null);
}
