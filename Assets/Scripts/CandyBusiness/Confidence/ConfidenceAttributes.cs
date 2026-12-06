namespace CandyBusiness.Confidence
{
	public static class ConfidenceAttributes // TypeDefIndex: 9317
	{
		// Fields
		public static readonly ConfidenceAttribute<string> BitLifeUserID; // 0x0
		public static readonly ConfidenceAttribute<string> DeviceID; // 0x8
		[UserDependency(ExpectedSeconds = 60, Reason = "A/B randomization + tracking")]
		public static readonly ConfidenceAttribute<string> AppsFlyerID; // 0x10
		public static readonly ConfidenceAttribute<string> UserExternalAccountConnection; // 0x18
		public static readonly ConfidenceAttribute<string> Build; // 0x20
		public static readonly ConfidenceAttribute<string> Platform; // 0x28
		public static readonly ConfidenceAttribute<string> Country; // 0x30
		public static readonly ConfidenceAttribute<int> Streak; // 0x38
		public static readonly ConfidenceAttribute<string> SeasonName; // 0x40
		public static readonly ConfidenceAttribute<int> LivesCompleted; // 0x48
		public static readonly ConfidenceAttribute<string> TranslationLanguage; // 0x50
		public static readonly ConfidenceAttribute<string> WebShopVariant; // 0x58
		public static readonly ConfidenceAttribute<string> InstallTimeUTC; // 0x60
		public static readonly ConfidenceAttribute<int> UserAge; // 0x68
		public static readonly ConfidenceAttribute<bool> IsFirstSession; // 0x70
		public static readonly ConfidenceAttribute<int> NumSessionsLifetime; // 0x78
		public static readonly ConfidenceAttribute<bool> IsPayer; // 0x80
		public static readonly ConfidenceAttribute<bool> IsPayerLast30; // 0x88
		public static readonly ConfidenceAttribute<bool> IsPayerLast90; // 0x90
		public static readonly ConfidenceAttribute<List<string>> PremiumPurchaseReport; // 0x98
		public static readonly ConfidenceAttribute<int> EstimatedDepositLTVLifetime; // 0xA0
		public static readonly ConfidenceAttribute<int> EstimatedDepositLTVLast30; // 0xA8
		public static readonly ConfidenceAttribute<int> EstimatedDepositLTVLast90; // 0xB0
		public static readonly ConfidenceAttribute<bool> IsBitizenshipGodModeBuyer; // 0xB8
		public static readonly ConfidenceAttribute<bool> IsBossModeBuyer; // 0xC0
		public static readonly ConfidenceAttribute<bool> IsExpansionStarterSetBuyer; // 0xC8
		public static readonly ConfidenceAttribute<bool> IsExpansionMasterSetBuyer; // 0xD0
		public static readonly ConfidenceAttribute<bool> IsBitpassBuyer; // 0xD8
		public static readonly ConfidenceAttribute<bool> IsAdPassActive; // 0xE0
		public static readonly ConfidenceAttribute<string> AdPassLastRenewalTimestamp; // 0xE8
		public static readonly ConfidenceAttribute<int> PremiumPurchaseReportCount; // 0xF0
		public static readonly ConfidenceAttribute<bool> IsTutorialComplete; // 0xF8
		[CompilerGenerated]
		private static readonly IReadOnlyList<ConfidenceAttribute> <All>k__BackingField; // 0x100
		[CompilerGenerated]
		private static readonly IReadOnlyDictionary<ConfidenceAttribute, UserAttributeDependencyAttribute> <Dependencies>k__BackingField; // 0x108

		// Properties
		public static IReadOnlyList<ConfidenceAttribute> All { get; }
		public static IReadOnlyDictionary<ConfidenceAttribute, UserAttributeDependencyAttribute> Dependencies { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4AE548C Offset: 0x4AE548C VA: 0x4AE548C
		public static IReadOnlyList<ConfidenceAttribute> get_All() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AE5508 Offset: 0x4AE5508 VA: 0x4AE5508
		public static IReadOnlyDictionary<ConfidenceAttribute, UserAttributeDependencyAttribute> get_Dependencies() { throw new System.NotImplementedException(); }

		// RVA: 0x4AE5584 Offset: 0x4AE5584 VA: 0x4AE5584
		public static void ResetAll() { throw new System.NotImplementedException(); }

		// RVA: 0x4AE58C4 Offset: 0x4AE58C4 VA: 0x4AE58C4
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
