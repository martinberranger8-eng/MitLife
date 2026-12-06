namespace Game.Genesis.BluePrints
{
	public class BluePrintSetGenesisVar : IBluePrint, ISuppressFollowUp // TypeDefIndex: 8293
	{
		// Fields
		private string _varName; // 0x10
		private string _value; // 0x18
		private BluePrintData _data; // 0x20
		private bool _parsed; // 0x28
		private bool _hasTypeOption; // 0x29
		private bool _forceString; // 0x2A
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x2C

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string VarName { get; }
		public string Value { get; }
		public bool Parsed { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4956468 Offset: 0x4956468 VA: 0x4956468 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4956470 Offset: 0x4956470 VA: 0x4956470 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4956478 Offset: 0x4956478 VA: 0x4956478 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4956774 Offset: 0x4956774 VA: 0x4956774 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4956B14 Offset: 0x4956B14 VA: 0x4956B14 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4956A3C Offset: 0x4956A3C VA: 0x4956A3C
		private string ResolveValue(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4956B1C Offset: 0x4956B1C VA: 0x4956B1C
		public string get_VarName() { throw new System.NotImplementedException(); }


		// RVA: 0x4956B24 Offset: 0x4956B24 VA: 0x4956B24
		public string get_Value() { throw new System.NotImplementedException(); }


		// RVA: 0x4956B2C Offset: 0x4956B2C VA: 0x4956B2C
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x4956B34 Offset: 0x4956B34 VA: 0x4956B34
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
