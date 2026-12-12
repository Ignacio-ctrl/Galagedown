using TMPro;
using UnityEngine;
using static Weapon;
public class WeaponHud : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weaponText;
    [SerializeField] private PlayerWeaponController weapons;


    private void Start()
    {
        UpdateWeaponText(weapons.CurrentWeaponType);  
    }
    private void OnEnable()
    {
        PlayerWeaponController.OnWeaponChanged += UpdateWeaponText;
    }
    private void OnDisable()
    {
        PlayerWeaponController.OnWeaponChanged -= UpdateWeaponText;
    }
    private void UpdateWeaponText(WeaponType type) 
    {
        weaponText.text = "Arma: " + type;
    }
}
