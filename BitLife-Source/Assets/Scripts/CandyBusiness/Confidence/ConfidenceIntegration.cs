namespace CandyBusiness.Confidence
{
	public static class ConfidenceIntegration // TypeDefIndex: 9352
	{
		// Fields
		private static ConfidenceSnapshot Snapshot; // 0x0
		private static ConfidenceFileAutoSaver FileSaver; // 0x8
		private static ConfidenceIntegration.ConfidenceInitState InitState; // 0x10
		private static CancellationTokenSource InitCts; // 0x18
		private static ConfidenceDependencySet Dependencies; // 0x20
		private static bool StartupGateCompleted; // 0x28
		private const int MaxResolveAttempts = 1;
		private const float ResolveTimeoutSeconds = 30;
		private const float InitialResolveRetrySeconds = 2;
		private const float MaxResolveRetrySeconds = 60;
		private const float DependencyRefreshIntervalSeconds = 1;
		private static ConfidenceRuntime Runtime; // 0x30
		[CompilerGenerated]
		private static string <CachePath>k__BackingField; // 0x38
		[CompilerGenerated]
		private static bool <IsCacheEncrypted>k__BackingField; // 0x40

		// Properties
		public static string CachePath { get; set; }
		public static bool IsCacheEncrypted { get; set; }

		// Methods

		// RVA: 0x4B156A4 Offset: 0x4B156A4 VA: 0x4B156A4
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B156F8 Offset: 0x4B156F8 VA: 0x4B156F8
		public static string get_CachePath() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B15774 Offset: 0x4B15774 VA: 0x4B15774
		private static void set_CachePath(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B15800 Offset: 0x4B15800 VA: 0x4B15800
		public static bool get_IsCacheEncrypted() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B1587C Offset: 0x4B1587C VA: 0x4B1587C
		private static void set_IsCacheEncrypted(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B15908 Offset: 0x4B15908 VA: 0x4B15908
		public static string SerializeSnapshot() { throw new System.NotImplementedException(); }


		// RVA: 0x4B15B78 Offset: 0x4B15B78 VA: 0x4B15B78
		public static string SerializeProperties() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod]
		// RVA: 0x4B15E2C Offset: 0x4B15E2C VA: 0x4B15E2C
		private static void Initialize() { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceIntegration.<GateThenResolveAsync>d__25))]
		// RVA: 0x4B16564 Offset: 0x4B16564 VA: 0x4B16564
		private static void GateThenResolveAsync() { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceIntegration.<WaitForAttributeDependenciesAsync>d__26))]
		// RVA: 0x4B165F0 Offset: 0x4B165F0 VA: 0x4B165F0
		private static Awaitable WaitForAttributeDependenciesAsync(ConfidenceDependencySet dependencies, CancellationToken token) { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceIntegration.<ResolveOnceAsync>d__27))]
		// RVA: 0x4B16690 Offset: 0x4B16690 VA: 0x4B16690
		private static Awaitable ResolveOnceAsync(CancellationToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1672C Offset: 0x4B1672C VA: 0x4B1672C
		public static void Release() { throw new System.NotImplementedException(); }


		// RVA: 0x4B16FF0 Offset: 0x4B16FF0 VA: 0x4B16FF0
		private static void HandleApplicationQuitting() { throw new System.NotImplementedException(); }


		// RVA: 0x4B17058 Offset: 0x4B17058 VA: 0x4B17058
		private static void RefreshFromTick() { throw new System.NotImplementedException(); }


		// RVA: 0x4B17294 Offset: 0x4B17294 VA: 0x4B17294
		private static void OnAppsFlyerValidationProcess(Product product) { throw new System.NotImplementedException(); }


		// RVA: 0x4B17304 Offset: 0x4B17304 VA: 0x4B17304
		private static void OnAccountServerControllerLoginSuccess() { throw new System.NotImplementedException(); }


		// RVA: 0x4B17CEC Offset: 0x4B17CEC VA: 0x4B17CEC
		public static void InvalidatePlayerContext() { throw new System.NotImplementedException(); }


		// RVA: 0x4B17E50 Offset: 0x4B17E50 VA: 0x4B17E50
		private static void OnApplicationFocusChanged(bool focused) { throw new System.NotImplementedException(); }


		// RVA: 0x4B17440 Offset: 0x4B17440 VA: 0x4B17440
		private static void RetryInitialization() { throw new System.NotImplementedException(); }


		// RVA: 0x4B18044 Offset: 0x4B18044 VA: 0x4B18044
		private static void OnUniversalPostPurchaseActivities() { throw new System.NotImplementedException(); }


		// RVA: 0x4B180B4 Offset: 0x4B180B4 VA: 0x4B180B4
		private static void OnCatalogReceived() { throw new System.NotImplementedException(); }


		// RVA: 0x4B18124 Offset: 0x4B18124 VA: 0x4B18124
		private static void OnWebShopControllerSetRedeemed(TransactionItemModel transaction) { throw new System.NotImplementedException(); }


		// RVA: 0x4B18298 Offset: 0x4B18298 VA: 0x4B18298
		private static void OnWebShopRestoredPurchase(TransactionItemModel transaction) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1832C Offset: 0x4B1832C VA: 0x4B1832C
		private static void OnConnectorServiceBaseConsumeRestoreItems(List<TransactionItemModel> transactions) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1842C Offset: 0x4B1842C VA: 0x4B1842C
		private static void IAPManagerOnOnProductPurchased(Product product, DateTime timePurchased) { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceIntegration.<AwaitInternetReachability>d__42))]
		// RVA: 0x4B18564 Offset: 0x4B18564 VA: 0x4B18564
		private static Awaitable AwaitInternetReachability(CancellationToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4B185FC Offset: 0x4B185FC VA: 0x4B185FC
		private static void SubscribeSaveCallbacks() { throw new System.NotImplementedException(); }


		// RVA: 0x4B16CDC Offset: 0x4B16CDC VA: 0x4B16CDC
		private static void UnsubscribeSaveCallbacks() { throw new System.NotImplementedException(); }


		// RVA: 0x4B188E0 Offset: 0x4B188E0 VA: 0x4B188E0
		private static void ThrowIfInitStateInvalid(CancellationToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4B181B8 Offset: 0x4B181B8 VA: 0x4B181B8
		private static void SaveSnapshot(ConfidencePurchaseReceipt newReceipt) { throw new System.NotImplementedException(); }


		// RVA: 0x4B170C8 Offset: 0x4B170C8 VA: 0x4B170C8
		private static void SaveSnapshot(IEnumerable<ConfidencePurchaseReceipt> newReceipts) { throw new System.NotImplementedException(); }


		// RVA: 0x4B13A4C Offset: 0x4B13A4C VA: 0x4B13A4C
		public static void SetFlags() { throw new System.NotImplementedException(); }

	}

}
