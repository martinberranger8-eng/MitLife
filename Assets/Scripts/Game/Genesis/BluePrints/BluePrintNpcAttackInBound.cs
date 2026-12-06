namespace Game.Genesis.BluePrints
{
	public class BluePrintNpcAttackInBound : BluePrintNpcInteractionBase // TypeDefIndex: 8261
	{
		// Fields
		private bool _retaliatory; // 0x1C
		private int _heroDeathOverride; // 0x20
		private string _customAttackerName; // 0x28
		private int _attackerGender; // 0x30
		private List<string> _customTitles; // 0x38
		private string _customAttackerDescription; // 0x40
		private string _customNarrative; // 0x48
		private string _customExteriorTitle; // 0x50

		// Methods

		// RVA: 0x494ADC0 Offset: 0x494ADC0 VA: 0x494ADC0
		public void .ctor(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x494ADEC Offset: 0x494ADEC VA: 0x494ADEC Slot: 9
		public override void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x494B358 Offset: 0x494B358 VA: 0x494B358 Slot: 10
		public override bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x494B494 Offset: 0x494B494 VA: 0x494B494 Slot: 11
		public override Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }
	}

}
