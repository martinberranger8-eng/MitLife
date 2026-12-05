namespace Game.Ribbon
{
	public static class DeadlyEffectNarrative // TypeDefIndex: 8715
	{
		// Fields
		private const string Deadly3StopResistingLifeLog = "My <relationship> stopped resisting and just looked at me through tears as I finished the job.";
		private const string Deadly3StopResistingFeedback = "Your <relationship> stopped resisting and just looked at you through tears as you finished the job.";
		private const string Deadly3ForgiveLifeLog = "My <relationship> chose not to call the police on me after I tried murdering <him/her>.";
		private const string Deadly3ForgiveFeedback = "Your <relationship> decided to let you off the hook with a warning after you attempted to murder <him/her>.";
		private static readonly string[] Deadly6MurderStreakLifeLog; // 0x0
		private static readonly string[] Deadly6MurderStreakScenarioTitle; // 0x8
		private static readonly string[] Deadly6MurderStreakScenarioFeedback; // 0x10
		private const string EscapeSearchMinutesPlaceholder = "31";
		private const string EscapeSearchMinutesBracket = "<num30-45>";
		private static readonly string[] Deadly6EscapeStreakLifeLog; // 0x18
		private static readonly string[] Deadly6EscapeStreakScenarioTitle; // 0x20
		private static readonly string[] Deadly6EscapeStreakScenarioFeedback; // 0x28
		private static readonly string[] Deadly10SerialKillerLifeLog; // 0x30
		private static readonly string[] Deadly10SerialKillerScenarioTitle; // 0x38
		private static readonly string[] Deadly10SerialKillerScenarioFeedback; // 0x40

		// Methods

		// RVA: 0x4A29314 Offset: 0x4A29314 VA: 0x4A29314
		public static DeadlyEffectNarrative.DeadlyStreakData CreateMurderStreakNarrative() { throw new System.NotImplementedException(); }


		// RVA: 0x4A294D4 Offset: 0x4A294D4 VA: 0x4A294D4
		public static DeadlyEffectNarrative.DeadlyStreakData CreateEscapeStreakNarrative() { throw new System.NotImplementedException(); }


		// RVA: 0x4A29678 Offset: 0x4A29678 VA: 0x4A29678
		public static ScenarioLogNarrative CreateSerialKillerNarrative(string method, int murderCount, Scenario nextScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4A29930 Offset: 0x4A29930 VA: 0x4A29930
		public static string StopResistingNarrative(SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A29C04 Offset: 0x4A29C04 VA: 0x4A29C04
		public static string StopResistingFeedback(SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A29CA8 Offset: 0x4A29CA8 VA: 0x4A29CA8
		public static string ForgiveNarrative(SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A29D4C Offset: 0x4A29D4C VA: 0x4A29D4C
		public static string ForgiveFeedback(SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A29DF0 Offset: 0x4A29DF0 VA: 0x4A29DF0
		public static string LawFirmCostText(float originalCost, float cost, ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2A0B0 Offset: 0x4A2A0B0 VA: 0x4A2A0B0
		public static ScenarioChoice LawFirmChoice(string firmName, ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2A20C Offset: 0x4A2A20C VA: 0x4A2A20C
		private static string ParseVictim(string text, SimMurderTarget murderTarget, string relationshipString) { throw new System.NotImplementedException(); }


		// RVA: 0x4A299D4 Offset: 0x4A299D4 VA: 0x4A299D4
		private static string ParseVictimAndCache(string text, SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2A354 Offset: 0x4A2A354 VA: 0x4A2A354
		public static bool IsCached(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2948C Offset: 0x4A2948C VA: 0x4A2948C
		private static string Pick(string[] texts, int streak) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2A3CC Offset: 0x4A2A3CC VA: 0x4A2A3CC
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
