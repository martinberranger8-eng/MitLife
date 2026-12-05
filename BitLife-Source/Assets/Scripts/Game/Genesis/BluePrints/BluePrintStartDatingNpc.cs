namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintStartDatingNpc : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8299
	{
		// Fields
		private ScenarioController _controller; // 0x10
		private bool _payloadIsValid; // 0x18
		private bool _showPrompt; // 0x19
		private bool _executed; // 0x1A
		private bool _succeeded; // 0x1B
		private Scenario _nextScenario; // 0x20
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x28

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49587A0 Offset: 0x49587A0 VA: 0x49587A0 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49587A8 Offset: 0x49587A8 VA: 0x49587A8 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x49587B0 Offset: 0x49587B0 VA: 0x49587B0 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4958894 Offset: 0x4958894 VA: 0x4958894 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4958A04 Offset: 0x4958A04 VA: 0x4958A04 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x49588B8 Offset: 0x49588B8 VA: 0x49588B8
		private void EnsureExecuted() { throw new System.NotImplementedException(); }


		// RVA: 0x4958A28 Offset: 0x4958A28 VA: 0x4958A28
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
