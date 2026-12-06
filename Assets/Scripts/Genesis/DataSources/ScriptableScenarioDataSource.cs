namespace Genesis.DataSources
{
	public class ScriptableScenarioDataSource : AbstractScriptableDataSource // TypeDefIndex: 6744
	{
		// Fields
		[SerializeField]
		private string _ExteriorTitleFormat; // 0x18
		[SerializeField]
		private string _TitleFormat; // 0x20
		[SerializeField]
		private bool m_FeedbackStyleScenario; // 0x28
		[SerializeField]
		private string _BodyFormat; // 0x30
		[SerializeField]
		private ScriptableScenarioDataSource[] _NextNodes; // 0x38

		// Methods

		// RVA: 0x4655FA4 Offset: 0x4655FA4 VA: 0x4655FA4 Slot: 11
		public override bool AreChoicesRandomized() { throw new System.NotImplementedException(); }

		// RVA: 0x4655FAC Offset: 0x4655FAC VA: 0x4655FAC Slot: 12
		public override bool IsFeedbackScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x4655FB4 Offset: 0x4655FB4 VA: 0x4655FB4 Slot: 13
		public override string GenerateExteriorTitle() { throw new System.NotImplementedException(); }

		// RVA: 0x4655FBC Offset: 0x4655FBC VA: 0x4655FBC Slot: 14
		public override string GenerateTitle() { throw new System.NotImplementedException(); }

		// RVA: 0x4655FC4 Offset: 0x4655FC4 VA: 0x4655FC4 Slot: 15
		public override string GenerateBody() { throw new System.NotImplementedException(); }

		// RVA: 0x4655FCC Offset: 0x4655FCC VA: 0x4655FCC Slot: 16
		public override ScenarioChoice[] GenerateScenarioChoices() { throw new System.NotImplementedException(); }

		// RVA: 0x4656110 Offset: 0x4656110 VA: 0x4656110 Slot: 17
		public override IScenarioDataSource GetNextDataSourceForUserSelection(IScenarioUserSelection userSelection) { throw new System.NotImplementedException(); }

		// RVA: 0x4656208 Offset: 0x4656208 VA: 0x4656208
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
