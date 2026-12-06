namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintParentPermissionAck : IBluePrint, IAbortBlueprintChainOnFailure, ISuppressFollowUp // TypeDefIndex: 8267
	{
		// Fields
		private string _id; // 0x10
		private ScenarioController _controller; // 0x18
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x20

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x494D620 Offset: 0x494D620 VA: 0x494D620 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494D628 Offset: 0x494D628 VA: 0x494D628 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x494D630 Offset: 0x494D630 VA: 0x494D630 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x494D690 Offset: 0x494D690 VA: 0x494D690 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x494D6A0 Offset: 0x494D6A0 VA: 0x494D6A0 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x494D6A8 Offset: 0x494D6A8 VA: 0x494D6A8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
