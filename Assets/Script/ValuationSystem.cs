using UnityEngine;

public class ValuationSystem : MonoBehaviour
{
    public void CalculateValues(CustomerData customer)
    {
        
        ItemData item = customer.item;

        item.actualValue = item.baseValue * item.condition / 100f;
        float playerError = Random.Range(0.85f, 1.15f);
        item.playerEsti = item.actualValue * playerError;
        float sellerError = Random.Range(0.85f, 1.15f);
        float professionalismMultiplier;

        if (customer.professionalism < 0.33f)
        {
            professionalismMultiplier = Random.Range(0.5f, 1f);
        }
        else if (customer.professionalism < 0.66f)
        {
            professionalismMultiplier = Random.Range(0.75f, 1f);
        }
        else
        {
            professionalismMultiplier = Random.Range(0.9f, 1f);
        }

        customer.sellerEstimate = item.actualValue
            * sellerError * professionalismMultiplier;

        customer.startAskingPrice = customer.sellerEstimate
            * (0.9f + 0.4f * customer.greed);

        customer.currentAskingPrice = customer.startAskingPrice;

        customer.lowestPrice = customer.sellerEstimate
            * (0.5f + 0.4f * customer.greed);

        item.actualValue = Mathf.Round(item.actualValue);
        item.playerEsti = Mathf.Round(item.playerEsti);

        customer.sellerEstimate = Mathf.Round(customer.sellerEstimate);
        customer.startAskingPrice = Mathf.Round(customer.startAskingPrice);
        customer.currentAskingPrice = customer.startAskingPrice;
        customer.lowestPrice = Mathf.Round(customer.lowestPrice);




        Debug.Log("Actual Value: " + item.actualValue);
        Debug.Log("Player Estimate: " + item.playerEsti);
        Debug.Log("Professionalism: " + customer.professionalism);
        Debug.Log("Seller Estimate: " + customer.sellerEstimate);
        Debug.Log("Start Price: " + customer.startAskingPrice);
        Debug.Log("Lowest Price: " + customer.lowestPrice);
    }



    public void CalculateBuyerPrices(CustomerData customer)
    {
        float value = customer.item.actualValue;
        float greed = customer.greed;

        customer.currentBuyingPrice = Mathf.Max(1f,
            Mathf.Round(value * (0.75f - 0.20f * greed)));

        customer.highestBuyingPrice = Mathf.Max(customer.currentBuyingPrice,
            Mathf.Round(value * (1.15f - 0.20f * greed)));
    }
}