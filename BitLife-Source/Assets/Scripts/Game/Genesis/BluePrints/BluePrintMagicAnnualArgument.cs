namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintMagicAnnualArgument : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8255
	{
		// Fields
		private ScenarioController _controller; // 0x10
		private string _choice; // 0x18
		private bool _executed; // 0x20
		private bool _succeeded; // 0x21
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x24

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4944C08 Offset: 0x4944C08 VA: 0x4944C08 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4944C10 Offset: 0x4944C10 VA: 0x4944C10 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4944C18 Offset: 0x4944C18 VA: 0x4944C18 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4944C80 Offset: 0x4944C80 VA: 0x4944C80 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x49454F4 Offset: 0x49454F4 VA: 0x49454F4 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4944CA4 Offset: 0x4944CA4 VA: 0x4944CA4
		private void Execute() { throw new System.NotImplementedException(); }


		// RVA: 0x494550C Offset: 0x494550C VA: 0x494550C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
