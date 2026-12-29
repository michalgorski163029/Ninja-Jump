using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public class BannerAds : MonoBehaviour
{
    private static bool initialized = false;

    private BannerView bannerView;
    private bool destroyed = false;
    private bool initializationStarted = false;

    private readonly ConcurrentQueue<Action> actions =
        new ConcurrentQueue<Action>();

    [SerializeField] private bool testMode = true;
    [SerializeField] private string umpTestDeviceId = "";

    private const string realBannerId =
        "ca-app-pub-3148938774017782/8971774203";

    private const string testBannerId =
        "ca-app-pub-3940256099942544/6300978111";

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Debug.LogWarning("UMP: BannerAds START");

        MobileAds.RaiseAdEventsOnUnityMainThread = false;

        ConsentRequestParameters parameters =
            new ConsentRequestParameters();

        if (testMode && !string.IsNullOrWhiteSpace(umpTestDeviceId))
        {
            parameters.ConsentDebugSettings =
                new ConsentDebugSettings
                {
                    DebugGeography = DebugGeography.EEA,
                    TestDeviceHashedIds = new List<string>
                    {
                        umpTestDeviceId.Trim()
                    }
                };
        }

        Debug.LogWarning("UMP: Requesting consent information");

        ConsentInformation.Update(parameters, error =>
        {
            Debug.LogWarning("UMP: Update callback received");

            actions.Enqueue(() =>
            {
                if (destroyed)
                    return;

                if (error != null)
                {
                    Debug.LogWarning("UMP: Update error: " +
                        error.Message);

                    InitializeAds();
                    return;
                }

                Debug.LogWarning("UMP: Update successful");

                Debug.LogWarning("UMP: Privacy status = " +
                    ConsentInformation.PrivacyOptionsRequirementStatus);

                Debug.LogWarning("UMP: Consent status = " +
                    ConsentInformation.ConsentStatus);

                ConsentForm.LoadAndShowConsentFormIfRequired(
                    formError =>
                    {
                        actions.Enqueue(() =>
                        {
                            if (destroyed)
                                return;

                            if (formError != null)
                            {
                                Debug.LogWarning("UMP: Form error: " +
                                    formError.Message);
                            }
                            else
                            {
                                Debug.LogWarning(
                                    "UMP: Consent form process completed");
                            }

                            Debug.LogWarning("UMP: Final privacy status = " +
                                ConsentInformation.PrivacyOptionsRequirementStatus);

                            InitializeAds();
                        });
                    });
            });
        });
#endif
    }

    private void InitializeAds()
    {
        if (destroyed || initializationStarted)
            return;

        if (PlayerPrefs.GetInt("AdsRemoved", 0) == 1)
        {
            Debug.LogWarning("UMP: Ads disabled by purchase");
            return;
        }

        if (!ConsentInformation.CanRequestAds())
        {
            Debug.LogWarning("UMP: Cannot request ads");
            return;
        }

        initializationStarted = true;

        if (initialized)
        {
            ShowBanner();
            return;
        }

        MobileAds.Initialize(status =>
        {
            actions.Enqueue(() =>
            {
                initialized = true;

                if (!destroyed)
                    ShowBanner();
            });
        });
    }

    private void ShowBanner()
    {
        if (destroyed || bannerView != null)
            return;

        if (PlayerPrefs.GetInt("AdsRemoved", 0) == 1)
            return;

        if (!ConsentInformation.CanRequestAds())
            return;

        string adId = testMode
            ? testBannerId
            : realBannerId;

        bannerView = new BannerView(
            adId,
            AdSize.Banner,
            AdPosition.Bottom
        );

        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("AdMob: Banner zaladowany!");
        };

        bannerView.OnBannerAdLoadFailed += error =>
        {
            Debug.LogError("AdMob: " + error);
        };

        bannerView.LoadAd(new AdRequest());
    }

    private void Update()
    {
        while (actions.TryDequeue(out Action action))
        {
            action.Invoke();
        }

        if (PlayerPrefs.GetInt("AdsRemoved", 0) == 1)
            RemoveBanner();
    }

    private void RemoveBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    private void OnDestroy()
    {
        destroyed = true;
        RemoveBanner();
    }
}