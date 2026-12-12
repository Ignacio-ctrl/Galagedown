using System.Collections;
using UnityEngine;

public class PlayerDamageFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Color FinalColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private float flashCoolDown = 0.25f;


    private Color originalColor;
    private float nextFlashTime;

    private void Awake()
    {
        if (sprite != null)
        {
            originalColor = sprite.color;
        }
    }

    private void OnEnable()
    {
        health.OnPlayerDamaged += Flash;  
    }
    private void OnDisable()
    {
        health.OnPlayerDamaged -= Flash;

        StopAllCoroutines();

        if(sprite != null)
        {
            sprite.color = originalColor;
        }
    }

    private void Flash()
    {
        if (sprite == null || Time.time < nextFlashTime) return;

        nextFlashTime = Time.time + flashCoolDown;

        StartCoroutine(DamageFLash());

    }

    private IEnumerator DamageFLash()
    {
        sprite.color = FinalColor;

        yield return new WaitForSecondsRealtime(flashDuration);

        sprite.color = originalColor;
    }


}
