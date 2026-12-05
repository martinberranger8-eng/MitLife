namespace Game.Ribbon.Api
{
	public static class RibbonApi // TypeDefIndex: 8895
	{
		// Fields
		public const string RibbonsPath = "/ribbons";
		public const string ExperiencePath = "/ribbons/experience";
		public const string LegacyMigrationPath = "/ribbons/legacy-migration";
		public const string ClaimRewardPath = "/ribbons/claim";
		public const string DebugPath = "/debug/ribbons";
		public const string ResetRibbonsCommand = "resetRibbons";
		public const string ResetRibbonsPath = "/debug/ribbons/resetRibbons";

		// Properties
		public static string Configuration { get; }

		// Methods

		// RVA: 0x4A74B0C Offset: 0x4A74B0C VA: 0x4A74B0C
		public static string get_Configuration() { throw new System.NotImplementedException(); }


		// RVA: 0x4A74220 Offset: 0x4A74220 VA: 0x4A74220
		public static ApiRequest GetRibbons() { throw new System.NotImplementedException(); }


		// RVA: 0x4A74BD0 Offset: 0x4A74BD0 VA: 0x4A74BD0
		public static ApiRequest GetRibbons(string configuration) { throw new System.NotImplementedException(); }


		// RVA: 0x4A74DF4 Offset: 0x4A74DF4 VA: 0x4A74DF4
		public static string ReadConfiguration(ApiRequest request) { throw new System.NotImplementedException(); }


		// RVA: 0x4A75024 Offset: 0x4A75024 VA: 0x4A75024
		public static bool MatchesConfiguration(ApiRequest request, JObject response) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7517C Offset: 0x4A7517C VA: 0x4A7517C
		public static ApiRequest ClaimReward(string rewardId, string configuration) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7538C Offset: 0x4A7538C VA: 0x4A7538C
		public static ApiRequest ApplyLifeEnd(string ribbonId, int experience, string unlockedRibbonId, string requestId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A753A8 Offset: 0x4A753A8 VA: 0x4A753A8
		public static ApiRequest PostExperience(string requestId, string ribbonId, int experience, string unlockedRibbonId, string configuration) { throw new System.NotImplementedException(); }


		// RVA: 0x4A74528 Offset: 0x4A74528 VA: 0x4A74528
		public static string[] ReadNewlyUnlocked(ApiRequest request, string body) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7565C Offset: 0x4A7565C VA: 0x4A7565C
		public static ApiRequest PostLegacyMigration(string requestId, string[] unlockedRibbonIds, string configuration) { throw new System.NotImplementedException(); }


		// RVA: 0x4A755DC Offset: 0x4A755DC VA: 0x4A755DC
		public static string[] ToIds(string ribbonId) { throw new System.NotImplementedException(); }

	}

}
