
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using TMPro;

public class ShopPrices : MonoBehaviour
{
    public TextMeshProUGUI removeAdsText;
    public TextMeshProUGUI miniNinjaText;

    private StoreController storeController;

    void Start()
    {
        storeController = UnityIAPServices.StoreController();

        InvokeRepeating(nameof(UpdatePrices), 0.5f, 1f);
    }

    void UpdatePrices()
    {
        var products = storeController.GetProducts();

        var removeAds = products.FirstOrDefault(
            p => p.definition.id == "remove_ads");

        var miniNinja = products.FirstOrDefault(
            p => p.definition.id == "mini_ninja");

        if (removeAdsText != null)
        {
            if (PlayerPrefs.GetInt("AdsRemoved", 0) == 1)
            {
                removeAdsText.text = "ADS REMOVED";
            }
            else if (removeAds != null)
            {
                removeAdsText.text =
                    "REMOVE ADS - " +
                    removeAds.metadata.localizedPriceString;
            }
        }

        if (miniNinjaText != null)
        {
            if (PlayerPrefs.GetInt("MiniNinjaOwned", 0) == 1)
            {
                miniNinjaText.text = "SELECT";
            }
            else if (miniNinja != null)
            {
                miniNinjaText.text =
                    "BUY - " +
                    miniNinja.metadata.localizedPriceString;
            }
        }
    }
}
