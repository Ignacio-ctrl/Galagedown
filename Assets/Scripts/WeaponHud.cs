using TMPro;
using UnityEngine;
using static Weapon;
public class WeaponHud : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weaponText;
    [SerializeField] private PlayerWeaponController weapons;
    [SerializeField] private TMP_Text inventoryText;


    private void Start()
    {
        UpdateWeaponText(weapons.CurrentWeaponType);

        weaponText.enabled = false;
        inventoryText.enabled = false;
    }
    private void Update()
    {
        bool showHud = Input.GetKey(KeyCode.Tab);

        weaponText.enabled = showHud;
        inventoryText.enabled = showHud;
    }
    private void OnEnable()
    {
        PlayerWeaponController.OnWeaponChanged += UpdateWeaponText;
        PlayerWeaponController.OnWeaponStatsChanged += RefreshWeaponText;
    }
    private void OnDisable()
    {
        PlayerWeaponController.OnWeaponChanged -= UpdateWeaponText;
        PlayerWeaponController.OnWeaponStatsChanged -= RefreshWeaponText;
    }
    private void UpdateWeaponText(WeaponType type) 
    {

        AbstractWeapon weapon = weapons.CurrentWeapon;

        if (weapon == null) return;

        weaponText.text = "Arma: " + type + "MK-" + weapons.CurrentWeaponTier + "\nDaño: " + weapon.CurrentDamage.ToString("F2") + "\nCooldown: " + weapon.CurrentCooldown.ToString("F2") + "s";
    }
    private void RefreshWeaponText()
    {
        UpdateWeaponText(weapons.CurrentWeaponType);
    }
}
