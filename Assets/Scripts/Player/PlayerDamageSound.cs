using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerDamageSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private float audioCoolDown = 0.25f;

    private float nextSoundTime;

    private void OnEnable()
    {
        health.OnPlayerDamaged += PlayDamageSound;
    }
    private void OnDisable()
    {
        health.OnPlayerDamaged -= PlayDamageSound;
    }

    private void PlayDamageSound()
    {
        if (Time.time < nextSoundTime) return;

        if (audioSource == null || damageSound == null) return;

        audioSource.PlayOneShot(damageSound);

        nextSoundTime = Time.time + audioCoolDown;

    }

}
