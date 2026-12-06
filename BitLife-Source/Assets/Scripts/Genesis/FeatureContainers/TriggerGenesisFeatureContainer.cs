namespace Genesis.FeatureContainers
{
	public class TriggerGenesisFeatureContainer : TriggerManager.ITriggerScenarioBatch, TriggerManager.ITriggerScenario // TypeDefIndex: 6634
	{
		// Fields
		private static readonly Regex AchievementAction; // 0x0

		// Methods

		// RVA: 0x4616560 Offset: 0x4616560 VA: 0x4616560 Slot: 5
		public Scenario GetScenario(List<TriggerEvent> triggers) { throw new System.NotImplementedException(); }


		// RVA: 0x4616CD8 Offset: 0x4616CD8 VA: 0x4616CD8 Slot: 4
		public List<Scenario> GetScenarios(List<TriggerEvent> triggers) { throw new System.NotImplementedException(); }


		// RVA: 0x46165E8 Offset: 0x46165E8 VA: 0x46165E8
		private List<Scenario> CollectScenarios(List<TriggerEvent> triggers, bool firstOnly) { throw new System.NotImplementedException(); }


		// RVA: 0x4616F30 Offset: 0x4616F30 VA: 0x4616F30
		private static bool TryRunAchievementAction(Life life, GenesisFeatureContainer owner, TriggerEvent trigger, string target) { throw new System.NotImplementedException(); }


		// RVA: 0x4616CE0 Offset: 0x4616CE0 VA: 0x4616CE0
		public static Dictionary<string, string> ParseEventHooks(string eventHooksStr) { throw new System.NotImplementedException(); }

		// RVA: 0x4616550 Offset: 0x4616550 VA: 0x4616550
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x46176B0 Offset: 0x46176B0 VA: 0x46176B0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
