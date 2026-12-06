namespace CandyBusiness.NativeAds
{
	public class GoogleImmersiveNativeAdsLoader // TypeDefIndex: 9280
	{
		// Fields
		private readonly AdLoader _adLoader; // 0x10
		private readonly string _adUnit; // 0x18
		private readonly Action<INativeAd> _onLoadComplete; // 0x20
		private readonly bool _retryLoad; // 0x28
		private static bool _reportActiveForThisSession; // 0x0
		private int _progressTimerValue; // 0x2C
		private int _retryAttempt; // 0x30
		private int _retriesIssued; // 0x34
		private bool _isDisposed; // 0x38
		private float _retryDueAtRealtime; // 0x3C
		private bool _isLoaded; // 0x40
		[CompilerGenerated]
		private bool <HasReceivedCallback>k__BackingField; // 0x41

		// Properties
		public bool IsRetryDue { get; }
		public bool HasReceivedCallback { get; set; }
		public string AdUnit { get; }

		// Methods

		// RVA: 0x4AD7410 Offset: 0x4AD7410 VA: 0x4AD7410
		public bool get_IsRetryDue() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7470 Offset: 0x4AD7470 VA: 0x4AD7470
		public void RetryNow() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AD75B0 Offset: 0x4AD75B0 VA: 0x4AD75B0
		public bool get_HasReceivedCallback() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AD75B8 Offset: 0x4AD75B8 VA: 0x4AD75B8
		private void set_HasReceivedCallback(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD75C0 Offset: 0x4AD75C0 VA: 0x4AD75C0
		public string get_AdUnit() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD75C8 Offset: 0x4AD75C8 VA: 0x4AD75C8
		public void .ctor(NativeAdsDataSO nativeAdsDataSo, Action<INativeAd> onLoadComplete, Action onError, string adUnitId, bool retryLoad) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7530 Offset: 0x4AD7530 VA: 0x4AD7530
		private void RequestAd() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7980 Offset: 0x4AD7980 VA: 0x4AD7980
		public void Dispose() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7CFC Offset: 0x4AD7CFC VA: 0x4AD7CFC
		private static void DiscardLoadedAd(object sender, ImmersiveInGameDisplayAdEventArgs args) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7D00 Offset: 0x4AD7D00 VA: 0x4AD7D00
		private static void IgnoreLoadFailure(LoadAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7D04 Offset: 0x4AD7D04 VA: 0x4AD7D04
		private static void IgnoreAdEvent(object sender, EventArgs args) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7D08 Offset: 0x4AD7D08 VA: 0x4AD7D08
		private static void IgnorePaidEvent(AdValue value) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7D0C Offset: 0x4AD7D0C VA: 0x4AD7D0C
		private void HandleAdImpression(object sender, EventArgs e) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7E4C Offset: 0x4AD7E4C VA: 0x4AD7E4C
		private void HandleImmersiveInGameDisplayAdLoaded(object sender, ImmersiveInGameDisplayAdEventArgs args) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD7F44 Offset: 0x4AD7F44 VA: 0x4AD7F44
		private void HandleAdImpressionPaid(AdValue data) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD8034 Offset: 0x4AD8034 VA: 0x4AD8034
		private void HandleAdClick(object sender, EventArgs args) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD80D4 Offset: 0x4AD80D4 VA: 0x4AD80D4
		private void HandleAdLoadFailed(LoadAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD81CC Offset: 0x4AD81CC VA: 0x4AD81CC
		private void HandleAdLoadFailedOnMainThread(LoadAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD832C Offset: 0x4AD832C VA: 0x4AD832C
		private void LogAdError(LoadAdError error) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD88F0 Offset: 0x4AD88F0 VA: 0x4AD88F0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
