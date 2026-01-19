using UnityEngine;

public class PlayerCollect : MonoBehaviour
{
    public int coins = 0; // Счетчик монет

    // Защита от двойного срабатывания
    private bool canCollect = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, что столкнулись с монетой
        if (collision.CompareTag("Coin") && canCollect)
        {
            canCollect = false; // блокируем повторное срабатывание на этом кадре

            coins++; // увеличиваем счетчик
            Debug.Log("Монеты: " + coins);

            Destroy(collision.gameObject); // удаляем монету

            // Разблокируем сбор на следующем кадре
            StartCoroutine(ResetCollect());
        }
    }

    private System.Collections.IEnumerator ResetCollect()
    {
        yield return null; // ждём один кадр
        canCollect = true;
    }
}
