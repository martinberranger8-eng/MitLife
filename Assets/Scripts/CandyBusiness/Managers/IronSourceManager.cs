namespace CandyBusiness.Managers
{
	public class IronSourceManager : MonoBehaviour // TypeDefIndex: 9299
	{
		// Fields
		public const string IS_BANNER_AD_UNIT_ID = "r36muxszo80kn929";
		public const string IS_INTERSTITIAL_AD_UNIT_ID = "axjao6i0yfy19grh";
		public const string IS_REWARDED_AD_UNIT_ID = "uevzp1sybp7s60fu";
		public static string IS_ANDROID_APP_KEY; // 0x0
		public static string IS_IOS_APP_KEY; // 0x8
		public static string IS_QUALITY_APP_KEY; // 0x10
		private static bool _hasCalledInit; // 0x18
		private static bool _isLevelPlayInitialized; // 0x19
		private static bool _adsInitializationComplete; // 0x1A
		private LevelPlayInterstitialAd _interstitialAd; // 0x20
		private LevelPlayRewardedAd _rewardedAd; // 0x28
		private LevelPlayBannerAd _bannerAd; // 0x30
		private bool _pendingInterstitialShow; // 0x38
		private bool _isInterstitialClosing; // 0x39
		private bool _pendingRewardedShow; // 0x3A
		private string _pendingRewardedPlacement; // 0x40
		private bool _isBannerToggling; // 0x48
		public static IronSourceManager Inst; // 0x20
		private float _delaySeconds; // 0x4C
		[CompilerGenerated]
		private Action OnBannerAdClicked; // 0x50

		// Methods

		[CompilerGenerated]
		// RVA: 0x4ADD34C Offset: 0x4ADD34C VA: 0x4ADD34C
		public void add_OnBannerAdClicked(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADD3F0 Offset: 0x4ADD3F0 VA: 0x4ADD3F0
		public void remove_OnBannerAdClicked(Action value) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD494 Offset: 0x4ADD494 VA: 0x4ADD494
		private void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD4EC Offset: 0x4ADD4EC VA: 0x4ADD4EC
		private void Start() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD59C Offset: 0x4ADD59C VA: 0x4ADD59C
		private void OnAccessibilityModeChanged(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD718 Offset: 0x4ADD718 VA: 0x4ADD718
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD978 Offset: 0x4ADD978 VA: 0x4ADD978
		public void StartAdManager() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDA58 Offset: 0x4ADDA58 VA: 0x4ADDA58
		private void AddLevelPlayEventListeners() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD820 Offset: 0x4ADD820 VA: 0x4ADD820
		private void RemoveLevelPlayEventListeners() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDBB0 Offset: 0x4ADDBB0 VA: 0x4ADDBB0
		private void LoadInterstitialAd() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDCA0 Offset: 0x4ADDCA0 VA: 0x4ADDCA0
		private void LoadRewardedAd() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDC28 Offset: 0x4ADDC28 VA: 0x4ADDC28
		private bool ShouldBlockAdRequests() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDD18 Offset: 0x4ADDD18 VA: 0x4ADDD18
		private static extern void WebKitPreWarm() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD9EC Offset: 0x4ADD9EC VA: 0x4ADD9EC
		private IEnumerator InitializeLevelPlay() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDD48 Offset: 0x4ADDD48 VA: 0x4ADDD48
		private void TryInitAdQuality() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDE78 Offset: 0x4ADDE78 VA: 0x4ADDE78
		private void OnLevelPlayInitFailed(LevelPlayInitError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDF04 Offset: 0x4ADDF04 VA: 0x4ADDF04
		private void OnLevelPlayInitSuccess(LevelPlayConfiguration configuration) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADDFC4 Offset: 0x4ADDFC4 VA: 0x4ADDFC4
		private IEnumerator StaggerInitializeAds() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADE05C Offset: 0x4ADE05C VA: 0x4ADE05C
		private void InitializeInterstitialAds() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADE2DC Offset: 0x4ADE2DC VA: 0x4ADE2DC
		private void InitializeRewardedAds() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADE5B8 Offset: 0x4ADE5B8 VA: 0x4ADE5B8
		private void InitializeBannerAds() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADE998 Offset: 0x4ADE998 VA: 0x4ADE998
		private void PreloadBannerAd() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEA9C Offset: 0x4ADEA9C VA: 0x4ADEA9C
		public bool InterstitialAdAvailable() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEAE0 Offset: 0x4ADEAE0 VA: 0x4ADEAE0
		public bool RewardedAdAvailable() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEB24 Offset: 0x4ADEB24 VA: 0x4ADEB24
		public void ShowInterstitialAd() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEBDC Offset: 0x4ADEBDC VA: 0x4ADEBDC
		public void ExpireRequiredRewardedAttempt(GenesisRequiredRewardAttempt attempt) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADECC0 Offset: 0x4ADECC0 VA: 0x4ADECC0
		public void ExpireRequiredRewardedAttemptAfterClose(GenesisRequiredRewardAttempt attempt) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADED38 Offset: 0x4ADED38 VA: 0x4ADED38
		private IEnumerator ExpireRequiredRewardedAttemptAfterCloseDelay(GenesisRequiredRewardAttempt attempt) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEC54 Offset: 0x4ADEC54 VA: 0x4ADEC54
		private IEnumerator ExpireRequiredRewardedAttemptAfterDelay(GenesisRequiredRewardAttempt attempt) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEDFC Offset: 0x4ADEDFC VA: 0x4ADEDFC
		public void StartRewardedAd(int origin, Action callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEE9C Offset: 0x4ADEE9C VA: 0x4ADEE9C
		public void StartRewardedAd(string origin, Action callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADD5AC Offset: 0x4ADD5AC VA: 0x4ADD5AC
		public void ToggleBannerVisibility(bool isVisible) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADEFC4 Offset: 0x4ADEFC4 VA: 0x4ADEFC4
		public void InterstitialAdLoadedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF024 Offset: 0x4ADF024 VA: 0x4ADF024
		public void InterstitialAdLoadFailedEvent(LevelPlayAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF02C Offset: 0x4ADF02C VA: 0x4ADF02C
		public void InterstitialAdDisplayedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF078 Offset: 0x4ADF078 VA: 0x4ADF078
		public void InterstitialAdShowFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF148 Offset: 0x4ADF148 VA: 0x4ADF148
		public void InterstitialAdClickedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF14C Offset: 0x4ADF14C VA: 0x4ADF14C
		public void InterstitialAdClosedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF254 Offset: 0x4ADF254 VA: 0x4ADF254
		public void RewardedVideoOnAdAvailable(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF258 Offset: 0x4ADF258 VA: 0x4ADF258
		public void RewardedVideoOnAdLoadFailedEvent(LevelPlayAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF330 Offset: 0x4ADF330 VA: 0x4ADF330
		public void RewardedVideoOnAdLoadedEvent(LevelPlayAdInfo info) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF368 Offset: 0x4ADF368 VA: 0x4ADF368
		public void RewardedVideoAdOpenedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF36C Offset: 0x4ADF36C VA: 0x4ADF36C
		public void RewardedVideoAdClosedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF390 Offset: 0x4ADF390 VA: 0x4ADF390
		public void RewardedVideoAdRewardedEvent(LevelPlayAdInfo adInfo, LevelPlayReward reward) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF414 Offset: 0x4ADF414 VA: 0x4ADF414
		public void RewardedVideoAdShowFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF480 Offset: 0x4ADF480 VA: 0x4ADF480
		public void RewardedVideoAdClickedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF484 Offset: 0x4ADF484 VA: 0x4ADF484
		public void BannerAdLoadedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF564 Offset: 0x4ADF564 VA: 0x4ADF564
		public void BannerAdLoadFailedEvent(LevelPlayAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF568 Offset: 0x4ADF568 VA: 0x4ADF568
		public void BannerAdClickedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF5E8 Offset: 0x4ADF5E8 VA: 0x4ADF5E8
		public void BannerAdLeftApplicationEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF628 Offset: 0x4ADF628 VA: 0x4ADF628
		public void BannerAdDisplayedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF62C Offset: 0x4ADF62C VA: 0x4ADF62C
		public void BannerAdDisplayFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF630 Offset: 0x4ADF630 VA: 0x4ADF630
		public void BannerAdExpandedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF634 Offset: 0x4ADF634 VA: 0x4ADF634
		public void BannerAdCollapsedEvent(LevelPlayAdInfo adInfo) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF5A8 Offset: 0x4ADF5A8 VA: 0x4ADF5A8
		private void HandleBannerAdClick() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF638 Offset: 0x4ADF638 VA: 0x4ADF638
		private void ImpressionSuccessEvent(LevelPlayImpressionData impressionData) { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		// RVA: 0x4ADFE18 Offset: 0x4ADFE18 VA: 0x4ADFE18
		private static void LogLevelPlayLoadFailed(string callbackName, string adUnitId, LevelPlayAdError error) { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		// RVA: 0x4ADFE1C Offset: 0x4ADFE1C VA: 0x4ADFE1C
		public static void Log(string message) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADFEC0 Offset: 0x4ADFEC0 VA: 0x4ADFEC0
		private static string FormatLevelPlayAdError(LevelPlayAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADF2C4 Offset: 0x4ADF2C4 VA: 0x4ADF2C4
		private void ReloadRewardedVideo() { throw new System.NotImplementedException(); }

		// RVA: 0x4AE0030 Offset: 0x4AE0030 VA: 0x4AE0030
		private void ReloadRewardedVideoDelay() { throw new System.NotImplementedException(); }

		// RVA: 0x4AE00A8 Offset: 0x4AE00A8 VA: 0x4AE00A8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
