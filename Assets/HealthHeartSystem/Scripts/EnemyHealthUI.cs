using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthUI : MonoBehaviour
{
    [Header("Сердечки")]
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    private EnemyHealth enemyHealth;
    public Vector3 offset = new Vector3(0, 1.2f, 0); // под врагом

    /// <summary>
    /// Привязка UI к врагу
    /// </summary>
    public void Setup(EnemyHealth enemy)
    {
        enemyHealth = enemy;
        transform.SetParent(enemy.transform); // чтобы двигалось вместе
        UpdateHearts();
    }

    void LateUpdate()
    {
        if (enemyHealth != null)
        {
            transform.position = enemyHealth.transform.position + offset;
        }
    }

    /// <summary>
    /// Обновление сердечек при уроне
    /// </summary>
    public void UpdateHearts()
    {
        if (enemyHealth == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < enemyHealth.CurrentHealth)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }
}
