using UnityEngine;

public class PlayerCollision : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Lava"))
        {
            Debug.Log("hit lava → die");
            MeleeCombat meleeCombatComponent = GetComponent<MeleeCombat>();
           /* PlayerCombat combat = GetComponent<PlayerCombat>();
            if (combat != null)
            {
                combat.TakeDamage(9999);
                // combat.Die();           
            }*/
            if (meleeCombatComponent != null)
            {
                meleeCombatComponent.TakeDamage(9999);
                // combat.Die();           
            }
        }
        else if (collision.CompareTag("Lava_drop"))
        {
            Debug.Log("hit lava drop");
            MeleeCombat meleeCombatComponent = GetComponent<MeleeCombat>();
        /*    PlayerCombat combat = GetComponent<PlayerCombat>();
            if (combat != null)
            {
                combat.TakeDamage(50);

            }*/
            if (meleeCombatComponent != null)
            {
                meleeCombatComponent.TakeDamage(50);
                // combat.Die();           
            }
        }

    }
}