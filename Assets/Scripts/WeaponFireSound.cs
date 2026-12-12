using UnityEngine;

public class WeaponFireSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fireSound;

    private void OnEnable()
    {
        AbstractWeapon.OnWeaponFired += PlayFireSound;
    }

    private void OnDisable()
    {
        AbstractWeapon.OnWeaponFired -= PlayFireSound;
    }

    private void PlayFireSound()
    {
        audioSource.PlayOneShot(fireSound);
    }
}
