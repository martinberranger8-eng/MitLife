namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintGfcSetBool : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8325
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
		// RVA: 0x49674AC Offset: 0x49674AC VA: 0x49674AC Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49674B4 Offset: 0x49674B4 VA: 0x49674B4 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x49674BC Offset: 0x49674BC VA: 0x49674BC Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x49675D0 Offset: 0x49675D0 VA: 0x49675D0 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4967878 Offset: 0x4967878 VA: 0x4967878 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4967880 Offset: 0x4967880 VA: 0x4967880
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
