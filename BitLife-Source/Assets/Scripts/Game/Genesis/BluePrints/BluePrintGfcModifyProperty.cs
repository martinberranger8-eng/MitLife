namespace Game.Genesis.BluePrints
{
	public class BluePrintGfcModifyProperty : IBluePrint, ISuppressFollowUp // TypeDefIndex: 8324
	{
		// Fields
		private string _containerId; // 0x10
		private string _propertyName; // 0x18
		private string _operation; // 0x20
		private BluePrintData _data; // 0x28
		private bool _parsed; // 0x30
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string ContainerId { get; }
		public string PropertyName { get; }
		public string Operation { get; }
		public bool Parsed { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4966900 Offset: 0x4966900 VA: 0x4966900 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4966908 Offset: 0x4966908 VA: 0x4966908 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4966910 Offset: 0x4966910 VA: 0x4966910 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4966CB0 Offset: 0x4966CB0 VA: 0x4966CB0 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x49673A4 Offset: 0x49673A4 VA: 0x49673A4 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4966E78 Offset: 0x4966E78 VA: 0x4966E78
		private bool TryResolveOperation(out char operationKind, out int operand) { throw new System.NotImplementedException(); }


		// RVA: 0x49673AC Offset: 0x49673AC VA: 0x49673AC
		private string ResolveOperand(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x49670DC Offset: 0x49670DC VA: 0x49670DC
		private bool ApplyOperation(GenesisFeatureContainer container, char operationKind, int operand) { throw new System.NotImplementedException(); }


		// RVA: 0x4967484 Offset: 0x4967484 VA: 0x4967484
		public string get_ContainerId() { throw new System.NotImplementedException(); }


		// RVA: 0x496748C Offset: 0x496748C VA: 0x496748C
		public string get_PropertyName() { throw new System.NotImplementedException(); }


		// RVA: 0x4967494 Offset: 0x4967494 VA: 0x4967494
		public string get_Operation() { throw new System.NotImplementedException(); }


		// RVA: 0x496749C Offset: 0x496749C VA: 0x496749C
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x49674A4 Offset: 0x49674A4 VA: 0x49674A4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
