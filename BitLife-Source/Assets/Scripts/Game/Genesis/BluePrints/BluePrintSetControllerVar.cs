namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintSetControllerVar : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8292
	{
		// Fields
		private BluePrintData _data; // 0x10
		private string _key; // 0x18
		private string _value; // 0x20
		private bool _forceString; // 0x28
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x2C

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4955B44 Offset: 0x4955B44 VA: 0x4955B44 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4955B4C Offset: 0x4955B4C VA: 0x4955B4C Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4955B54 Offset: 0x4955B54 VA: 0x4955B54 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4955D5C Offset: 0x4955D5C VA: 0x4955D5C Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4956458 Offset: 0x4956458 VA: 0x4956458 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4956460 Offset: 0x4956460 VA: 0x4956460
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
