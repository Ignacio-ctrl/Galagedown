using UnityEngine;
using TMPro;
using Galagedon.Estructuras;

public class PlayerInventory : MonoBehaviour
{
    private SimpleLinkedList<ShopItem> itemsDelJugador =
        new SimpleLinkedList<ShopItem>();

    [SerializeField] private TMP_Text inventoryText;

    private void Awake()
    {
        // Arma inicial del jugador
        ShopItem initialWeapon = new ShopItem(
            "normal_1",
            "Normal MK-I",
            ShopCategory.Weapon,
            ShopRarity.Common,
            "Normal",
            1,
            1f);

        itemsDelJugador.Add(initialWeapon);

        UpdateInventory();
    }
    // Agrega una recompensa al inventario del jugador
    public void AddReward(ShopItem item)
    {
        if (item == null)
            return;

        ShopItem[] items = itemsDelJugador.ToArray();

        // Buscamos si ya tenemos una version anterior
        foreach (ShopItem current in items)
        {
            if (current.category == item.category &&
                current.familyId == item.familyId)
            {
                if (current.tier >= item.tier)
                    return;

                itemsDelJugador.Remove(current);
                break;
            }
        }

        // Agregamos la nueva recompensa
        itemsDelJugador.Add(item);

        UpdateInventory();
    }
    // Actualiza el texto del inventario en la UI
    private void UpdateInventory()
    {
        if (inventoryText == null)
            return;

        inventoryText.text = "INVENTARIO\n\n";

        foreach (ShopItem item in itemsDelJugador.ToArray())
        {
            inventoryText.text += item.displayName + "\n";
        }
    }
}