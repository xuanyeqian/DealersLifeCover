using UnityEngine;
using System.Collections.Generic;

public class CustomerGenerator : MonoBehaviour
{
    public List<CustomerData> cusList = new List<CustomerData>();
    public ItemGenerator itemGenerator;
    public ValuationSystem valuationSystem;

    public CustomerData generatedCus;
    public CustomerData nextCus;
    public CustomerData secondNextCus;


    private bool queueInitialized;



    public InventoryManager inventoryManager;
    [Range(0f, 1f)]
    public float sellerOrBuyer = 0.5f;


    public void GenerateCustomer()
    {
        if (!queueInitialized)
        {
            generatedCus = CreateCustomer();
            nextCus = CreateCustomer();
            secondNextCus = CreateCustomer();

            queueInitialized = true;
        }
        else
        {
            generatedCus = nextCus;
            nextCus = secondNextCus;
            secondNextCus = CreateCustomer();
        }

        LoadCurrentCus();
    }

    CustomerData CreateCustomer()
    {
        int index = Random.Range(0, cusList.Count);
        CustomerData selectedCustomer = cusList[index];

        CustomerData customer = new CustomerData();
        //customer.cusName = selectedCus.cusName;
        customer.cusImage = selectedCustomer.cusImage;
        customer.greed = Random.Range(0f, 1f);
        customer.professionalism = Random.Range(0f, 1f);
        customer.isBuyer = Random.value < sellerOrBuyer;

        return customer;
    }

    void LoadCurrentCus()
    {
        CustomerData customer = generatedCus;

        if (customer.isBuyer && inventoryManager != null
            && inventoryManager.items.Count > 0)
        {
            int index = Random.Range(0, inventoryManager.items.Count);
            customer.item = inventoryManager.items[index];
            valuationSystem.CalculateBuyerPrices(customer);
            return;
        }

        customer.isBuyer = false;
        itemGenerator.GenerateItem();
        customer.item = itemGenerator.generatedItem;
        valuationSystem.CalculateValues(customer);
    }
}