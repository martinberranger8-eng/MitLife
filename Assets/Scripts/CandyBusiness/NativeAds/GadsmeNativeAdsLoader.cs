namespace CandyBusiness.NativeAds
{
	public sealed class GadsmeNativeAdsLoader : IDisposable // TypeDefIndex: 9263
	{
		// Fields
		private readonly Action<INativeAd> _onLoadComplete; // 0x10
		private readonly bool _retryLoad; // 0x18
		private readonly GameObject _rowRoot; // 0x20
		private readonly HashSet<GadsmePlacement> _trackedPlacements; // 0x28
		private readonly HashSet<GadsmePlacement> _pendingPlacements; // 0x30
		private int _progressTimerValue; // 0x38
		private int _retryAttempt; // 0x3C
		private bool _isPublished; // 0x40
		private string _rowPrefabPath; // 0x48
		[CompilerGenerated]
		private bool <HasReceivedSdkCallback>k__BackingField; // 0x50
		[CompilerGenerated]
		private static string <LastLoadedPlacementName>k__BackingField; // 0x0
		private static readonly HashSet<string> LivePlacementNames; // 0x8
		private readonly List<string> _livePlacementNames; // 0x58
		private bool _isDisposed; // 0x60
		private float _retryDueAtRealtime; // 0x64
		private bool _failureHandledThisAttempt; // 0x68

		// Properties
		public bool IsPublished { get; }
		public bool HasReceivedSdkCallback { get; set; }
		internal static string LastLoadedPlacementName { get; set; }
		public bool IsRetryDue { get; }

		// Methods

		// RVA: 0x4AD2560 Offset: 0x4AD2560 VA: 0x4AD2560
		public bool get_IsPublished() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AD2568 Offset: 0x4AD2568 VA: 0x4AD2568
		public bool get_HasReceivedSdkCallback() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AD2570 Offset: 0x4AD2570 VA: 0x4AD2570
		private void set_HasReceivedSdkCallback(bool value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AD2578 Offset: 0x4AD2578 VA: 0x4AD2578
		internal static string get_LastLoadedPlacementName() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AD25F4 Offset: 0x4AD25F4 VA: 0x4AD25F4
		private static void set_LastLoadedPlacementName(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD134C Offset: 0x4AD134C VA: 0x4AD134C
		internal static string GetImpressionPlacementNameOrNull() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD2680 Offset: 0x4AD2680 VA: 0x4AD2680
		internal static void ResetImpressionAttributionState() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD2774 Offset: 0x4AD2774 VA: 0x4AD2774
		public bool get_IsRetryDue() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD27D4 Offset: 0x4AD27D4 VA: 0x4AD27D4
		public void .ctor(Action<INativeAd> onLoadComplete, GadsmeNativeRequest rowRequest, bool retryLoad, bool debugFail = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD3344 Offset: 0x4AD3344 VA: 0x4AD3344 Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD36B0 Offset: 0x4AD36B0 VA: 0x4AD36B0
		public void Destroy() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD38E0 Offset: 0x4AD38E0 VA: 0x4AD38E0
		private bool IsTrackedPlacement(GadsmePlacement placement) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD39B0 Offset: 0x4AD39B0 VA: 0x4AD39B0
		private void HandlePlacementLoaded(GadsmePlacement placement) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD4158 Offset: 0x4AD4158 VA: 0x4AD4158
		private void HandlePlacementClicked(GadsmePlacement placement) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD42C0 Offset: 0x4AD42C0 VA: 0x4AD42C0
		private void HandlePlacementFailed(GadsmePlacement placement) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD43B8 Offset: 0x4AD43B8 VA: 0x4AD43B8
		private void HandlePlacementNoAd(GadsmePlacement placement) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD44B0 Offset: 0x4AD44B0 VA: 0x4AD44B0
		private void HandleAdContentFailed(GadsmeAdContentInfo failedContent) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD379C Offset: 0x4AD379C VA: 0x4AD379C
		private void HandleTrackedFailure() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD44B4 Offset: 0x4AD44B4 VA: 0x4AD44B4
		public void RetryNow() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD4050 Offset: 0x4AD4050 VA: 0x4AD4050
		private string GetPlacementName(GadsmePlacement placement) { throw new System.NotImplementedException(); }

		// RVA: 0x4AD40B0 Offset: 0x4AD40B0 VA: 0x4AD40B0
		private IEnumerable<string> GetTrackedPlacementNames() { throw new System.NotImplementedException(); }

		// RVA: 0x4AD47B8 Offset: 0x4AD47B8 VA: 0x4AD47B8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
