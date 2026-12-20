
using UnityEngine;
using TMPro;

public class ItemInteractable : MonoBehaviour, IInteractable
{
    public string itemName = "Chìa khóa";

    public TMP_Text inventoryText;

    public string GetPrompt()
    {
        return "[E] Nhặt " + itemName;
    }

    public void Interact()
    {
        Debug.Log("Đã nhặt: " + itemName);

        if (inventoryText != null)
        {
            inventoryText.text =
                "Đã thu thập: " + itemName;
        }

        Destroy(gameObject);
    }
}
