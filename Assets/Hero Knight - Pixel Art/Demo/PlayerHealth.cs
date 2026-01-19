using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Жизни")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Отталкивание")]
    public float knockbackForceX = 6f;
    public float knockbackForceY = 6f;

    [Header("Неуязвимость")]
    public float invulnerabilityTime = 1.5f;

    [Header("Респавн")]
    public Vector3 respawnPoint;
    public float respawnDelay = 2f;

    private bool isInvulnerable = false;
    private bool isDead = false;

    private Rigidbody2D rb;
    private Animator animator;
    private HeroKnight hero;
    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        hero = GetComponent<HeroKnight>();
        sr = GetComponent<SpriteRenderer>();

        respawnPoint = transform.position;
    }

    public void TakeDamage(int damage)
    {
        // ❗ Защиты
        if (isInvulnerable || isDead)
            return;

        currentHealth -= damage;

        // Камера + вспышка
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake();

        if (DamageFlash.Instance != null)
            DamageFlash.Instance.Flash();

        // Анимация урона
        if (animator != null)
            animator.SetTrigger("Hurt");

        // Отталкивание
        Vector2 knockbackDir = new Vector2(
            transform.localScale.x > 0 ? -1 : 1,
            1
        );

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(
            new Vector2(knockbackDir.x * knockbackForceX, knockbackForceY),
            ForceMode2D.Impulse
        );

        // Проверка смерти
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(Invulnerability());
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        if (animator != null)
            animator.SetTrigger("Death");

        if (hero != null)
            hero.enabled = false;

        // ❗ Отключаем физику
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);

        transform.position = respawnPoint;
        currentHealth = maxHealth;

        isDead = false;

        rb.simulated = true;

        if (hero != null)
            hero.enabled = true;

        if (animator != null)
            animator.Play("Idle");

        StartCoroutine(Invulnerability());
    }

    IEnumerator Invulnerability()
    {
        isInvulnerable = true;

        // 👻 Проходим сквозь врагов
        SetEnemyCollision(true);

        float timer = 0f;

        while (timer < invulnerabilityTime)
        {
            if (sr != null)
                sr.enabled = !sr.enabled;

            yield return new WaitForSeconds(0.15f);
            timer += 0.15f;
        }

        if (sr != null)
            sr.enabled = true;

        // ✅ Возвращаем столкновения
        SetEnemyCollision(false);

        isInvulnerable = false;
    }

    void SetEnemyCollision(bool ignore)
    {
        int playerLayer = LayerMask.NameToLayer("Player");
        int enemyLayer = LayerMask.NameToLayer("Enemy");

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, ignore);
    }

    // 👇 Полезно для других объектов (шипы, ловушки)
    public bool IsInvulnerable()
    {
        return isInvulnerable || isDead;
    }
}
