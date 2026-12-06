namespace Game.Ribbon
{
	public static class RibbonNotifications // TypeDefIndex: 8832
	{
		// Fields
		private const string SEEN_EFFECT_PREFIX = "ribbon_seen_effect_";
		private const string SEEN_BASELINE_PREFIX = "ribbon_seen_effect_baseline_";
		private const string PENDING_UNLOCK_PREFIX = "ribbon_pending_unlock_popup_";
		private static readonly Dictionary<string, int> HeldNewBaseline; // 0x0

		// Properties
		public static bool IsActive { get; }
		private static string PendingUnlockKey { get; }

		// Methods

		// RVA: 0x4A56780 Offset: 0x4A56780 VA: 0x4A56780
		public static bool get_IsActive() { throw new System.NotImplementedException(); }


		// RVA: 0x4A56810 Offset: 0x4A56810 VA: 0x4A56810
		public static bool HasEntryPointNotification() { throw new System.NotImplementedException(); }


		// RVA: 0x4A56D64 Offset: 0x4A56D64 VA: 0x4A56D64
		private static string get_PendingUnlockKey() { throw new System.NotImplementedException(); }


		// RVA: 0x4A56DB8 Offset: 0x4A56DB8 VA: 0x4A56DB8
		public static List<string> GetPendingUnlockPopups() { throw new System.NotImplementedException(); }


		// RVA: 0x4A570B8 Offset: 0x4A570B8 VA: 0x4A570B8
		public static void AddPendingUnlockPopup(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A57304 Offset: 0x4A57304 VA: 0x4A57304
		public static void RemovePendingUnlockPopup(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5745C Offset: 0x4A5745C VA: 0x4A5745C
		public static int GetReachedEffectLevel(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A57674 Offset: 0x4A57674 VA: 0x4A57674
		private static string SeenEffectKey(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A576F0 Offset: 0x4A576F0 VA: 0x4A576F0
		public static int GetSeenEffectLevel(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A577D4 Offset: 0x4A577D4 VA: 0x4A577D4
		public static bool HasUnseenEffect(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A578AC Offset: 0x4A578AC VA: 0x4A578AC
		public static bool HasUnseenEffectOnOwnedRibbon(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5696C Offset: 0x4A5696C VA: 0x4A5696C
		public static bool HasAnyUnseenEffect() { throw new System.NotImplementedException(); }


		// RVA: 0x4A579CC Offset: 0x4A579CC VA: 0x4A579CC
		public static void HoldSeen(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A57A7C Offset: 0x4A57A7C VA: 0x4A57A7C
		public static void ReleaseSeen(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A57B1C Offset: 0x4A57B1C VA: 0x4A57B1C
		public static int GetNewEffectBaseline(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A57C74 Offset: 0x4A57C74 VA: 0x4A57C74
		public static void MarkEffectsSeen(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A57DCC Offset: 0x4A57DCC VA: 0x4A57DCC
		public static void SeedSeenEffectsOnce() { throw new System.NotImplementedException(); }


		// RVA: 0x4A58114 Offset: 0x4A58114 VA: 0x4A58114
		public static void ClampSeenEffects() { throw new System.NotImplementedException(); }


		// RVA: 0x4A583D4 Offset: 0x4A583D4 VA: 0x4A583D4
		public static void ResetSeenEffects() { throw new System.NotImplementedException(); }


		// RVA: 0x4A585C0 Offset: 0x4A585C0 VA: 0x4A585C0
		private static HashSet<string> EffectRibbonIds() { throw new System.NotImplementedException(); }


		// RVA: 0x4A58830 Offset: 0x4A58830 VA: 0x4A58830
		public static bool IsRewardClaimed(RibbonReward reward) { throw new System.NotImplementedException(); }


		// RVA: 0x4A475EC Offset: 0x4A475EC VA: 0x4A475EC
		public static bool IsRewardClaimable(RibbonReward reward) { throw new System.NotImplementedException(); }


		// RVA: 0x4A56B6C Offset: 0x4A56B6C VA: 0x4A56B6C
		public static bool HasAnyClaimableReward() { throw new System.NotImplementedException(); }


		// RVA: 0x4A588B8 Offset: 0x4A588B8 VA: 0x4A588B8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
