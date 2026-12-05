namespace Game.Genesis.BluePrints
{
	public class BluePrintAssignSlot : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8316
	{
		// Fields
		private const string ClearSentinel = "-";
		private string _root; // 0x10
		private string _referenceProperty; // 0x18
		private string _entityRef; // 0x20
		private bool _isClear; // 0x28
		private BluePrintData _data; // 0x30
		private bool _parsed; // 0x38
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x3C

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string Root { get; }
		public string SlotPath { get; }
		public string ReferenceProperty { get; }
		public string EntityRef { get; }
		public bool IsClear { get; }
		public bool Parsed { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495F158 Offset: 0x495F158 VA: 0x495F158 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x495F160 Offset: 0x495F160 VA: 0x495F160 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x495F168 Offset: 0x495F168 VA: 0x495F168 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x495F4EC Offset: 0x495F4EC VA: 0x495F4EC Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x495FEF4 Offset: 0x495FEF4 VA: 0x495FEF4 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x495FE1C Offset: 0x495FE1C VA: 0x495FE1C
		private string ResolveEntityRef(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495FEFC Offset: 0x495FEFC VA: 0x495FEFC
		public string get_Root() { throw new System.NotImplementedException(); }


		// RVA: 0x495FF04 Offset: 0x495FF04 VA: 0x495FF04
		public string get_SlotPath() { throw new System.NotImplementedException(); }


		// RVA: 0x495FF0C Offset: 0x495FF0C VA: 0x495FF0C
		public string get_ReferenceProperty() { throw new System.NotImplementedException(); }


		// RVA: 0x495FF14 Offset: 0x495FF14 VA: 0x495FF14
		public string get_EntityRef() { throw new System.NotImplementedException(); }


		// RVA: 0x495FF1C Offset: 0x495FF1C VA: 0x495FF1C
		public bool get_IsClear() { throw new System.NotImplementedException(); }


		// RVA: 0x495FF24 Offset: 0x495FF24 VA: 0x495FF24
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x495FF2C Offset: 0x495FF2C VA: 0x495FF2C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
