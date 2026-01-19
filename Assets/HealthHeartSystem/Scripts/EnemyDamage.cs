using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 1;

    private EnemyAnimator enemyAnimator;

    void Start()
    {
        enemyAnimator = GetComponent<EnemyAnimator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth == null)
            return;

        // ▶️ Враг ВСЕГДА атакует
        if (enemyAnimator != null)
            enemyAnimator.PlayAttack();

        playerHealth.TakeDamage(damage);

        // ⬇️ Если игрок сверху — враг тоже получает урон
        if (collision.contacts[0].normal.y < -0.5f)
        {
            EnemyHealth enemyHealth = GetComponent<EnemyHealth>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(1);
        }
    }
}
