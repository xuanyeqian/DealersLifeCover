using UnityEngine;
using TMPro;

public class NegotiationManager : MonoBehaviour
{
    public TMP_InputField offerInput;
    public TMP_Text dialogue;
    public TMP_Text moneyText;
    public float money = 5000f;
    public CustomerData cCus;
    public bool isTrading;
    public float pLevel;
    public float cuttingRatio;
    public float pCost;
    public float reduceRatio;
    public float nextPrice;
    public float dealPrice;
    public InventoryManager inventoryManager;
    public GenerateUI generateUI;
    public TMP_Text nowPriceText;

    public void StartNegotiation(CustomerData customer)
    {
        cCus = customer;

        if (cCus == null || cCus.item == null)
        {
            isTrading = false;
            return;
        }

        pLevel = Random.Range(0f, 1f);
        cCus.startPatience = 100f - 50f * pLevel;
        cCus.currentPatience = cCus.startPatience;

        cCus.currentAskingPrice =
            Mathf.Round(cCus.startAskingPrice);
        dealPrice = 0f;
        isTrading = true;
        offerInput.interactable = true;


        if (cCus.isBuyer)
        {
            ShowBuyerOffer("I'd pay ", " for your "
                + cCus.item.itemName );
        }
        else
        {
            offerInput.text =
                cCus.currentAskingPrice.ToString("F0");

            dialogue.text = "I think <color=#2196F3><u>$"
                + cCus.currentAskingPrice.ToString("F0")
                + "</u></color> could be a fair price.";
        }



        UpdateNowPrice();
        UpdateMoneyUI();

        Debug.Log("Patience Level: " + pLevel);
        Debug.Log("Start Patience: " + cCus.startPatience);
    }


    void UpdateNowPrice()
    {
        float price;

        if (cCus.isBuyer)
        {
            price = cCus.currentBuyingPrice;
        }
        else
        {
            price = cCus.currentAskingPrice;
        }

        nowPriceText.text = "Now: $" + price.ToString("F0");
    }


    public void SubmitOffer()
    {
        if (isTrading == false)
        {
            generateUI.GenerateCustomer();
            return;
        }

        float playerPrice;

        if (float.TryParse(offerInput.text, out playerPrice) == false)
        {
            dialogue.text = "Please enter a price.";
            return;
        }


        playerPrice = Mathf.Round(playerPrice);



        if (cCus.isBuyer)
        {
            SubmitBuyerOffer(playerPrice);
            return;
        }

        if (playerPrice > money)
        {
            dialogue.text = "You don't have enough money.";
            return;
        }

        if (playerPrice >= cCus.currentAskingPrice)
        {
            CompleteDeal(playerPrice);
            return;
        }

        cuttingRatio = Mathf.Clamp01(
            (cCus.currentAskingPrice - playerPrice)
            / cCus.currentAskingPrice
        );

        reduceRatio = 0.35f - 0.3f * cCus.greed;

        nextPrice = cCus.currentAskingPrice
            - (cCus.currentAskingPrice
            - cCus.lowestPrice) * reduceRatio;

        nextPrice = Mathf.Round(nextPrice);

        if (playerPrice >= nextPrice)
        {
            CompleteDeal(playerPrice);
            return;
        }

        pCost = (10f + 40f * cuttingRatio)
            * (1f + 0.5f * pLevel);

        cCus.currentPatience -= pCost;

        Debug.Log("Player Offer: " + playerPrice);
        Debug.Log("Cutting Ratio: " + cuttingRatio);
        Debug.Log("Patience Cost: " + pCost);
        Debug.Log("Remaining Patience: "
            + cCus.currentPatience);

        if (cCus.currentPatience <= 0f)
        {
            cCus.currentPatience = 0f;

            isTrading = false;
            offerInput.interactable = false;

            dialogue.text = "You're wasting my time. I'm leaving.";

            return;
        }

        cCus.currentAskingPrice = nextPrice;
        UpdateNowPrice();

        dialogue.text = "That's too low. How about "
            + "<color=#2196F3><u>$"
            + nextPrice.ToString("F0")
            + "</u></color>?";

        offerInput.text = nextPrice.ToString("F0");

        Debug.Log("Seller Price: " + nextPrice);
    }

    public void CompleteDeal(float price)
    {
        if (isTrading == false)
        {
            return;
        }

        if (inventoryManager.IsFull())
        {
            dialogue.text = "Your inventory is full.";
            return;
        }

        price = Mathf.Round(price);

        if (price <= 0f || price > money)
        {
            dialogue.text = "You don't have enough money.";
            return;
        }

        isTrading = false;
        offerInput.interactable = false;

        dealPrice = price;
        money -= price;
        cCus.item.buyp = price;

        inventoryManager.AddItem(cCus.item);

        dialogue.text = "Deal! It's yours for "
            + "<color=#2196F3><u>$"
            + price.ToString("F0")
            + "</u></color>.";

        UpdateMoneyUI();

        Debug.Log("Deal Price: " + price);
        Debug.Log("Actual Value: " + cCus.item.actualValue);
    }


    void ShowBuyerOffer(string beforePrice, string afterPrice)
    {
        string price = cCus.currentBuyingPrice.ToString("F0");

        offerInput.text = price;

        dialogue.text = beforePrice
            + "<color=#2196F3><u>$" + price + "</u></color>"
            + afterPrice;
    }

    void SubmitBuyerOffer(float playerPrice)
    {
        float buyerPrice = cCus.currentBuyingPrice;
        float highestPrice = cCus.highestBuyingPrice;

        if (playerPrice <= buyerPrice)
        {
            CompleteSale(buyerPrice);
            return;
        }

        float raiseRatio = 0.35f - 0.30f * cCus.greed;

        float nextBuyerPrice = Mathf.Round(
            buyerPrice + (highestPrice - buyerPrice) * raiseRatio
        );

        if (playerPrice <= nextBuyerPrice)
        {
            CompleteSale(playerPrice);
            return;
        }

        float raiseGap = Mathf.Clamp01(
            (playerPrice - buyerPrice) / buyerPrice
        );

        float cost = (10f + 40f * raiseGap)
            * (1f + 0.5f * pLevel);

        cCus.currentPatience -= cost;

        if (cCus.currentPatience <= 0f)
        {
            cCus.currentPatience = 0f;
            isTrading = false;
            offerInput.interactable = false;
            dialogue.text = "That's too much. I'm leaving.";
            return;
        }

        cCus.currentBuyingPrice = nextBuyerPrice;
        UpdateNowPrice();

        ShowBuyerOffer("How about ", "?");
    }

    void CompleteSale(float price)
    {
        if (!inventoryManager.items.Remove(cCus.item))
        {
            dialogue.text = "That item is removed from inventory.";
            return;
        }

        money += price;
        dealPrice = price;
        isTrading = false;
        offerInput.interactable = false;

        inventoryManager.CloseItem();
        inventoryManager.UpdateSlots();
        UpdateMoneyUI();

        dialogue.text = "Deal! I'll take it for "
            + "<color=#2196F3><u>$" + price.ToString("F0")
            + "</u></color>.";
    }



    public void NoDeal()
    {
        //if (isTrading == false)
        //{
        //    return;
        //}

        isTrading = false;
        //offerInput.interactable = false;
        generateUI.GenerateCustomer();

        //dialogueText.text = "No deal.";
    }

    public void UpdateMoneyUI()
    {
        moneyText.text = money.ToString("F0");
    }
}