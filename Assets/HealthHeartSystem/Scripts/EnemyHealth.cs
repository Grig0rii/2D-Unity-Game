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

    [Header("UI")]
    public EnemyHealthUI heartsUI; // Ссылка на UI врага

    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D col;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        currentHealth = maxHealth;

        // Настройка UI
        if (heartsUI != null)
            heartsUI.Setup(this);
    }

    /// <summary>
    /// Геттер для UI
    /// </summary>
    public int CurrentHealth => currentHealth;

    /// <summary>
    /// Наносим урон врагу
    /// </summary>
    public void TakeDamage(int damage, Collider2D collision = null)
    {
        if (isInvulnerable || isDead) return;

        // Проверка: если удар сверху, урон не наносим
        if (collision != null)
        {
            if (collision.bounds.min.y > col.bounds.center.y)
                return;
        }

        currentHealth -= damage;

        // Обновляем UI
        if (heartsUI != null)
            heartsUI.UpdateHearts();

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

        // Полная остановка врага
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        // Выключаем коллайдер
        col.enabled = false;

        // Отключаем все скрипты движения и поведения (кроме Animator и этого скрипта)
        foreach (MonoBehaviour mb in GetComponents<MonoBehaviour>())
        {
            if (mb != this && !(mb is Animator))
                mb.enabled = false;
        }

        // Анимация смерти
        animator.ResetTrigger("Hurt");
        animator.SetTrigger("Die");

        // Удаляем UI
        if (heartsUI != null)
            Destroy(heartsUI.gameObject);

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
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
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
