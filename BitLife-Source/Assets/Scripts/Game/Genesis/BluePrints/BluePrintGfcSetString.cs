namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintGfcSetString : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8326
	{
		// Fields
		private string _containerId; // 0x10
		private string _propertyName; // 0x18
		private string _value; // 0x20
		private BluePrintData _data; // 0x28
		private bool _parsed; // 0x30
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4967888 Offset: 0x4967888 VA: 0x4967888 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4967890 Offset: 0x4967890 VA: 0x4967890 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4967898 Offset: 0x4967898 VA: 0x4967898 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4967A90 Offset: 0x4967A90 VA: 0x4967A90 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4967DE4 Offset: 0x4967DE4 VA: 0x4967DE4 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4967DEC Offset: 0x4967DEC VA: 0x4967DEC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
