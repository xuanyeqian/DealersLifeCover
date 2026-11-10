using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GenerateUI : MonoBehaviour
{
    public CustomerGenerator customerGenerator;
    public Image cusImage;
    public Image nextCusImage;
    public Image secondNextCusImage;
    public Image itemImage;
    public TMP_Text category;
    public TMP_Text rarity;
    public TMP_Text condition;
    public TMP_Text estiPrice;
    public NegotiationManager negotiationManager;
    public Sprite cashImage;

    void Start()
    {
        GenerateCustomer();
    }

    public void GenerateCustomer()
    {
        customerGenerator.GenerateCustomer();

        if (customerGenerator.generatedCus == null)
        {
            return;
        }

        negotiationManager.StartNegotiation(customerGenerator.generatedCus);

        UpdateUI();
    }

    public void UpdateUI()
    {
        CustomerData customer = customerGenerator.generatedCus;

        if (customer == null || customer.item == null)
        {
            return;
        }

        ItemData item = customer.item;

        cusImage.sprite = customer.cusImage;
        cusImage.enabled = customer.cusImage != null;
        itemImage.sprite = customer.isBuyer ? cashImage : item.itemImage;
        itemImage.enabled = itemImage.sprite != null;

        nextCusImage.sprite = customerGenerator.nextCus.cusImage;
        nextCusImage.enabled = nextCusImage.sprite != null;

        secondNextCusImage.sprite =
            customerGenerator.secondNextCus.cusImage;
        secondNextCusImage.enabled = secondNextCusImage.sprite != null;




        category.text = "Category: " + item.category;
        rarity.text = "Rarity: " + item.rarity;

        condition.text = "Condition: " + item.GetConditionText();

        estiPrice.text = "Estimate: $"
            + item.playerEsti.ToString("F0");
    }
}