using UnityEngine;

[System.Serializable]
public class CustomerData
{
    public Sprite cusImage;
    public float greed;
    public float professionalism;
    public float startPatience;
    public float currentPatience;
    public float sellerEstimate;
    public float startAskingPrice;
    public float currentAskingPrice;
    public float lowestPrice;
    public ItemData item;

    public bool isBuyer;
    public float currentBuyingPrice;
    public float highestBuyingPrice;
}