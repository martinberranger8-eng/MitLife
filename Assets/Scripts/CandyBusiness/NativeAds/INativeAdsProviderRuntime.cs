namespace CandyBusiness.NativeAds
{
	public interface INativeAdsProviderRuntime // TypeDefIndex: 9247
	{
		// Properties
		public abstract NativeAdsProvider Provider { get; }
		public abstract string[] AdTypes { get; }
		public abstract string DefaultAdType { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract NativeAdsProvider get_Provider();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract string[] get_AdTypes();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract string get_DefaultAdType();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract bool IsSupportedAtRuntime();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract void Initialize(MonoBehaviour host, Action<INativeAd> onNativeAdLoaded, bool retryLoad, NativeAdsDataSO data);

		// RVA: -1 Offset: -1 Slot: 5
		public abstract void Shutdown();

		// RVA: -1 Offset: -1 Slot: 6
		public abstract void StartStuckWatchdog(MonoBehaviour host);
	}

}
