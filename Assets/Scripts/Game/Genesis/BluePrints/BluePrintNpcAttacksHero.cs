namespace Game.Genesis.BluePrints
{
	public class BluePrintNpcAttacksHero : BluePrintNpcInteractionBase // TypeDefIndex: 8262
	{
		// Fields
		private bool _canFightBack; // 0x1C
		private bool _canGetBusted; // 0x1D
		private int _killOverride; // 0x20
		private string _genericAttackTarget; // 0x28
		private int _genericTargetGender; // 0x30

		// Methods

		// RVA: 0x494BA08 Offset: 0x494BA08 VA: 0x494BA08
		public void .ctor(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x494BA3C Offset: 0x494BA3C VA: 0x494BA3C Slot: 9
		public override void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x494BE1C Offset: 0x494BE1C VA: 0x494BE1C Slot: 10
		public override bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x494BF38 Offset: 0x494BF38 VA: 0x494BF38 Slot: 11
		public override Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }
	}

}
