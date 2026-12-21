
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;

public class RemoveAdsIAP : MonoBehaviour
{
    private const string RemoveAdsId = "remove_ads";
    private const string MiniNinjaId = "mini_ninja";

    private StoreController storeController;
    private bool storeReady;

    private async void Start()
    {
        storeController = UnityIAPServices.StoreController();

        storeController.OnProductsFetched += OnProductsFetched;
        storeController.OnPurchasesFetched += OnPurchasesFetched;
        storeController.OnPurchasePending += OnPurchasePending;
        storeController.OnPurchaseConfirmed += OnPurchaseConfirmed;

        try
        {
            await storeController.Connect();

            storeController.FetchProducts(
                new List<ProductDefinition>
                {
                    new ProductDefinition(
                        RemoveAdsId,
                        ProductType.NonConsumable),

                    new ProductDefinition(
                        MiniNinjaId,
                        ProductType.NonConsumable)
                });
        }
        catch (System.Exception e)
        {
            Debug.LogError("IAP error: " + e.Message);
        }
    }

    private void OnProductsFetched(List<Product> products)
    {
        storeController.FetchPurchases();
    }

    private void OnPurchasesFetched(Orders orders)
    {
        bool ownsAds = orders.ConfirmedOrders.Any(
            order => ContainsProduct(order, RemoveAdsId));

        bool ownsMini = orders.ConfirmedOrders.Any(
            order => ContainsProduct(order, MiniNinjaId));

        PlayerPrefs.SetInt("AdsRemoved", ownsAds ? 1 : 0);
        PlayerPrefs.SetInt("MiniNinjaOwned", ownsMini ? 1 : 0);

        if (!ownsMini)
        {
            PlayerPrefs.SetInt("SelectedSkin", 0);
        }

        PlayerPrefs.Save();

        storeReady = true;

        Debug.Log("IAP purchases restored!");
    }

    private void OnPurchasePending(PendingOrder order)
    {
        bool knownProduct =
            ContainsProduct(order, RemoveAdsId) ||
            ContainsProduct(order, MiniNinjaId);

        if (!knownProduct)
            return;

        // Przed publikacja dodaj walidacje zakupu.
        UnlockProducts(order);

        storeController.ConfirmPurchase(order);
    }

    private void OnPurchaseConfirmed(Order order)
    {
        if (order is ConfirmedOrder)
        {
            UnlockProducts(order);
        }
        else if (order is FailedOrder failedOrder)
        {
            Debug.LogError(
                "Purchase confirmation failed: " +
                failedOrder.FailureReason);
        }
    }

    private bool ContainsProduct(Order order, string productId)
    {
        return order.CartOrdered.Items().Any(
            item => item.Product.definition.id == productId);
    }

    private void UnlockProducts(Order order)
    {
        if (ContainsProduct(order, RemoveAdsId))
        {
            PlayerPrefs.SetInt("AdsRemoved", 1);

            Debug.Log("REMOVE ADS unlocked!");
        }

        if (ContainsProduct(order, MiniNinjaId))
        {
            PlayerPrefs.SetInt("MiniNinjaOwned", 1);

            Debug.Log("MINI NINJA unlocked!");
        }

        PlayerPrefs.Save();
    }

    public void BuyRemoveAds()
    {
        BuyProduct(RemoveAdsId, "AdsRemoved");
    }

    public void BuyMiniNinja()
    {
        BuyProduct(MiniNinjaId, "MiniNinjaOwned");
    }

    private void BuyProduct(string productId, string ownershipKey)
    {
        if (!storeReady)
        {
            Debug.LogWarning("Google Play not ready.");
            return;
        }

        if (PlayerPrefs.GetInt(ownershipKey, 0) == 1)
        {
            Debug.Log("Product already owned.");
            return;
        }

        var product = storeController.GetProducts()
            .FirstOrDefault(
                p => p.definition.id == productId);

        if (product != null && product.availableToPurchase)
        {
            storeController.PurchaseProduct(product);
        }
        else
        {
            Debug.LogWarning(
                "Product unavailable: " + productId);
        }
    }

    private void OnDestroy()
    {
        if (storeController == null)
            return;

        storeController.OnProductsFetched -= OnProductsFetched;
        storeController.OnPurchasesFetched -= OnPurchasesFetched;
        storeController.OnPurchasePending -= OnPurchasePending;
        storeController.OnPurchaseConfirmed -= OnPurchaseConfirmed;
    }
}
