// using UnityEngine;


// using GoogleMobileAds;
// using GoogleMobileAds.Api;
// using GoogleMobileAds.Api.AdManager;

// public class AdsManager : MonoBehaviour
// {
//     public static AdsManager Instance; 
//     void Awake()
//     {
//         Instance=this;
//         DontDestroyOnLoad(this.gameObject);
//     }
//     void Start()
//     {
//         MobileAds.Initialize((InitializationStatus initStatus) =>
//         {
//             Debug.Log("Ads Initialised");
//             LoadAd();
//             LoadInterstitialAd();
//         });
//     }

// #region BannerAd


//     // These ad units are configured to always serve test ads.
// #if UNITY_ANDROID
//     private string _adUnitId = "ca-app-pub-3549000938470160/2147074778";
// #elif UNITY_IPHONE
//     private string _adUnitId = "ca-app-pub-3940256099942544/2934735716";
// #else
//     private string _adUnitId = "unused";
// #endif

//     BannerView _bannerView;

//     /// <summary>
//     /// Creates a 320x50 banner view at top of the screen.
//     /// </summary>
//     public void CreateBannerView()
//     {
//         Debug.Log("Creating banner view");

//         // If we already have a banner, destroy the old one.
//         if (_bannerView != null)
//         {
//             DestroyBannerView();
//         }

//         // Create a 320x50 banner at top of the screen
//         _bannerView = new BannerView(_adUnitId, AdSize.Banner, AdPosition.Bottom);
//     }
//     /// <summary>
//     /// Creates the banner view and loads a banner ad.
//     /// </summary>
//     public void LoadAd()
//     {
//         // create an instance of a banner view first.
//         if (_bannerView == null)
//         {
//             CreateBannerView();
//         }

//         // create our request used to load the ad.
//         var adRequest = new AdRequest();

//         // send the request to load the ad.
//         Debug.Log("Loading banner ad.");
//         _bannerView.LoadAd(adRequest);
//     }
//     /// <summary>
//     /// Destroys the banner view.
//     /// </summary>
//     public void DestroyBannerView()
//     {
//         if (_bannerView != null)
//         {
//             Debug.Log("Destroying banner view.");
//             _bannerView.Destroy();
//             _bannerView = null;
//         }
//     }
// #endregion
// #region InterstitialAd
// #if UNITY_ANDROID
//     private string _adUnitIdInter = "ca-app-pub-3549000938470160/9343342434";
// #elif UNITY_IPHONE
//     private string _adUnitIdInter = "ca-app-pub-3940256099942544/4411468910";
// #else
//     private string _adUnitIdInter = "unused";
// #endif

//     private InterstitialAd _interstitialAd;

//     /// <summary>
//     /// Loads the interstitial ad.
//     /// </summary>
//     public void LoadInterstitialAd()
//     {
//         // Clean up the old ad before loading a new one.
//         if (_interstitialAd != null)
//         {
//             _interstitialAd.Destroy();
//             _interstitialAd = null;
//         }

//         Debug.Log("Loading the interstitial ad.");

//         // create our request used to load the ad.
//         var adRequest = new AdRequest();

//         // send the request to load the ad.
//         InterstitialAd.Load(_adUnitIdInter, adRequest,
//             (InterstitialAd ad, LoadAdError error) =>
//             {
//                 // if error is not null, the load request failed.
//                 if (error != null || ad == null)
//                 {
//                     Debug.LogError("interstitial ad failed to load an ad " +
//                                    "with error : " + error);
//                     return;
//                 }

//                 Debug.Log("Interstitial ad loaded with response : "
//                           + ad.GetResponseInfo());

//                 _interstitialAd = ad;
//             });
//     }
//     /// <summary>
//     /// Shows the interstitial ad.
//     /// </summary>
//     public void ShowInterstitialAd()
//     {
//         if (_interstitialAd != null && _interstitialAd.CanShowAd())
//         {
//             Debug.Log("Showing interstitial ad.");
//             _interstitialAd.Show();
//         }
//         else
//         {
//             LoadInterstitialAd();
//             Debug.LogError("Interstitial ad is not ready yet.");
//         }
//     }
// #endregion
// }

