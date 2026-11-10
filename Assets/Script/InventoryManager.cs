using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public List<ItemData> items = new List<ItemData>();
    public GameObject inventoryPanel;
    public GameObject detailPanel;
    public Image[] slotImage;
    public Image detailImage;
    public TMP_Text category;
    public TMP_Text rarity;
    public TMP_Text condition;
    public TMP_Text estiP;
    public TMP_Text purchaseP;
    public TMP_Text slotCount;


    void Start()
    {
        UpdateSlots();
    }


    public bool IsFull()
    {
        return items.Count >= 8;
    }

    public void AddItem(ItemData item)
    {
      items.Add(item);

        UpdateSlots();
    }

    public void OpenInventory()
    {
        inventoryPanel.SetActive(true);
        detailPanel.SetActive(false);
        UpdateSlots();
    }

    public void CloseInventory()
    {
        detailPanel.SetActive(false);
        inventoryPanel.SetActive(false);
    }

    public void UpdateSlots()
    {
        slotCount.text = items.Count + "/8";


        for (int i = 0; i < slotImage.Length; i++)
        {
            if (i < items.Count)
            {
                slotImage[i].sprite = items[i].itemImage;
                slotImage[i].enabled = true;
            }
            else
            {
                slotImage[i].sprite = null;
                slotImage[i].enabled = false;
            }
        }
    }

    public void OpenItem(int slotNumber)
    {
        if (slotNumber < 0 || slotNumber >= items.Count)
        {
            return;
        }

        ItemData item = items[slotNumber];

        detailPanel.SetActive(true);
        detailImage.sprite = item.itemImage;

        category.text = "Category: " + item.category;
        rarity.text = "Rarity: " + item.rarity;

        estiP.text = "Estimate: $"
            + item.playerEsti.ToString("F0");

        purchaseP.text = "Bought for: $"
            + item.buyp.ToString("F0");

        condition.text = "Condition: " + item.GetConditionText();
    }

    public void CloseItem()
    {
        detailPanel.SetActive(false);
    }
}