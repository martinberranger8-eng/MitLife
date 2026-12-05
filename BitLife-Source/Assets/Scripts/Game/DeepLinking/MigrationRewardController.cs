namespace Game.DeepLinking
{
	public static class MigrationRewardController // TypeDefIndex: 9071
	{
		// Fields
		public const string ActivationCode = "CUSTOM_LIFE_MIGRATION";
		public const string ItemId = "SEASON_LIFE_036";
		public const string GiftButtonName = "migration_reward";
		private const string GiftButtonResourcePath = "deeplink_reward";
		public static readonly int[] RecoveryDelaysSeconds; // 0x0
		private static bool _pending; // 0x8
		private static bool _redeemInFlight; // 0x9
		private static bool _awaitingBackendRetry; // 0xA
		private static bool _inventoryRefreshInFlight; // 0xB
		private static bool _alreadyClaimedPending; // 0xC
		private static bool _welcomeOpen; // 0xD
		private static bool _startLifeInFlight; // 0xE
		private static bool _failureShown; // 0xF
		private static bool _catalogWarningLogged; // 0x10
		private static string _ownerId; // 0x18
		private static int _requestVersion; // 0x20
		private static int _recoveryAttempts; // 0x24
		private static bool _giftButtonVisible; // 0x28
		private static bool _giftButtonRendered; // 0x29
		private static bool _infoButtonsReady; // 0x2A
		private static DateTime _nextRecoveryUtc; // 0x30
		[CompilerGenerated]
		private static string <PreferredTranslationLanguage>k__BackingField; // 0x38

		// Properties
		public static string PreferredTranslationLanguage { get; set; }
		public static bool IsGiftButtonVisible { get; }
		public static bool HasPendingReward { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4AAC734 Offset: 0x4AAC734 VA: 0x4AAC734
		public static string get_PreferredTranslationLanguage() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4AAC7B0 Offset: 0x4AAC7B0 VA: 0x4AAC7B0
		private static void set_PreferredTranslationLanguage(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAC83C Offset: 0x4AAC83C VA: 0x4AAC83C
		public static bool get_IsGiftButtonVisible() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAC8B8 Offset: 0x4AAC8B8 VA: 0x4AAC8B8
		public static bool get_HasPendingReward() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4AAC934 Offset: 0x4AAC934 VA: 0x4AAC934
		private static void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4AABBF8 Offset: 0x4AABBF8 VA: 0x4AABBF8
		public static void QueueMigrationReward(string preferredTranslationLanguage) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD1A4 Offset: 0x4AAD1A4 VA: 0x4AAD1A4
		public static bool TryOpenWelcomeScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD448 Offset: 0x4AAD448 VA: 0x4AAD448
		public static void MarkWelcomeShown() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD4CC Offset: 0x4AAD4CC VA: 0x4AAD4CC
		public static void DismissGiftButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD5E8 Offset: 0x4AAD5E8 VA: 0x4AAD5E8
		public static bool IsMigrationGiftButton(string buttonName) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD648 Offset: 0x4AAD648 VA: 0x4AAD648
		public static DataMyStuffCatalog GetMigrationCatalogItem() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD880 Offset: 0x4AAD880 VA: 0x4AAD880
		public static void ResetForAccount() { throw new System.NotImplementedException(); }


		// RVA: 0x4AACD74 Offset: 0x4AACD74 VA: 0x4AACD74
		private static void CheckAccount() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD948 Offset: 0x4AAD948 VA: 0x4AAD948
		public static void StartMigrationLife(string ownerId) { throw new System.NotImplementedException(); }


		// RVA: 0x4AACE50 Offset: 0x4AACE50 VA: 0x4AACE50
		private static void TryRedeemWhenReady() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD36C Offset: 0x4AAD36C VA: 0x4AAD36C
		private static bool IsReadyForMigrationReward() { throw new System.NotImplementedException(); }


		// RVA: 0x4AADF54 Offset: 0x4AADF54 VA: 0x4AADF54
		private static void OnRedeemCompleted(MYSTUFF_REDEEM result) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE284 Offset: 0x4AAE284 VA: 0x4AAE284
		private static void CompleteDelivery() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE370 Offset: 0x4AAE370 VA: 0x4AAE370
		private static bool ScheduleRecoveryAttempt() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE26C Offset: 0x4AAE26C VA: 0x4AAE26C
		public static MigrationRewardDeliveryOutcome GetDeliveryOutcome(MYSTUFF_REDEEM result) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAD7E0 Offset: 0x4AAD7E0 VA: 0x4AAD7E0
		public static bool IsMigrationCatalogItem(string itemId, string redeemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4AADD38 Offset: 0x4AADD38 VA: 0x4AADD38
		private static void RefreshAfterQueuedRetry() { throw new System.NotImplementedException(); }


		// RVA: 0x4AADB40 Offset: 0x4AADB40 VA: 0x4AADB40
		private static void PresentRewardIfReady() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE2EC Offset: 0x4AAE2EC VA: 0x4AAE2EC
		private static void ShowGiftButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE74C Offset: 0x4AAE74C VA: 0x4AAE74C
		private static void OnInfoButtonsReady() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE604 Offset: 0x4AAE604 VA: 0x4AAE604
		private static void RenderGiftButtonIfReady() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE540 Offset: 0x4AAE540 VA: 0x4AAE540
		private static void ShowBackendError(string title, string body) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAE7D0 Offset: 0x4AAE7D0 VA: 0x4AAE7D0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
