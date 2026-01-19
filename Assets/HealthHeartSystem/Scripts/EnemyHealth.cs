using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("Invulnerability")]
    public float invulnerabilityTime = 0.5f;
    private bool isInvulnerable = false;
    private bool isDead = false;

    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D col;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        currentHealth = maxHealth;
    }

    /// <summary>
    /// Наносим урон врагу
    /// </summary>
    /// <param name="damage">Сколько урона</param>
    /// <param name="collision">Collider игрока (опционально)</param>
    public void TakeDamage(int damage, Collider2D collision = null)
    {
        if (isInvulnerable || isDead)
            return;

        // Проверка: если удар сверху, урон не наносим
        if (collision != null)
        {
            // Если точка контакта игрока выше верхней границы врага — это удар сверху
            if (collision.bounds.min.y > col.bounds.center.y)
                return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hurt");
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    private void Die()
    {
        isDead = true;

        // 🛑 Полная остановка врага
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        // выключаем коллайдер
        col.enabled = false;

        // ❗ Выключаем все скрипты движения и поведения
        foreach (MonoBehaviour mb in GetComponents<MonoBehaviour>())
        {
            if (mb != this && !(mb is Animator))
                mb.enabled = false;
        }

        // Анимация смерти
        animator.ResetTrigger("Hurt");
        animator.SetTrigger("Die");

        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityTime);
        isInvulnerable = false;
    }

    private IEnumerator DestroyAfterDeath()
    {
        // Ждём длину анимации смерти
        yield return new WaitForSeconds(
            animator.GetCurrentAnimatorStateInfo(0).length
        );

        Destroy(gameObject);
    }

    /// <summary>
    /// Проверка для других скриптов
    /// </summary>
    public bool IsDead()
    {
        return isDead;
    }
}
