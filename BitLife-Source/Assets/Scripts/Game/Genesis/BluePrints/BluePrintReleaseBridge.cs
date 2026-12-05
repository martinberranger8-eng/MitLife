namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintReleaseBridge : IBluePrint, IAbortBlueprintChainOnFailure, ISuppressFollowUp // TypeDefIndex: 8282
	{
		// Fields
		private string _handle; // 0x10
		private bool _parsed; // 0x18
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x1C

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495279C Offset: 0x495279C VA: 0x495279C Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49527A4 Offset: 0x49527A4 VA: 0x49527A4 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x49527AC Offset: 0x49527AC VA: 0x49527AC Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4952800 Offset: 0x4952800 VA: 0x4952800 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4952A6C Offset: 0x4952A6C VA: 0x4952A6C Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4952A74 Offset: 0x4952A74 VA: 0x4952A74
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
