
using UnityEngine;

public class SkinManager : MonoBehaviour
{
    public GameObject skinsPanel;

    private RemoveAdsIAP iap;

    void Start()
    {
        skinsPanel.SetActive(false);

        iap = FindFirstObjectByType<RemoveAdsIAP>();
    }

    public void OpenSkins()
    {
        skinsPanel.SetActive(true);
    }

    public void CloseSkins()
    {
        skinsPanel.SetActive(false);
    }

    public void SelectClassic()
    {
        PlayerPrefs.SetInt("SelectedSkin", 0);
        PlayerPrefs.Save();

        Debug.Log("Wybrano Classic Ninja");

        CloseSkins();
    }

    public void SelectMini()
    {
        if (PlayerPrefs.GetInt("MiniNinjaOwned", 0) == 1)
        {
            PlayerPrefs.SetInt("SelectedSkin", 1);
            PlayerPrefs.Save();

            Debug.Log("Wybrano Mini Ninja");

            CloseSkins();
        }
        else
        {
            if (iap != null)
            {
                iap.BuyMiniNinja();
            }
            else
            {
                Debug.LogError("Brak RemoveAdsIAP!");
            }
        }
    }
}
