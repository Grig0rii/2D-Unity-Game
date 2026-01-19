using UnityEngine;
using System.Collections;

public class Spike : MonoBehaviour
{
    public float damageInterval = 1f;
    public int damage = 1;

    private Coroutine damageCoroutine;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            damageCoroutine = StartCoroutine(DamageOverTime(collision));
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StopCoroutine(damageCoroutine);
        }
    }

    IEnumerator DamageOverTime(Collider2D player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        while (true)
        {
            if (health != null)
                health.TakeDamage(damage);

            yield return new WaitForSeconds(damageInterval);
        }
    }
}
