namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintNpcJobFeedback : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8264
	{
		// Fields
		private ScenarioController _controller; // 0x10
		private Life _life; // 0x18
		private SimHero _hero; // 0x20
		private string _kind; // 0x28
		private ScenarioBase _source; // 0x30
		private GenesisPersonBridge _bridge; // 0x38
		private string _receipt; // 0x40
		private GenesisOwnedNpcJobFeedbackScenario _next; // 0x48
		private bool _executed; // 0x50
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x54

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x494C5C8 Offset: 0x494C5C8 VA: 0x494C5C8 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494C5D0 Offset: 0x494C5D0 VA: 0x494C5D0 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x494C5D8 Offset: 0x494C5D8 VA: 0x494C5D8 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x494C6A8 Offset: 0x494C6A8 VA: 0x494C6A8 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x494CF44 Offset: 0x494CF44 VA: 0x494CF44 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x494CCB8 Offset: 0x494CCB8 VA: 0x494CCB8
		private bool HasSourceOwner() { throw new System.NotImplementedException(); }


		// RVA: 0x494C6E0 Offset: 0x494C6E0 VA: 0x494C6E0
		private void EnsureExecuted() { throw new System.NotImplementedException(); }


		// RVA: 0x494D098 Offset: 0x494D098 VA: 0x494D098
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
