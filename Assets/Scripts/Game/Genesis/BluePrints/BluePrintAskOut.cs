namespace Game.Genesis.BluePrints
{
	public class BluePrintAskOut : BluePrintNpcInteractionBase // TypeDefIndex: 8220
	{
		// Fields
		private bool _configuredModeRequested; // 0x1C
		private bool _configuredPayloadIsValid; // 0x1D
		private bool _configuredRouteWasResolved; // 0x1E
		private float _threshold; // 0x20
		private string _successScenarioId; // 0x28
		private string _failureScenarioId; // 0x30
		private Scenario _configuredScenario; // 0x38

		// Methods

		// RVA: 0x492CDFC Offset: 0x492CDFC VA: 0x492CDFC
		public void .ctor(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4935248 Offset: 0x4935248 VA: 0x4935248 Slot: 9
		public override void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x493549C Offset: 0x493549C VA: 0x493549C Slot: 10
		public override bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x4935864 Offset: 0x4935864 VA: 0x4935864 Slot: 11
		public override Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4935F50 Offset: 0x4935F50 VA: 0x4935F50
		public static float CalculateDateScore(SimHero hero, SimPerson person) { throw new System.NotImplementedException(); }

		// RVA: 0x4935FCC Offset: 0x4935FCC VA: 0x4935FCC
		public static bool MeetsDateThreshold(SimHero hero, SimPerson person, float threshold) { throw new System.NotImplementedException(); }

		// RVA: 0x49355A0 Offset: 0x49355A0 VA: 0x49355A0
		private Scenario EnsureConfiguredRoute() { throw new System.NotImplementedException(); }

		// RVA: 0x49353EC Offset: 0x49353EC VA: 0x49353EC
		private static string NormalizeScenarioId(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4935434 Offset: 0x4935434 VA: 0x4935434
		private static bool IsFullScenarioId(string value) { throw new System.NotImplementedException(); }
	}

}
