using UnityEngine;
using System; 

public class MaggotController : MonoBehaviour
{
    public event Action OnDefeated;
    
    public float health = 8f;
    
    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (OnDefeated != null)
        {
            OnDefeated.Invoke();
        }
        
        Destroy(gameObject);
    }
}