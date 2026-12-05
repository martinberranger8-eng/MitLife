namespace Game.Genesis.BluePrints
{
	public class BluePrintHeroDeath : BluePrintNpcInteractionBase // TypeDefIndex: 8246
	{
		// Fields
		private int _deathType; // 0x1C
		private string _deathReason; // 0x20
		private bool _deathApplied; // 0x28
		private bool _validCause; // 0x29

		// Methods

		// RVA: 0x4940E78 Offset: 0x4940E78 VA: 0x4940E78
		public void .ctor(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4940EE8 Offset: 0x4940EE8 VA: 0x4940EE8 Slot: 9
		public override void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x494131C Offset: 0x494131C VA: 0x494131C Slot: 10
		public override bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x4941444 Offset: 0x4941444 VA: 0x4941444 Slot: 11
		public override Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4941344 Offset: 0x4941344 VA: 0x4941344
		private bool HasLiveHeroContext() { throw new System.NotImplementedException(); }
	}

}
