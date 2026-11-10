using UnityEngine;
using System.Collections.Generic;

public class ItemGenerator : MonoBehaviour
{
    public List<ItemData> itemList = new List<ItemData>();
    public float minCondition = 20f;
    public float maxCondition = 100f;
    public ItemData generatedItem;

    public void GenerateItem()
    {
        if (itemList.Count == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, itemList.Count);
        ItemData selectedItem = itemList[randomIndex];

        generatedItem = new ItemData();
        generatedItem.itemID = System.Guid.NewGuid().ToString();
        generatedItem.itemName = selectedItem.itemName;
        generatedItem.itemImage = selectedItem.itemImage;
        generatedItem.category = selectedItem.category;
        generatedItem.rarity = selectedItem.rarity;
        generatedItem.baseValue = selectedItem.baseValue;
        generatedItem.condition = Random.Range(minCondition, maxCondition);
    }
}