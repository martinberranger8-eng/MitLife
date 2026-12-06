namespace Game.Ribbon
{
	public static class RibbonTelemetry // TypeDefIndex: 8805
	{
		// Fields
		private static int _loadedSlot; // 0x0
		private static bool _customizeLifeStarting; // 0x4
		private static bool _introLifeStarting; // 0x5

		// Properties
		public static bool IsEnabled { get; }
		public static string LifeGuid { get; }
		public static string CurrentLifeEquippedRibbonId { get; }
		public static string AppStartTotalLevel { get; }
		public static string AppStartRewardsClaimable { get; }
		public static string AppStartLevels { get; }

		// Methods

		// RVA: 0x4A4DC14 Offset: 0x4A4DC14 VA: 0x4A4DC14
		public static bool get_IsEnabled() { throw new System.NotImplementedException(); }

		// RVA: 0x4A39998 Offset: 0x4A39998 VA: 0x4A39998
		public static string get_LifeGuid() { throw new System.NotImplementedException(); }

		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4A4DC84 Offset: 0x4A4DC84 VA: 0x4A4DC84
		private static void SubscribeLifeLoaded() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4DD60 Offset: 0x4A4DD60 VA: 0x4A4DD60
		private static void OnLifeLoaded(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4DE38 Offset: 0x4A4DE38 VA: 0x4A4DE38
		public static void SendUnlocked(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A40FFC Offset: 0x4A40FFC VA: 0x4A40FFC
		public static void SendEquipChanged(string previousRibbonId, string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4A31C Offset: 0x4A4A31C VA: 0x4A4A31C
		public static void SendXpGained(string ribbonId, string sourceId, int gained, int xpCapPerLife) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4E3FC Offset: 0x4A4E3FC VA: 0x4A4E3FC
		public static void SendMaxXpReached(string ribbonId, int xpLost, int maxXpCap) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4E610 Offset: 0x4A4E610 VA: 0x4A4E610
		public static void SendWarningDecision(string warningType, bool confirmed, string ribbonId, int pendingXp, string connectionReason = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4A4E8F0 Offset: 0x4A4E8F0 VA: 0x4A4E8F0
		public static void SendWarningDecision(string warningType, bool confirmed) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4550C Offset: 0x4A4550C VA: 0x4A4550C
		public static void SendWarningDecision(string warningType, bool confirmed, RibbonLifeSnapshot snapshot, string connectionReason) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4CCC4 Offset: 0x4A4CCC4 VA: 0x4A4CCC4
		public static void SendLifeResolved(string result, RibbonLifeSnapshot snapshot, string connectionReason = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4A4B500 Offset: 0x4A4B500 VA: 0x4A4B500
		public static void SendLifeResolved(string result) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4B3F4 Offset: 0x4A4B3F4 VA: 0x4A4B3F4
		public static bool SendDisabledLifeResolved() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4ED38 Offset: 0x4A4ED38 VA: 0x4A4ED38
		public static RibbonTelemetry.ReplacedLifeResult CaptureReplacedLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4EEFC Offset: 0x4A4EEFC VA: 0x4A4EEFC
		public static void SendReplacedLifeResolved(RibbonTelemetry.ReplacedLifeResult replaced) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3FFC4 Offset: 0x4A3FFC4 VA: 0x4A3FFC4
		public static void SendLifeResolvedApplied(RibbonExperienceResult result) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4EA64 Offset: 0x4A4EA64 VA: 0x4A4EA64
		private static void SendLifeResolved(string result, RibbonLifeSnapshot snapshot, int levelBefore, int levelAfter, int xpApplied, string connectionReason = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4A4F004 Offset: 0x4A4F004 VA: 0x4A4F004
		private static int GetXpApplied(string ribbonId, int levelBefore, int expBefore, int levelAfter, int expAfter, int xpEarned) { throw new System.NotImplementedException(); }

		// RVA: 0x4A47BC4 Offset: 0x4A47BC4 VA: 0x4A47BC4
		public static void SendMilestoneClaims(ICollection<string> claimedBefore, string tappedRewardId, int coinsGranted, long coinBalance) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4F1E0 Offset: 0x4A4F1E0 VA: 0x4A4F1E0
		private static RibbonReward FindReward(string transactionId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4F3D8 Offset: 0x4A4F3D8 VA: 0x4A4F3D8
		public static void SendUIView(BitLifeUIViews view) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4F55C Offset: 0x4A4F55C VA: 0x4A4F55C
		public static void SendUIClick(BitLifeUIClicks click) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4F6E0 Offset: 0x4A4F6E0 VA: 0x4A4F6E0
		public static void MarkCustomizeLifeStarting(bool introLife) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4F750 Offset: 0x4A4F750 VA: 0x4A4F750
		public static Dictionary<string, string> GetLifeStartData() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4FA94 Offset: 0x4A4FA94 VA: 0x4A4FA94
		public static string get_CurrentLifeEquippedRibbonId() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4FC38 Offset: 0x4A4FC38 VA: 0x4A4FC38
		public static string get_AppStartTotalLevel() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4FD98 Offset: 0x4A4FD98 VA: 0x4A4FD98
		public static string get_AppStartRewardsClaimable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A50088 Offset: 0x4A50088 VA: 0x4A50088
		public static string get_AppStartLevels() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4E0C4 Offset: 0x4A4E0C4 VA: 0x4A4E0C4
		public static int NumProgressionRibbonsOwned() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4E3EC Offset: 0x4A4E3EC VA: 0x4A4E3EC
		private static bool IsCapReached(int experience, int xpCap) { throw new System.NotImplementedException(); }

		// RVA: 0x4A504E0 Offset: 0x4A504E0 VA: 0x4A504E0
		private static string FromBool(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4E300 Offset: 0x4A4E300 VA: 0x4A4E300
		private static void Send(IGameTelemetryEvent telemetryEvent) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4EE1C Offset: 0x4A4EE1C VA: 0x4A4EE1C
		private static void Try(Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4A50554 Offset: 0x4A50554 VA: 0x4A50554
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
