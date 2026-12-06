namespace CandyBusiness.Confidence.Variants
{
	public sealed class MetaEconomyMasterControlVariant : JsonConfigVariant // TypeDefIndex: 9381
	{
		// Fields
		public const string DailyRewardsMasterControlKey = "meta-economy-master-control.daily-rewards.master-control";
		public const string Streaks = "streaks";
		public const string DailyRewards = "dailyreward";
		[CompilerGenerated]
		private readonly ConfidenceProperty<bool> <DailyRewardsMasterControl>k__BackingField; // 0x38
		[CompilerGenerated]
		private readonly ConfidenceProperty<string> <DailyRewardsConfigurationName>k__BackingField; // 0x40
		[CompilerGenerated]
		private readonly ConfidenceProperty<bool> <RibbonsMasterControl>k__BackingField; // 0x48
		[CompilerGenerated]
		private readonly ConfidenceProperty<string> <RibbonsConfiguration>k__BackingField; // 0x50

		// Properties
		public ConfidenceProperty<bool> DailyRewardsMasterControl { get; }
		public ConfidenceProperty<string> DailyRewardsConfigurationName { get; }
		public ConfidenceProperty<bool> RibbonsMasterControl { get; }
		public ConfidenceProperty<string> RibbonsConfiguration { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B20210 Offset: 0x4B20210 VA: 0x4B20210
		public ConfidenceProperty<bool> get_DailyRewardsMasterControl() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20218 Offset: 0x4B20218 VA: 0x4B20218
		public ConfidenceProperty<string> get_DailyRewardsConfigurationName() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20220 Offset: 0x4B20220 VA: 0x4B20220
		public ConfidenceProperty<bool> get_RibbonsMasterControl() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20228 Offset: 0x4B20228 VA: 0x4B20228
		public ConfidenceProperty<string> get_RibbonsConfiguration() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1E730 Offset: 0x4B1E730 VA: 0x4B1E730
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B20230 Offset: 0x4B20230 VA: 0x4B20230
		public static string RewardModeFor(bool dailyRewardsMasterControl) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2029C Offset: 0x4B2029C VA: 0x4B2029C
		public static bool IsValidRewardMode(string mode) { throw new System.NotImplementedException(); }

		// RVA: 0x4B20330 Offset: 0x4B20330 VA: 0x4B20330
		public static bool AllowsStreaks(string mode, bool killSwitchEnabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4B203A8 Offset: 0x4B203A8 VA: 0x4B203A8
		public static bool AllowsDailyRewards(string mode, bool killSwitchEnabled) { throw new System.NotImplementedException(); }
	}

}
