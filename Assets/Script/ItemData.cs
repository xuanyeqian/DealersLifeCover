using UnityEngine;

[System.Serializable]
public class ItemData
{
    public string itemID;
    public string itemName;
    public Sprite itemImage;
    public string category;
    public string rarity;
    public float condition;
    public float baseValue;
    public float actualValue;
    public float playerEsti;
    public float buyp;


    public string GetConditionText()
    {
        if (condition < 25f)
        {
            return "Terrible";
        }
        else if (condition < 50f)
        {
            return "Bad";
        }
        else if (condition < 75f)
        {
            return "Good";
        }
        else
        {
            return "Very Good";
        }
    }
}