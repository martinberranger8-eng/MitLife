namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintNpcRelationship : IBluePrint, IAbortBlueprintChainOnFailure, ISuppressFollowUp // TypeDefIndex: 8266
	{
		// Fields
		private string _operation; // 0x10
		private string _id; // 0x18
		private ScenarioController _controller; // 0x20
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x28

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x494D3A8 Offset: 0x494D3A8 VA: 0x494D3A8 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494D3B0 Offset: 0x494D3B0 VA: 0x494D3B0 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x494D3B8 Offset: 0x494D3B8 VA: 0x494D3B8 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x494D478 Offset: 0x494D478 VA: 0x494D478 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x494D610 Offset: 0x494D610 VA: 0x494D610 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x494D618 Offset: 0x494D618 VA: 0x494D618
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
