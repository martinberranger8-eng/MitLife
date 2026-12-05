namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintHookupOutcome : IBluePrint // TypeDefIndex: 8251
	{
		// Fields
		private ScenarioController _controller; // 0x10
		private bool _payloadIsValid; // 0x18
		private bool _executed; // 0x19
		private bool _succeeded; // 0x1A
		private string _targetScenarioId; // 0x20
		private Scenario _nextScenario; // 0x28
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x30

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49430C4 Offset: 0x49430C4 VA: 0x49430C4 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49430CC Offset: 0x49430CC VA: 0x49430CC Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x49430D4 Offset: 0x49430D4 VA: 0x49430D4 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x49431C0 Offset: 0x49431C0 VA: 0x49431C0 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x49435F0 Offset: 0x49435F0 VA: 0x49435F0 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x49431E4 Offset: 0x49431E4 VA: 0x49431E4
		private void EnsureExecuted() { throw new System.NotImplementedException(); }


		// RVA: 0x4943760 Offset: 0x4943760 VA: 0x4943760
		private static bool IsCommittedHookup(SimEntity actor) { throw new System.NotImplementedException(); }


		// RVA: 0x4943614 Offset: 0x4943614 VA: 0x4943614
		private static bool ReadBool(object raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4943A1C Offset: 0x4943A1C VA: 0x4943A1C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
