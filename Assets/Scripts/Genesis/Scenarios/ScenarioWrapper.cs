namespace Genesis.Scenarios
{
	public class ScenarioWrapper : IScenarioDataSource // TypeDefIndex: 6299
	{
		// Fields
		private readonly Scenario _wrappedOther; // 0x10

		// Methods

		// RVA: 0x454DECC Offset: 0x454DECC VA: 0x454DECC
		public void .ctor(Scenario other) { throw new System.NotImplementedException(); }

		// RVA: 0x454DF0C Offset: 0x454DF0C VA: 0x454DF0C Slot: 4
		public bool AreChoicesRandomized() { throw new System.NotImplementedException(); }

		// RVA: 0x454DF28 Offset: 0x454DF28 VA: 0x454DF28 Slot: 5
		public bool IsFeedbackScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x454DF44 Offset: 0x454DF44 VA: 0x454DF44 Slot: 6
		public string GenerateExteriorTitle() { throw new System.NotImplementedException(); }

		// RVA: 0x454DF60 Offset: 0x454DF60 VA: 0x454DF60 Slot: 7
		public string GenerateTitle() { throw new System.NotImplementedException(); }

		// RVA: 0x454DF7C Offset: 0x454DF7C VA: 0x454DF7C Slot: 8
		public string GenerateBody() { throw new System.NotImplementedException(); }

		// RVA: 0x454DF98 Offset: 0x454DF98 VA: 0x454DF98 Slot: 9
		public ScenarioChoice[] GenerateScenarioChoices() { throw new System.NotImplementedException(); }

		// RVA: 0x454E00C Offset: 0x454E00C VA: 0x454E00C Slot: 10
		public IScenarioDataSource GetNextDataSourceForUserSelection(IScenarioUserSelection userSelection) { throw new System.NotImplementedException(); }
	}

}
