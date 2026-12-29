using UnityEngine;
using GoogleMobileAds.Ump.Api;

public class PrivacySettings : MonoBehaviour
{
    private bool opening = false;

    public void OpenPrivacySettings()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (opening)
            return;

        Debug.LogWarning("UMP: Privacy status = " +
            ConsentInformation.PrivacyOptionsRequirementStatus);

        if (ConsentInformation.PrivacyOptionsRequirementStatus
            != PrivacyOptionsRequirementStatus.Required)
        {
            Debug.LogWarning("UMP: Privacy form not required or not ready.");
            return;
        }

        opening = true;

        ConsentForm.ShowPrivacyOptionsForm(error =>
        {
            opening = false;

            if (error != null)
            {
                Debug.LogError("UMP: " + error.Message);
                return;
            }

            Debug.Log("UMP: Privacy settings updated.");
        });
#else
        Debug.Log("Privacy settings available on Android.");
#endif
    }
}