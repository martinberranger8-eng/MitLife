namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintReleaseDomain : IBluePrint, IAbortBlueprintChainOnFailure, ISuppressFollowUp // TypeDefIndex: 8301
	{
		// Fields
		private BluePrintData _data; // 0x10
		private string _domain; // 0x18
		private string _slot; // 0x20
		private bool _parsed; // 0x28
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x2C

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4958EE8 Offset: 0x4958EE8 VA: 0x4958EE8 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4958EF0 Offset: 0x4958EF0 VA: 0x4958EF0 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4958EF8 Offset: 0x4958EF8 VA: 0x4958EF8 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4958FFC Offset: 0x4958FFC VA: 0x4958FFC Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4959280 Offset: 0x4959280 VA: 0x4959280 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4959288 Offset: 0x4959288 VA: 0x4959288
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
