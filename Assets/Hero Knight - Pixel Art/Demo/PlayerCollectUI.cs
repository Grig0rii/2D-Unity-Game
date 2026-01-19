using UnityEngine;
using UnityEngine.UI;

public class PlayerCollectUI : MonoBehaviour
{
    public int coins = 0; // счетчик монет
    public Text coinText; // Для обычного Text
    // public TMP_Text coinText; // Для TextMeshPro

    private bool canCollect = true; // защита от двойного срабатывания

    private void Start()
    {
        UpdateCoinText();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, что столкнулись с монетой и можем собирать
        if (collision.CompareTag("Coin") && canCollect)
        {
            canCollect = false; // блокируем повторное срабатывание на этом кадре

            coins++; // увеличиваем счетчик
            UpdateCoinText(); // обновляем UI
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

    void UpdateCoinText()
    {
        if (coinText != null)
            coinText.text = "Монеты: " + coins;
    }
}
