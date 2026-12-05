namespace CandyBusiness.NativeAds
{
	public sealed class GoogleImmersiveNativeAdsRuntime : INativeAdsProviderRuntime // TypeDefIndex: 9285
	{
		// Fields
		private static readonly string[] _adTypes; // 0x0
		private readonly List<GoogleImmersiveNativeAdsLoader> _loaders; // 0x10
		private readonly IReadOnlyList<string> _adUnits; // 0x18
		private const float StuckAdUnitWatchdogSeconds = 45;
		private const float StuckWatchdogPollSeconds = 1;
		private bool _watchdogStarted; // 0x20
		private bool _isShutdown; // 0x21

		// Properties
		public NativeAdsProvider Provider { get; }
		public string[] AdTypes { get; }
		public string DefaultAdType { get; }

		// Methods

		// RVA: 0x4AD09A4 Offset: 0x4AD09A4 VA: 0x4AD09A4
		public void .ctor(IReadOnlyList<string> adUnits) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD93A4 Offset: 0x4AD93A4 VA: 0x4AD93A4 Slot: 4
		public NativeAdsProvider get_Provider() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD93AC Offset: 0x4AD93AC VA: 0x4AD93AC Slot: 5
		public string[] get_AdTypes() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD9428 Offset: 0x4AD9428 VA: 0x4AD9428 Slot: 6
		public string get_DefaultAdType() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD946C Offset: 0x4AD946C VA: 0x4AD946C Slot: 7
		public bool IsSupportedAtRuntime() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD9474 Offset: 0x4AD9474 VA: 0x4AD9474 Slot: 8
		public void Initialize(MonoBehaviour host, Action<INativeAd> onNativeAdLoaded, bool retryLoad, NativeAdsDataSO data) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD9690 Offset: 0x4AD9690 VA: 0x4AD9690
		private IEnumerator InitializeAdUnits(MonoBehaviour host, Action<INativeAd> onNativeAdLoaded, bool retryLoad, NativeAdsDataSO data) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD9744 Offset: 0x4AD9744 VA: 0x4AD9744 Slot: 10
		public void StartStuckWatchdog(MonoBehaviour host) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD984C Offset: 0x4AD984C VA: 0x4AD984C
		private IEnumerator SuperviseLoaders(MonoBehaviour host) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD98E8 Offset: 0x4AD98E8 VA: 0x4AD98E8
		private IEnumerator WatchForStuckAdUnit(GoogleImmersiveNativeAdsLoader loader) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD9984 Offset: 0x4AD9984 VA: 0x4AD9984
		private void HandleError() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD9A00 Offset: 0x4AD9A00 VA: 0x4AD9A00 Slot: 9
		public void Shutdown() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD9B70 Offset: 0x4AD9B70 VA: 0x4AD9B70
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
