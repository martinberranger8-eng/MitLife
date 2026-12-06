namespace CandyBusiness.NativeAds
{
	[NullableContext(1)]
	[Nullable(0)]
	public class NativeAdsController : MonoBehaviour // TypeDefIndex: 9255
	{
		// Fields
		public const string ForcePeriodicInterstitialAdsKey = "NativeAds_ForcePeriodicInterstitialAds";
		private const string LastProviderPlayerPrefsKey = "NativeAdsController_LastProvider";
		private const float ConfidenceStartupTimeoutSeconds = 30;
		private static readonly List<string> _filterLists; // 0x0
		[CompilerGenerated]
		private static NativeAdsController <Instance>k__BackingField; // 0x8
		private static bool _listSwitchIsOn; // 0x10
		private static bool _retryLoad; // 0x11
		private static int _itemsFirstRow; // 0x14
		private static int _listMinItems; // 0x18
		private static int _listEveryNItems; // 0x1C
		private static int _listRowHeight; // 0x20
		private static int _minutesForAds; // 0x24
		private static int _listCooldownTime; // 0x28
		private static int _listProbabilityToShow; // 0x2C
		private static bool _configApplied; // 0x30
		private static bool _runtimeInitialized; // 0x31
		private static bool _adReady; // 0x32
		private static bool _statusIsActive; // 0x33
		private static bool _statusIsDisplaying; // 0x34
		private static bool _providerRuntimeStartedOnce; // 0x35
		private static string _configuredAdType; // 0x38
		private static int _configuredRowHeight; // 0x40
		private static NativeAdsProvider _configuredProvider; // 0x44
		private static string _adType; // 0x48
		private static NativeAdsDataSO _currentAdType; // 0x50
		private static NativeAdsProvider _nativeAdsProvider; // 0x58
		private static bool _coolDownActive; // 0x5C
		private static readonly List<INativeAd> InGameAd; // 0x60
		private static readonly List<INativeAd> AssignedItems; // 0x68
		private static readonly Dictionary<GameObject, List<INativeAd>> AssignedAdsByHost; // 0x70
		private INativeAdsProviderRuntime _providerRuntime; // 0x20
		private IReadOnlyList<string> _configuredAdUnits; // 0x28
		private bool _configurationReady; // 0x30
		private Coroutine _confidenceWait; // 0x38

		// Properties
		private static string AdTypePlayerPrefKey { get; }
		public static NativeAdsController Instance { get; set; }

		// Methods

		// RVA: 0x4ACC280 Offset: 0x4ACC280 VA: 0x4ACC280
		private static string get_AdTypePlayerPrefKey() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4ACC340 Offset: 0x4ACC340 VA: 0x4ACC340
		public static NativeAdsController get_Instance() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4ACC3BC Offset: 0x4ACC3BC VA: 0x4ACC3BC
		private static void set_Instance(NativeAdsController value) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACC448 Offset: 0x4ACC448 VA: 0x4ACC448
		public static NativeAdsController Create() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACC628 Offset: 0x4ACC628 VA: 0x4ACC628
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACC84C Offset: 0x4ACC84C VA: 0x4ACC84C
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACCAF8 Offset: 0x4ACCAF8 VA: 0x4ACCAF8
		private static void ResetSessionState() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACC7E0 Offset: 0x4ACC7E0 VA: 0x4ACC7E0
		private IEnumerator WaitForConfidence() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACCDD8 Offset: 0x4ACCDD8 VA: 0x4ACCDD8
		private void OnConfidenceResolutionCompleted(bool succeeded) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACD1F8 Offset: 0x4ACD1F8 VA: 0x4ACD1F8
		private void OnImmersiveUpdated(bool adUnitsChanged) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACD540 Offset: 0x4ACD540 VA: 0x4ACD540
		private static void ResolveConfiguredProvider(NativeAdsProvider confidenceProvider) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACD620 Offset: 0x4ACD620 VA: 0x4ACD620
		private void StartProviderRuntime() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACD8F4 Offset: 0x4ACD8F4 VA: 0x4ACD8F4
		private void RestartProviderRuntime() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACDE38 Offset: 0x4ACDE38 VA: 0x4ACDE38
		private static void ApplyAdType(INativeAdsProviderRuntime nativeAdsProvider, string newAdType) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACE6D4 Offset: 0x4ACE6D4 VA: 0x4ACE6D4
		private static string GetProviderResourceKey(NativeAdsProvider provider) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACE740 Offset: 0x4ACE740 VA: 0x4ACE740
		private void HandleNativeAdLoaded(INativeAd nativeAd) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACE884 Offset: 0x4ACE884 VA: 0x4ACE884
		private static void RepopulateEmptyLiveAdTiles() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACB484 Offset: 0x4ACB484 VA: 0x4ACB484
		public static void SetParentAndShow(GameObject parent) { throw new System.NotImplementedException(); }


		[Conditional("CW_DEBUG")]
		// RVA: 0x4ACECC8 Offset: 0x4ACECC8 VA: 0x4ACECC8
		private static void LogAttachedAdRenderState(GameObject parent, float appliedScale) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACF09C Offset: 0x4ACF09C VA: 0x4ACF09C
		public static void PrepareList() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACBEB8 Offset: 0x4ACBEB8 VA: 0x4ACBEB8
		public static void ReleaseAdsFor(GameObject host) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACF320 Offset: 0x4ACF320 VA: 0x4ACF320
		public static ArrayList ProcessArrayList(List data) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACF944 Offset: 0x4ACF944 VA: 0x4ACF944
		private static bool IsFilterList(string title) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACFB00 Offset: 0x4ACFB00 VA: 0x4ACFB00
		public static void ResetList(UIList list) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACEA70 Offset: 0x4ACEA70 VA: 0x4ACEA70
		private static bool IsActive() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACE074 Offset: 0x4ACE074 VA: 0x4ACE074
		private static void UpdateDisplayingStatus(string source) { throw new System.NotImplementedException(); }


		// RVA: 0x4ACFC6C Offset: 0x4ACFC6C VA: 0x4ACFC6C
		private static bool IsProviderSupportedAtRuntime() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACFF14 Offset: 0x4ACFF14 VA: 0x4ACFF14
		public static void SetCoolDown() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACFFE0 Offset: 0x4ACFFE0 VA: 0x4ACFFE0
		private void MonoSetCoolDown() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD010C Offset: 0x4AD010C VA: 0x4AD010C
		private void CoolDownEnd() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACFA4C Offset: 0x4ACFA4C VA: 0x4ACFA4C
		private static bool ExperiencedEnoughForImmersiveAds() { throw new System.NotImplementedException(); }


		// RVA: 0x4ACEB64 Offset: 0x4ACEB64 VA: 0x4ACEB64
		private static int GetRequiredPooledAdsPerRow() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD0188 Offset: 0x4AD0188 VA: 0x4AD0188
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD0274 Offset: 0x4AD0274 VA: 0x4AD0274
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ACE12C Offset: 0x4ACE12C VA: 0x4ACE12C
		internal static void <ApplyAdType>g__ResolveAdType|49_0(ref string input, ref NativeAdsController.<>c__DisplayClass49_0 ) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ACE494 Offset: 0x4ACE494 VA: 0x4ACE494
		internal static void <ApplyAdType>g__SyncRowHeightWithCurrentAdType|49_1() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ACE2D8 Offset: 0x4ACE2D8 VA: 0x4ACE2D8
		internal static NativeAdsDataSO <ApplyAdType>g__GetAdType|49_2(NativeAdsProvider provider, string adType, string defaultAdType) { throw new System.NotImplementedException(); }
	}

}
