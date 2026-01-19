using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    public static DamageFlash Instance;

    public Image flashImage;
    public float flashTime = 0.2f;
    public float maxAlpha = 0.4f;

    void Awake()
    {
        Instance = this;
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashCoroutine());
    }

    IEnumerator FlashCoroutine()
    {
        flashImage.color = new Color(1, 0, 0, maxAlpha);
        yield return new WaitForSeconds(flashTime);
        flashImage.color = new Color(1, 0, 0, 0);
    }
}
