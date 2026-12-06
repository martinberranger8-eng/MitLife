namespace Game.Seasons.Telemetry
{
	public static class DailyRewardTelemetry // TypeDefIndex: 8512
	{
		// Fields
		public const string DailyRewardEntry = "DailyRewardEntry";
		public const string MarketplaceEntry = "MarketplaceEntry";
		public const string ClaimDailyReward = "ClaimDailyReward";
		public const string MarketplaceOffer = "MarketplaceOffer";
		public const string PurchaseConfirm = "PurchaseConfirm";
		public const string PurchaseCancel = "PurchaseCancel";
		public const string ClaimLifeReward = "ClaimLifeReward";
		public const string PanelDismiss = "PanelDismiss";
		private const int HistoryLimit = 512;
		private static string historyKey; // 0x0
		private static string latestResetKey; // 0x8
		private static HashSet<string> seen; // 0x10
		private static Queue<string> history; // 0x18

		// Properties
		public static bool IsDevelopmentStream { get; }
		private static bool IsAvailable { get; }

		// Methods

		// RVA: 0x49DB1EC Offset: 0x49DB1EC VA: 0x49DB1EC
		public static bool get_IsDevelopmentStream() { throw new System.NotImplementedException(); }


		// RVA: 0x49DB1F4 Offset: 0x49DB1F4 VA: 0x49DB1F4
		private static bool get_IsAvailable() { throw new System.NotImplementedException(); }


		// RVA: 0x49DB4D0 Offset: 0x49DB4D0 VA: 0x49DB4D0
		public static void Click(string action) { throw new System.NotImplementedException(); }


		// RVA: 0x49DB6E4 Offset: 0x49DB6E4 VA: 0x49DB6E4
		public static void View(BitLifeUIViews screen) { throw new System.NotImplementedException(); }


		// RVA: 0x49DB7D8 Offset: 0x49DB7D8 VA: 0x49DB7D8
		public static void Ingest(SeasonsDailyRewardModel model) { throw new System.NotImplementedException(); }


		// RVA: 0x49DB970 Offset: 0x49DB970 VA: 0x49DB970
		public static void Ingest(IEnumerable<DailyRewardGrantModel> receipts, DailyStreakResetModel reset, DailyRewardGrantModel directReceipt) { throw new System.NotImplementedException(); }


		// RVA: 0x49DBA7C Offset: 0x49DBA7C VA: 0x49DBA7C
		public static bool EmitRentalActivation(string canonicalItemId, string surface) { throw new System.NotImplementedException(); }


		// RVA: 0x49DBB74 Offset: 0x49DBB74 VA: 0x49DBB74
		public static bool TryGetCanonicalItemId(string identifier, out string canonical) { throw new System.NotImplementedException(); }


		// RVA: 0x49DBC00 Offset: 0x49DBC00 VA: 0x49DBC00
		public static void ResetCachedHistory() { throw new System.NotImplementedException(); }


		// RVA: 0x49DBCCC Offset: 0x49DBCCC VA: 0x49DBCCC
		private static void EnsureHistory(string account) { throw new System.NotImplementedException(); }


		// RVA: 0x49DC464 Offset: 0x49DC464 VA: 0x49DC464
		private static void Remember(string operation) { throw new System.NotImplementedException(); }


		// RVA: 0x49DC5E4 Offset: 0x49DC5E4 VA: 0x49DC5E4
		private static void RememberReset(string operation) { throw new System.NotImplementedException(); }


		// RVA: 0x49DC364 Offset: 0x49DC364 VA: 0x49DC364
		private static void TrimHistory() { throw new System.NotImplementedException(); }


		// RVA: 0x49DC188 Offset: 0x49DC188 VA: 0x49DC188
		internal static string Hash(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x49DB5C4 Offset: 0x49DB5C4 VA: 0x49DB5C4
		private static void Safely(Action action) { throw new System.NotImplementedException(); }


		// RVA: 0x49DC680 Offset: 0x49DC680 VA: 0x49DC680
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
