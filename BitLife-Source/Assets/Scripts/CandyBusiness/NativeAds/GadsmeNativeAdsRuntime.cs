namespace CandyBusiness.NativeAds
{
	public sealed class GadsmeNativeAdsRuntime : INativeAdsProviderRuntime // TypeDefIndex: 9267
	{
		// Fields
		private static readonly string[] _adTypes; // 0x0
		private readonly List<GadsmeNativeAdsLoader> _loaders; // 0x10
		private readonly List<ValueTuple<GadsmeNativeAdsLoader, GadsmeNativeRequest>> _watchTargets; // 0x18
		private bool _watchdogStarted; // 0x20
		private bool _isShutdown; // 0x21
		private readonly GadsmeImpressionReporter _impressionReporter; // 0x28
		private static int _activeImpressionListenerCount; // 0x8
		private static bool _gadsmeSdkInitialized; // 0xC
		private bool _isImpressionSubscribed; // 0x30
		private string _adType; // 0x38
		private static int _mainThreadId; // 0x10
		private const float StuckRowWatchdogSeconds = 45;
		private const float StuckRowRecoveryPollSeconds = 5;

		// Properties
		public NativeAdsProvider Provider { get; }
		public string[] AdTypes { get; }
		public string DefaultAdType { get; }

		// Methods

		// RVA: 0x4AD4848 Offset: 0x4AD4848 VA: 0x4AD4848 Slot: 4
		public NativeAdsProvider get_Provider() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD4850 Offset: 0x4AD4850 VA: 0x4AD4850 Slot: 5
		public string[] get_AdTypes() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD48CC Offset: 0x4AD48CC VA: 0x4AD48CC Slot: 6
		public string get_DefaultAdType() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD4910 Offset: 0x4AD4910 VA: 0x4AD4910 Slot: 7
		public bool IsSupportedAtRuntime() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD4978 Offset: 0x4AD4978 VA: 0x4AD4978 Slot: 8
		public void Initialize(MonoBehaviour host, Action<INativeAd> onNativeAdLoaded, bool retryLoad, NativeAdsDataSO data) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD4BE0 Offset: 0x4AD4BE0 VA: 0x4AD4BE0
		private static void InitializeSdk() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD4E08 Offset: 0x4AD4E08 VA: 0x4AD4E08
		private void SubscribeToImpressionEvent() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD5004 Offset: 0x4AD5004 VA: 0x4AD5004
		private void UnsubscribeFromImpressionEvent() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD51CC Offset: 0x4AD51CC VA: 0x4AD51CC
		private void HandleAdRequestEvent(GadsmeAdRequestData requestData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD51D0 Offset: 0x4AD51D0 VA: 0x4AD51D0
		private void HandleImpressionEvent(GadsmeImpressionData impressionData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD4F7C Offset: 0x4AD4F7C VA: 0x4AD4F7C
		private IEnumerator InitializePlacements(MonoBehaviour host, Action<INativeAd> onNativeAdLoaded, bool retryLoad, NativeAdsDataSO data) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD5214 Offset: 0x4AD5214 VA: 0x4AD5214 Slot: 10
		public void StartStuckWatchdog(MonoBehaviour host) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD531C Offset: 0x4AD531C VA: 0x4AD531C
		private IEnumerator SuperviseLoaders(MonoBehaviour host) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD53B8 Offset: 0x4AD53B8 VA: 0x4AD53B8
		private IEnumerator WatchForStuckRow(GadsmeNativeAdsLoader loader, GadsmeNativeRequest rowRequest) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD5454 Offset: 0x4AD5454 VA: 0x4AD5454
		public void DisposeLoadedRows() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD55FC Offset: 0x4AD55FC VA: 0x4AD55FC Slot: 9
		public void Shutdown() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD0A8C Offset: 0x4AD0A8C VA: 0x4AD0A8C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD5694 Offset: 0x4AD5694 VA: 0x4AD5694
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
