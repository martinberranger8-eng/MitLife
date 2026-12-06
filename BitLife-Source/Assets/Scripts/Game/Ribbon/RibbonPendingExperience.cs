namespace Game.Ribbon
{
	[Serializable]
	public sealed class RibbonPendingExperience // TypeDefIndex: 8730
	{
		// Fields
		private const string PrefsKeyPrefix = "ribbon_pending_experience";
		public string AccountKey; // 0x10
		public string RequestId; // 0x18
		public string Configuration; // 0x20
		public string RibbonId; // 0x28
		public int Experience; // 0x30
		public bool LegacyMigration; // 0x34
		public string[] UnlockedRibbonIds; // 0x38
		public int LevelBefore; // 0x40
		public int ExpBefore; // 0x44
		public int TotalLevelBefore; // 0x48
		public int XpCapPerLife; // 0x4C
		public RibbonLifeSnapshot LifeSnapshot; // 0x50
		private static readonly HashSet<string> OwnedThisSession; // 0x0

		// Properties
		public bool IsOwnedThisSession { get; }

		// Methods

		// RVA: 0x4A2EA4C Offset: 0x4A2EA4C VA: 0x4A2EA4C
		public bool get_IsOwnedThisSession() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4A2EAF0 Offset: 0x4A2EAF0 VA: 0x4A2EAF0
		private static void ResetStatics() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2EB84 Offset: 0x4A2EB84 VA: 0x4A2EB84
		public static RibbonPendingExperience Create(RibbonExperienceResult before, ApiRequest request) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2EC64 Offset: 0x4A2EC64 VA: 0x4A2EC64
		public ApiRequest ToRequest() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2EE4C Offset: 0x4A2EE4C VA: 0x4A2EE4C
		public static bool HasPendingMigration(string accountKey) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2F1E4 Offset: 0x4A2F1E4 VA: 0x4A2F1E4
		public RibbonExperienceResult ToResult() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2EE08 Offset: 0x4A2EE08 VA: 0x4A2EE08
		private static string NullIfEmpty(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2EE34 Offset: 0x4A2EE34 VA: 0x4A2EE34
		private static string[] NullIfEmpty(string[] value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2EFB4 Offset: 0x4A2EFB4 VA: 0x4A2EFB4
		public static List<RibbonPendingExperience> LoadAll(string accountKey) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2F31C Offset: 0x4A2F31C VA: 0x4A2F31C
		public void Save(bool ownedThisSession) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2F604 Offset: 0x4A2F604 VA: 0x4A2F604
		public void ReleaseOwnership() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2F6A8 Offset: 0x4A2F6A8 VA: 0x4A2F6A8
		public void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2F4B8 Offset: 0x4A2F4B8 VA: 0x4A2F4B8
		private static void Write(string accountKey, List<RibbonPendingExperience> items) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2EC5C Offset: 0x4A2EC5C VA: 0x4A2EC5C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A2F88C Offset: 0x4A2F88C VA: 0x4A2F88C
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2F91C Offset: 0x4A2F91C VA: 0x4A2F91C
		private bool <Save>b__25_0(RibbonPendingExperience item) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A2F940 Offset: 0x4A2F940 VA: 0x4A2F940
		private bool <Clear>b__27_0(RibbonPendingExperience item) { throw new System.NotImplementedException(); }

	}

}
