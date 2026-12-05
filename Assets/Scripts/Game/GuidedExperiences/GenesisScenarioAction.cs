namespace Game.GuidedExperiences
{
	public sealed class GenesisScenarioAction : GuidedAction // TypeDefIndex: 8913
	{
		// Fields
		private readonly string _scenarioId; // 0x20
		private readonly string _resourceName; // 0x28
		private readonly bool _waitForDismiss; // 0x30
		private Scenario _scenario; // 0x38
		private bool _wasShown; // 0x40

		// Methods

		// RVA: 0x4A79244 Offset: 0x4A79244 VA: 0x4A79244
		public void .ctor(string scenarioId, string resourceName, bool waitForDismiss = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7928C Offset: 0x4A7928C VA: 0x4A7928C Slot: 5
		protected override void OnBegin() { throw new System.NotImplementedException(); }

		// RVA: 0x4A794D8 Offset: 0x4A794D8 VA: 0x4A794D8
		private static Scenario LoadGenesisByName(string fileName) { throw new System.NotImplementedException(); }

		// RVA: 0x4A79540 Offset: 0x4A79540 VA: 0x4A79540 Slot: 6
		protected override void OnTick(float deltaTime) { throw new System.NotImplementedException(); }
	}

}
