using UnityEngine;

public class EnemyFollowPlayer : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float detectRange = 5f;
    public float attackRange = 1.2f;

    private Transform player;
    private Animator anim;

    private bool isAttacking = false;
    private bool isTakingHit = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        // đang bị đánh → không di chuyển hoặc tấn công
        if (isTakingHit)
        {
            anim.SetFloat("Speed", 0);
            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);

        // Nếu gần quá thì tấn công
        if (distance <= attackRange)
        {
            Attack();
            FlipToPlayer();
            return;
        }

        // Nếu trong tầm phát hiện thì chạy đến
        if (distance <= detectRange)
        {
            MoveTowardPlayer();
        }
        else
        {
            anim.SetFloat("Speed", 0);
        }

        FlipToPlayer();
    }

    // ------ MOVE ------
    void MoveTowardPlayer()
    {
        if (isAttacking) return;

        anim.SetFloat("Speed", 1f);

        transform.position = Vector2.MoveTowards(
            transform.position,
            new Vector2(player.position.x, transform.position.y), // chỉ chạy ngang
            moveSpeed * Time.deltaTime
        );
    }

    // ------ ATTACK ------
    void Attack()
    {
        if (isAttacking) return;

        isAttacking = true;
        anim.SetFloat("Speed", 0);
        anim.SetTrigger("Hit");

        Invoke(nameof(ResetAttack), 0.8f);
    }

    void ResetAttack()
    {
        isAttacking = false;
    }

    // ------ TAKE HIT ------
    public void TakeHit()
    {
        if (isTakingHit) return;

        Debug.Log("take hit");

        isTakingHit = true;
        isAttacking = false;

        anim.SetFloat("Speed", 0);
        anim.SetTrigger("TakeHit");

        Invoke(nameof(ResetTakeHit), 0.5f); // thời gian animation bị đánh
    }

    void ResetTakeHit()
    {
        isTakingHit = false;
    }

    // ------ FLIP ------
    void FlipToPlayer()
    {
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }
}
