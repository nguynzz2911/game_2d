using UnityEngine;

public class Trap1_KillPlayer : MonoBehaviour
{
    private bool isTrap1Active = false;
    private Collider2D playerInside = null;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playerInside = collision;

        if (!isTrap1Active) return;

        DamagePlayer(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playerInside = null;
    }

    private void DamagePlayer(Collider2D col)
    {
        // 🔥 SỬA LẠI DÒNG NÀY — DÙNG PlayerCombat
        PlayerCombat combat = col.GetComponent<PlayerCombat>();
        if (combat != null)
        {
            combat.TakeDamage(50);
        }
    }

    public void ActivateTrap1()
    {
        isTrap1Active = true;

        // Nếu Player đang đứng trong trap lúc trap bật
        if (playerInside != null)
        {
            DamagePlayer(playerInside);
        }
    }
}
