using UnityEngine;

public class EnemydeathSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathSound;

    private void OnEnable()
    {
        enemieHealth.OnEnemyKilled += PlayDeathSound;
    }

    private void OnDisable()
    {
        enemieHealth.OnEnemyKilled -= PlayDeathSound;
    }

    private void PlayDeathSound(int points)
    {
        audioSource.PlayOneShot(deathSound);
    }
        
}
