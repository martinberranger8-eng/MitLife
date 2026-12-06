namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintArrest : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8219
	{
		// Fields
		private CRIME_TYPE _crime; // 0x10
		private bool _valid; // 0x14
		private Scenario _scenario; // 0x18
		private SimHero _scenarioHero; // 0x20
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x28

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4934F20 Offset: 0x4934F20 VA: 0x4934F20 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4934F28 Offset: 0x4934F28 VA: 0x4934F28 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x492CC14 Offset: 0x492CC14 VA: 0x492CC14 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4934F30 Offset: 0x4934F30 VA: 0x4934F30 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4935020 Offset: 0x4935020 VA: 0x4935020 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x492CC0C Offset: 0x492CC0C VA: 0x492CC0C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
