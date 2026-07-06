using UnityEngine;
using System.Collections; // <-- BẮT BUỘC CÓ DÒNG NÀY

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 500; // <-- ĐÃ SỬA THÀNH 500
    private int currentHealth;
    private Animator anim;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
    }

    // Hàm này được gọi từ PlayerCombat
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(name + " bị mất " + damage + " máu, còn lại " + currentHealth);
        
        // Kích hoạt animation bị thương (Trigger "Hurt")
        if (anim != null)
        {
            anim.SetTrigger("Hurt");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(name + " đã bị tiêu diệt!");
        
        // Kích hoạt animation chết (Trigger "Die")
        if (anim != null)
        {
            anim.SetTrigger("Die");
        }

        GetComponent<Collider2D>().enabled = false; 
        this.enabled = false;
        
        // Tắt script AI (nếu có)
        BossAI aiScript = GetComponent<BossAI>();
        if (aiScript != null)
        {
            aiScript.enabled = false;
        }
        
        StartCoroutine(DieAndFall());
    }
    
    // (Coroutine DieAndFall giữ nguyên)
    private IEnumerator DieAndFall()
    {
        float jumpHeight = 0.5f;
        float jumpDuration = 0.3f; 
        Vector3 originalPosition = transform.position;
        Vector3 targetPosition = originalPosition + Vector3.up * jumpHeight;

        float timeElapsed = 0f;
        while (timeElapsed < jumpDuration)
        {
            transform.position = Vector3.Lerp(originalPosition, targetPosition, timeElapsed / jumpDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
        yield return new WaitForSeconds(0.2f); 

        float fallDuration = 0.5f; 
        Vector3 fallTargetPosition = originalPosition- Vector3.up * 0.5f;
        timeElapsed = 0f;

        while (timeElapsed < fallDuration)
        {
            transform.position = Vector3.Lerp(targetPosition, fallTargetPosition, timeElapsed / fallDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = fallTargetPosition;

        Destroy(gameObject);
    }
}