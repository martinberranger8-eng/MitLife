namespace Game.Ribbon
{
	public class RibbonGlobalConfigData : ConfigData<RibbonGlobalConfigData> // TypeDefIndex: 8739
	{
		// Fields
		[CompilerGenerated]
		private static string <Configuration>k__BackingField; // 0x0
		[CompilerGenerated]
		private static int <AgetAtFirstLifeEnds>k__BackingField; // 0x8
		[CompilerGenerated]
		private static float <GuidedExperienceInactivity>k__BackingField; // 0xC
		[CompilerGenerated]
		private static float <GuidedExperienceCooldown>k__BackingField; // 0x10
		[CompilerGenerated]
		private static int <GuidedRewardClaimMaxClaims>k__BackingField; // 0x14
		[CompilerGenerated]
		private static bool <LiveConfigFailed>k__BackingField; // 0x18

		// Properties
		public override string Id { get; }
		public override ConfidenceFlag Flag { get; }
		public override bool RequiresLiveConfidence { get; }
		public static string Configuration { get; set; }
		public static bool HasConfiguration { get; }
		[JsonProperty]
		public static int AgetAtFirstLifeEnds { get; set; }
		[JsonProperty]
		public static float GuidedExperienceInactivity { get; set; }
		[JsonProperty]
		public static float GuidedExperienceCooldown { get; set; }
		[JsonProperty]
		public static int GuidedRewardClaimMaxClaims { get; set; }
		public static bool EnabledUnconfirmed { get; }
		public static bool LiveConfigFailed { get; set; }

		// Methods

		// RVA: 0x4A34D04 Offset: 0x4A34D04 VA: 0x4A34D04 Slot: 8
		public override string get_Id() { throw new System.NotImplementedException(); }

		// RVA: 0x4A34D48 Offset: 0x4A34D48 VA: 0x4A34D48 Slot: 9
		public override ConfidenceFlag get_Flag() { throw new System.NotImplementedException(); }

		// RVA: 0x4A34DC4 Offset: 0x4A34DC4 VA: 0x4A34DC4 Slot: 10
		public override bool get_RequiresLiveConfidence() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A34DCC Offset: 0x4A34DCC VA: 0x4A34DCC
		public static string get_Configuration() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A34E48 Offset: 0x4A34E48 VA: 0x4A34E48
		private static void set_Configuration(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A34ED4 Offset: 0x4A34ED4 VA: 0x4A34ED4
		public static bool get_HasConfiguration() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A34F94 Offset: 0x4A34F94 VA: 0x4A34F94
		public static int get_AgetAtFirstLifeEnds() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A35010 Offset: 0x4A35010 VA: 0x4A35010
		private static void set_AgetAtFirstLifeEnds(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A3509C Offset: 0x4A3509C VA: 0x4A3509C
		public static float get_GuidedExperienceInactivity() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A35118 Offset: 0x4A35118 VA: 0x4A35118
		private static void set_GuidedExperienceInactivity(float value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A351A4 Offset: 0x4A351A4 VA: 0x4A351A4
		public static float get_GuidedExperienceCooldown() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A35220 Offset: 0x4A35220 VA: 0x4A35220
		private static void set_GuidedExperienceCooldown(float value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A352AC Offset: 0x4A352AC VA: 0x4A352AC
		public static int get_GuidedRewardClaimMaxClaims() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A35328 Offset: 0x4A35328 VA: 0x4A35328
		private static void set_GuidedRewardClaimMaxClaims(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A353B4 Offset: 0x4A353B4 VA: 0x4A353B4
		public static bool get_EnabledUnconfirmed() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A355B0 Offset: 0x4A355B0 VA: 0x4A355B0
		public static bool get_LiveConfigFailed() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A3562C Offset: 0x4A3562C VA: 0x4A3562C
		private static void set_LiveConfigFailed(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A356B8 Offset: 0x4A356B8 VA: 0x4A356B8 Slot: 11
		public override void OnLiveFetchFailed() { throw new System.NotImplementedException(); }

		// RVA: 0x4A357D4 Offset: 0x4A357D4 VA: 0x4A357D4 Slot: 12
		public override bool OnUpdated() { throw new System.NotImplementedException(); }

		// RVA: 0x4A35B5C Offset: 0x4A35B5C VA: 0x4A35B5C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A35BB4 Offset: 0x4A35BB4 VA: 0x4A35BB4
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
