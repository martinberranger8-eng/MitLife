namespace Game.Seasons.Controllers
{
	public static class SeasonsDailyRewardController // TypeDefIndex: 8608
	{
		// Fields
		private const int RetryDelaySeconds = 30;
		private const float SafePointPollSeconds = 1;
		private const float ConfidencePresentationDelaySeconds = 1;
		private const float ConfidenceReadinessTimeoutSeconds = 10;
		private const string PendingGrantKey = "daily_reward_pending_grant_v2";
		[CompilerGenerated]
		private static SeasonsDailyRewardModel <Data>k__BackingField; // 0x0
		[CompilerGenerated]
		private static DailyMarketplaceModel <Marketplace>k__BackingField; // 0x8
		[CompilerGenerated]
		private static bool <IsPresentationReserved>k__BackingField; // 0x10
		[CompilerGenerated]
		private static Action OnDailyRewardDataAvailable; // 0x18
		private static int _shownPeriod; // 0x20
		private static int _transactionToken; // 0x24
		private static string _claimRequestId; // 0x28
		private static int _claimVersion; // 0x30
		private static string _timeMachineRequestId; // 0x38
		private static string _timeMachineLifeId; // 0x40
		private static int _timeMachineYears; // 0x48
		private static int _timeMachinePrice; // 0x4C
		private static DateTime _receivedAt; // 0x50
		private static DateTime _serverAt; // 0x58
		private static bool _started; // 0x60
		private static bool _requestInFlight; // 0x61
		private static SeasonsDailyRewardController.SnapshotRequestKind _snapshotRequestKind; // 0x64
		private static SeasonsDailyRewardController.SnapshotRequestKind _pendingSnapshotRequest; // 0x68
		private static int _snapshotRequestToken; // 0x6C
		private static double _snapshotCallStartedAt; // 0x70
		private static Nullable<double> _snapshotResponseCallStartedAt; // 0x78
		private static int _snapshotEpoch; // 0x88
		private static bool _darklyCheckScheduled; // 0x8C
		private static bool _confidenceDelayScheduled; // 0x8D
		private static bool _confidencePresentationReady; // 0x8E
		private static bool _retryScheduled; // 0x8F
		private static double _retryAtRealtime; // 0x90
		private static bool _purchaseInFlight; // 0x98
		private static Action _transactionCancelled; // 0xA0
		private static int _accountGeneration; // 0xA8
		private static Life _ageThreeLife; // 0xB0
		private static Action _ageThreeContinuation; // 0xB8
		private static bool _ageThreePanelShowing; // 0xC0
		private static LoadingIndicator _ageThreeLoader; // 0xC8
		private static double _ageThreeConfidenceDeadline; // 0xD0
		private static readonly HashSet<string> HomeViewedAccountsThisSession; // 0xD8
		private static readonly HashSet<string> MarketplaceViewedAccountsThisSession; // 0xE0

		// Properties
		public static SeasonsDailyRewardModel Data { get; set; }
		public static DailyMarketplaceModel Marketplace { get; set; }
		public static bool IsPresentationReserved { get; set; }
		public static bool TransactionInFlight { get; }
		public static DateTime ServerUtcNow { get; }
		private static string AccountKey { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49F28AC Offset: 0x49F28AC VA: 0x49F28AC
		public static SeasonsDailyRewardModel get_Data() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49F2928 Offset: 0x49F2928 VA: 0x49F2928
		private static void set_Data(SeasonsDailyRewardModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49F29B4 Offset: 0x49F29B4 VA: 0x49F29B4
		public static DailyMarketplaceModel get_Marketplace() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49F2A30 Offset: 0x49F2A30 VA: 0x49F2A30
		private static void set_Marketplace(DailyMarketplaceModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49F2ABC Offset: 0x49F2ABC VA: 0x49F2ABC
		public static bool get_IsPresentationReserved() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49F2B38 Offset: 0x49F2B38 VA: 0x49F2B38
		private static void set_IsPresentationReserved(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49F2BC4 Offset: 0x49F2BC4 VA: 0x49F2BC4
		public static void add_OnDailyRewardDataAvailable(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49F2CB4 Offset: 0x49F2CB4 VA: 0x49F2CB4
		public static void remove_OnDailyRewardDataAvailable(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x49F2DA4 Offset: 0x49F2DA4 VA: 0x49F2DA4
		public static bool get_TransactionInFlight() { throw new System.NotImplementedException(); }


		// RVA: 0x49F2E20 Offset: 0x49F2E20 VA: 0x49F2E20
		public static DateTime get_ServerUtcNow() { throw new System.NotImplementedException(); }


		// RVA: 0x49F2FA8 Offset: 0x49F2FA8 VA: 0x49F2FA8
		private static string get_AccountKey() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(4)]
		// RVA: 0x49F2FFC Offset: 0x49F2FFC VA: 0x49F2FFC
		private static void ResetNotificationSession() { throw new System.NotImplementedException(); }


		// RVA: 0x49DB324 Offset: 0x49DB324 VA: 0x49DB324
		public static bool IsDailyRewardsActive() { throw new System.NotImplementedException(); }


		// RVA: 0x49DB414 Offset: 0x49DB414 VA: 0x49DB414
		public static bool IsLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x49E9014 Offset: 0x49E9014 VA: 0x49E9014
		public static void StartDailyRewards() { throw new System.NotImplementedException(); }


		// RVA: 0x49F30AC Offset: 0x49F30AC VA: 0x49F30AC
		private static void PrepareConfidencePresentationGate() { throw new System.NotImplementedException(); }


		// RVA: 0x49F33B0 Offset: 0x49F33B0 VA: 0x49F33B0
		private static void OnConfidenceFlagsResolved() { throw new System.NotImplementedException(); }


		// RVA: 0x49F35B0 Offset: 0x49F35B0 VA: 0x49F35B0
		public static void OnApplicationForeground(bool forceRefresh = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49F3754 Offset: 0x49F3754 VA: 0x49F3754
		private static bool IsStateRefreshDue() { throw new System.NotImplementedException(); }


		// RVA: 0x49F31DC Offset: 0x49F31DC VA: 0x49F31DC
		private static void RequestReturn() { throw new System.NotImplementedException(); }


		// RVA: 0x49F3BC8 Offset: 0x49F3BC8 VA: 0x49F3BC8
		private static void QueueSnapshotRequest(SeasonsDailyRewardController.SnapshotRequestKind kind) { throw new System.NotImplementedException(); }


		// RVA: 0x49F3CCC Offset: 0x49F3CCC VA: 0x49F3CCC
		private static void InvalidateBackgroundSnapshot() { throw new System.NotImplementedException(); }


		// RVA: 0x49F3D48 Offset: 0x49F3D48 VA: 0x49F3D48
		private static void HandleBackgroundSnapshotResponse(DailyApiResult result, SeasonsDailyRewardController.SnapshotRequestKind kind, int token, int generation, string account, int epoch) { throw new System.NotImplementedException(); }


		// RVA: 0x49F4190 Offset: 0x49F4190 VA: 0x49F4190
		private static void HandleReturnResponse(DailyApiResult result, Nullable<double> callStartedAt) { throw new System.NotImplementedException(); }


		// RVA: 0x49F4A90 Offset: 0x49F4A90 VA: 0x49F4A90
		private static void ScheduleRetry() { throw new System.NotImplementedException(); }


		// RVA: 0x49F578C Offset: 0x49F578C VA: 0x49F578C
		public static void RetryPendingLoad() { throw new System.NotImplementedException(); }


		// RVA: 0x49F4BEC Offset: 0x49F4BEC VA: 0x49F4BEC
		public static bool HasPendingDarkly() { throw new System.NotImplementedException(); }


		// RVA: 0x49F4D58 Offset: 0x49F4D58 VA: 0x49F4D58
		internal static bool IsFirstLifeDailyRewardDeferred() { throw new System.NotImplementedException(); }


		// RVA: 0x49F5C6C Offset: 0x49F5C6C VA: 0x49F5C6C
		public static bool TryShowFirstDailyAtAgeThree(Life life, Action continueAgeUp) { throw new System.NotImplementedException(); }


		// RVA: 0x49F5F58 Offset: 0x49F5F58 VA: 0x49F5F58
		private static void StopAgeThreeLoader() { throw new System.NotImplementedException(); }


		// RVA: 0x49F49C0 Offset: 0x49F49C0 VA: 0x49F49C0
		private static void CompleteAgeThreePresentation(bool resume = True) { throw new System.NotImplementedException(); }

		// RVA: 0x49F6050 Offset: 0x49F6050 VA: 0x49F6050
		private static void ScheduleDarklyCheck() { throw new System.NotImplementedException(); }


		// RVA: 0x49F4E60 Offset: 0x49F4E60 VA: 0x49F4E60
		private static bool TryShowDailyRewardDarkly() { throw new System.NotImplementedException(); }


		// RVA: 0x49F6178 Offset: 0x49F6178 VA: 0x49F6178
		private static bool CanUseDailyRewardUI() { throw new System.NotImplementedException(); }


		// RVA: 0x49F660C Offset: 0x49F660C VA: 0x49F660C
		public static void MarkDailyRewardShown() { throw new System.NotImplementedException(); }


		// RVA: 0x49F674C Offset: 0x49F674C VA: 0x49F674C
		public static void ShowRecoveryNotification() { throw new System.NotImplementedException(); }


		// RVA: 0x49F6C68 Offset: 0x49F6C68 VA: 0x49F6C68
		private static bool TryFreezeRecoveryRewards(DailyRewardGrantModel receipt, out List<DailyPendingRewardModel> rewards) { throw new System.NotImplementedException(); }


		// RVA: 0x49F70C4 Offset: 0x49F70C4 VA: 0x49F70C4
		private static bool TryFreezeDailyClaim(SeasonsDailyRewardModel model, string requestId, IReadOnlyList<DailyPendingRewardModel> pendingAtClaim, out List<DailyPendingRewardModel> rewards) { throw new System.NotImplementedException(); }


		// RVA: 0x49F6CEC Offset: 0x49F6CEC VA: 0x49F6CEC
		private static bool TryFreezeDailyRewards(DailyRewardGrantModel receipt, string operationKind, IReadOnlyList<DailyPendingRewardModel> fallbackRewards, out List<DailyPendingRewardModel> rewards) { throw new System.NotImplementedException(); }


		// RVA: 0x49F720C Offset: 0x49F720C VA: 0x49F720C
		private static DailyPendingRewardModel FreezePendingReward(DailyPendingRewardModel reward) { throw new System.NotImplementedException(); }


		// RVA: 0x49F72AC Offset: 0x49F72AC VA: 0x49F72AC
		public static void ApplyCoinBalance(long totalCoins) { throw new System.NotImplementedException(); }


		// RVA: 0x49F753C Offset: 0x49F753C VA: 0x49F753C
		public static void RefreshState() { throw new System.NotImplementedException(); }


		// RVA: 0x49F75FC Offset: 0x49F75FC VA: 0x49F75FC
		private static int BeginTransaction(Action timeout, Action cancelled) { throw new System.NotImplementedException(); }


		// RVA: 0x49F781C Offset: 0x49F781C VA: 0x49F781C
		private static bool EndTransaction(int token) { throw new System.NotImplementedException(); }


		// RVA: 0x49F79D0 Offset: 0x49F79D0 VA: 0x49F79D0
		public static void ClaimDailyRewards(Action<int, List<DailyPendingRewardModel>> completed, Action failed) { throw new System.NotImplementedException(); }


		// RVA: 0x49F7EF8 Offset: 0x49F7EF8 VA: 0x49F7EF8
		public static void ShowDailyRewardDarkly() { throw new System.NotImplementedException(); }


		// RVA: 0x49EE478 Offset: 0x49EE478 VA: 0x49EE478
		public static void ResetForAccountChange() { throw new System.NotImplementedException(); }


		// RVA: 0x49F0818 Offset: 0x49F0818 VA: 0x49F0818
		public static void ResetForFeatureDisabled() { throw new System.NotImplementedException(); }


		// RVA: 0x49F8134 Offset: 0x49F8134 VA: 0x49F8134
		private static void ResetDailyRewardState(bool resumeAgeUp) { throw new System.NotImplementedException(); }


		// RVA: 0x49F84E8 Offset: 0x49F84E8 VA: 0x49F84E8
		public static void ShowMarketplace(Action<bool> openingCompleted, Func<bool> canPresent) { throw new System.NotImplementedException(); }


		// RVA: 0x49F8A30 Offset: 0x49F8A30 VA: 0x49F8A30
		public static bool ShouldShowHomeNotification() { throw new System.NotImplementedException(); }


		// RVA: 0x49F8E10 Offset: 0x49F8E10 VA: 0x49F8E10
		internal static void MarkHomeNotificationViewed() { throw new System.NotImplementedException(); }


		// RVA: 0x49F8EF8 Offset: 0x49F8EF8 VA: 0x49F8EF8
		public static bool ShouldShowMarketplaceNotification() { throw new System.NotImplementedException(); }


		// RVA: 0x49F8C6C Offset: 0x49F8C6C VA: 0x49F8C6C
		public static bool HasAffordableMarketplaceOffer() { throw new System.NotImplementedException(); }


		// RVA: 0x49F9024 Offset: 0x49F9024 VA: 0x49F9024
		private static bool HasAffordableMarketplaceOffer(DailyMarketplaceModel marketplace, long balance) { throw new System.NotImplementedException(); }


		// RVA: 0x49F9118 Offset: 0x49F9118 VA: 0x49F9118
		private static void RearmNotificationsAfterDailyClaim(SeasonsDailyRewardModel claimed) { throw new System.NotImplementedException(); }


		// RVA: 0x49F9384 Offset: 0x49F9384 VA: 0x49F9384
		public static bool CanPurchaseTimeMachineWithCoins() { throw new System.NotImplementedException(); }


		// RVA: 0x49F965C Offset: 0x49F965C VA: 0x49F965C
		public static void PurchaseTimeMachineWithCoins(int years, string lifeId, Action<bool> completed) { throw new System.NotImplementedException(); }


		// RVA: 0x49F9EFC Offset: 0x49F9EFC VA: 0x49F9EFC
		public static List BuildMarketplaceList() { throw new System.NotImplementedException(); }


		// RVA: 0x49FAE3C Offset: 0x49FAE3C VA: 0x49FAE3C
		private static void AddMarketplaceRow(List list, DailyMarketplaceOfferModel offer, bool ownedRow) { throw new System.NotImplementedException(); }


		// RVA: 0x49FAD1C Offset: 0x49FAD1C VA: 0x49FAD1C
		private static void AddHeader(List list, string text, int height, Nullable<long> balance) { throw new System.NotImplementedException(); }


		// RVA: 0x49F85B4 Offset: 0x49F85B4 VA: 0x49F85B4
		private static void ShowMarketplaceList(bool reportOpening = False, Action<bool> openingCompleted, Func<bool> canPresent) { throw new System.NotImplementedException(); }

		// RVA: 0x49FAFE0 Offset: 0x49FAFE0 VA: 0x49FAFE0
		public static void ConfirmMarketplaceOffer(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x49FB60C Offset: 0x49FB60C VA: 0x49FB60C
		private static void PurchaseMarketplaceOffer(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x49FB83C Offset: 0x49FB83C VA: 0x49FB83C
		public static bool CanClaimLifeCompletion() { throw new System.NotImplementedException(); }


		// RVA: 0x49FB9A0 Offset: 0x49FB9A0 VA: 0x49FB9A0
		public static void RefreshLifeCompletionState(Action<bool> completed) { throw new System.NotImplementedException(); }


		// RVA: 0x49FBB74 Offset: 0x49FBB74 VA: 0x49FBB74
		public static void RedeemLifeCoins(string lifeId, Action<DailyApiResult> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x49FB398 Offset: 0x49FB398 VA: 0x49FB398
		private static void ShowInsufficientGold() { throw new System.NotImplementedException(); }


		// RVA: 0x49F9B18 Offset: 0x49F9B18 VA: 0x49F9B18
		private static void ShowApiFailure(string errorCode) { throw new System.NotImplementedException(); }


		// RVA: 0x49FBDE4 Offset: 0x49FBDE4 VA: 0x49FBDE4
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
