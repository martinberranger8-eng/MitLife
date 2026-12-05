namespace Game.GuidedExperiences
{
	public static class GuidedExperienceDefinitions // TypeDefIndex: 8925
	{
		// Fields
		public const string HomeToolbarSb1 = "home.toolbar.sb1";
		public const string HomeToolbarSb3 = "home.toolbar.sb3";
		public const string RibbonCellPrefix = "ribbon.cell.";
		public const string RibbonEquipButton = "ribbon.equip";
		public const string RibbonEntryButton = "home.ribbon_entry";
		public const string DarklyTopLeftButton = "darkly.topleftbutton";
		public const string CustomLifeStartButton = "custom_life.start";
		public const string RibbonRewardClaimable = "ribbon.reward.claimable";
		public const string DemoSb1Id = "demo_sb1";
		public const string ForcedRibbonEntryId = "forced_ribbon_entry";
		public const string ForcedRibbonSelectId = "forced_ribbon_select";
		public const string CustomizeInactivityId = "ribbon_customize_inactivity";
		public const string RibbonBackInactivityId = "ribbon_back_inactivity";
		public const string StartLifeInactivityId = "ribbon_start_life_inactivity";
		public const string RewardClaimId = "ribbon_reward_claim";
		private const string PrefRewardClaims = "PF_RIBBON_REWARD_CLAIM_HAND_CLAIMS";
		private const float RibbonDetailOpenGraceSeconds = 1.5;
		private static readonly HighlightStyle RibbonCellStyle; // 0x0
		private static readonly HighlightStyle EquipButtonStyle; // 0x8
		private static readonly HighlightStyle RibbonEntryStyle; // 0x10
		private static readonly HighlightStyle BackButtonStyle; // 0x18
		private static readonly HighlightStyle RewardClaimStyle; // 0x20
		private static readonly HighlightStyle StartButtonStyle; // 0x28

		// Properties
		private static string ChooseRibbonText { get; }
		private static string SelectRibbonText { get; }
		private static string EquipRibbonText { get; }
		private static string BackToStartText { get; }
		private static string StartLifeText { get; }

		// Methods

		// RVA: 0x4A7CF30 Offset: 0x4A7CF30 VA: 0x4A7CF30
		private static string get_ChooseRibbonText() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7CFC4 Offset: 0x4A7CFC4 VA: 0x4A7CFC4
		private static string get_SelectRibbonText() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7D058 Offset: 0x4A7D058 VA: 0x4A7D058
		private static string get_EquipRibbonText() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7D0EC Offset: 0x4A7D0EC VA: 0x4A7D0EC
		private static string get_BackToStartText() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7D180 Offset: 0x4A7D180 VA: 0x4A7D180
		private static string get_StartLifeText() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7D214 Offset: 0x4A7D214 VA: 0x4A7D214
		public static string RibbonCellId(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7D26C Offset: 0x4A7D26C VA: 0x4A7D26C
		public static GuidedExperience ForcedRibbonEntry() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7D2F8 Offset: 0x4A7D2F8 VA: 0x4A7D2F8
		private static GuidedExperience RibbonEntry(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7D754 Offset: 0x4A7D754 VA: 0x4A7D754
		public static GuidedExperience ForcedRibbonSelect() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7E18C Offset: 0x4A7E18C VA: 0x4A7E18C
		public static GuidedExperience CustomizeInactivity() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7E218 Offset: 0x4A7E218 VA: 0x4A7E218
		public static GuidedExperience RibbonBackInactivity() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7E66C Offset: 0x4A7E66C VA: 0x4A7E66C
		public static GuidedExperience StartLifeInactivity() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7EAC0 Offset: 0x4A7EAC0 VA: 0x4A7EAC0
		public static GuidedExperience RewardClaim() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7EE8C Offset: 0x4A7EE8C VA: 0x4A7EE8C
		public static bool RewardClaimsRemaining() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7EF88 Offset: 0x4A7EF88 VA: 0x4A7EF88
		public static bool WantsRewardClaimTarget() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7F0D8 Offset: 0x4A7F0D8 VA: 0x4A7F0D8
		private static void CountRewardClaim() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7F140 Offset: 0x4A7F140 VA: 0x4A7F140
		public static bool IsEquippableRibbon(RibbonDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7F214 Offset: 0x4A7F214 VA: 0x4A7F214
		public static bool HasEquippableRibbon() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7DDBC Offset: 0x4A7DDBC VA: 0x4A7DDBC
		private static string[] EquippableRibbonCellIds() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7F40C Offset: 0x4A7F40C VA: 0x4A7F40C
		public static bool HasNextLifeRibbon() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7F43C Offset: 0x4A7F43C VA: 0x4A7F43C
		public static bool IsCurrentDarkly(UIDARKLY_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7F544 Offset: 0x4A7F544 VA: 0x4A7F544
		private static bool IsShowingRibbonDetail() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7F650 Offset: 0x4A7F650 VA: 0x4A7F650
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
