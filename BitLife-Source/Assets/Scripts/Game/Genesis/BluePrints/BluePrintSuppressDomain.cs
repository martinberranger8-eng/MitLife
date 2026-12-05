namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintSuppressDomain : IBluePrint, IAbortBlueprintChainOnFailure, ISuppressFollowUp // TypeDefIndex: 8300
	{
		// Fields
		private BluePrintData _data; // 0x10
		private string _domain; // 0x18
		private string _slot; // 0x20
		private string _scopeToken; // 0x28
		private bool _parsed; // 0x30
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4958A30 Offset: 0x4958A30 VA: 0x4958A30 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4958A38 Offset: 0x4958A38 VA: 0x4958A38 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4958A40 Offset: 0x4958A40 VA: 0x4958A40 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4958BB0 Offset: 0x4958BB0 VA: 0x4958BB0 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4958ED0 Offset: 0x4958ED0 VA: 0x4958ED0 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4958ED8 Offset: 0x4958ED8 VA: 0x4958ED8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
